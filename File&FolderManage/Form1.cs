using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace File_FolderManage
{
    public partial class lblQuickTitle : Form
    {
        private string currentPath = string.Empty;
        private CancellationTokenSource? cts;

        // أدوات المزامنة والـ BackgroundWorker
        private static readonly Mutex fileMutex = new Mutex();
        private readonly BackgroundWorker driveWorker = new BackgroundWorker();

        public lblQuickTitle()
        {
            InitializeComponent();
            driveWorker.WorkerReportsProgress = true;
            driveWorker.DoWork += DriveWorker_DoWork;
            driveWorker.ProgressChanged += DriveWorker_ProgressChanged;
            driveWorker.RunWorkerCompleted += DriveWorker_RunWorkerCompleted;
        }

        // =========================================================
        // 1. إيفنتات الواجهة والتنقل (مربوطة من الـ Designer)
        // =========================================================
        private async void lblQuickTitle_Load(object? sender, EventArgs e)
        {
            lvFiles.Dock = DockStyle.Fill;
            Log("Application started.", Color.FromArgb(30, 90, 180));
            await LoadDirectoryAsync(Environment.GetFolderPath(Environment.SpecialFolder.Desktop));
        }

        private async void btnCreateFile_Click(object? sender, EventArgs e) => await CreateFileAsync();
        private async void btnCreateFolder_Click(object? sender, EventArgs e) => await CreateFolderAsync();
        private void btnOpen_Click(object? sender, EventArgs e) => OpenSelectedItem();
        private async void btnDelete_Click(object? sender, EventArgs e) => await DeleteSelectedAsync();
        private async void btnCopyMove_Click(object? sender, EventArgs e) => await CopyOrMoveSelectedAsync();
        private async void btnWriteFile_Click(object? sender, EventArgs e) => await WriteToFileAsync();
        private async void btnReadFile_Click(object? sender, EventArgs e) => await ReadFromFileAsync();
        private async void btnSearchOp_Click(object? sender, EventArgs e) => await StartSearchAsync();
        private async void btnSearch_Click(object? sender, EventArgs e) => await StartSearchAsync();
        private void btnDriveInfo_Click(object? sender, EventArgs e) => StartDriveInfoWorker();

        private async void txtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await StartSearchAsync(); }
        }

        private async void textBox1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; await LoadDirectoryAsync(textBox1.Text.Trim()); }
        }

        private async void btnBrowse_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog();
            if (dialog.ShowDialog() == DialogResult.OK) await LoadDirectoryAsync(dialog.SelectedPath);
        }

        private async void lvQuickAccess_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lvQuickAccess.SelectedItems.Count == 0) return;
            string targetPath = lvQuickAccess.SelectedItems[0].Text switch
            {
                "This PC" => "This PC",
                "Desktop" => Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                "Documents" => Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "Pictures" => Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
                "Music" => Environment.GetFolderPath(Environment.SpecialFolder.MyMusic),
                "Video" => Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),
                "Local Disk (C:)" => @"C:\",
                _ => currentPath
            };
            await LoadDirectoryAsync(targetPath);
        }

        private async void lvFiles_DoubleClick(object? sender, EventArgs e)
        {
            if (lvFiles.SelectedItems.Count == 0) return;
            string fullPath = lvFiles.SelectedItems[0].Tag?.ToString() ?? "";
            if (Directory.Exists(fullPath)) await LoadDirectoryAsync(fullPath);
            else if (File.Exists(fullPath))
            {
                Process.Start(new ProcessStartInfo(fullPath) { UseShellExecute = true });
                Log($"Opened: {Path.GetFileName(fullPath)}", Color.FromArgb(30, 90, 180));
            }
        }

        private void lvFiles_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lvFiles.SelectedItems.Count == 0) { ClearDetails(); return; }
            string fullPath = lvFiles.SelectedItems[0].Tag?.ToString() ?? "";

            try
            {
                if (Directory.Exists(fullPath))
                {
                    var dir = new DirectoryInfo(fullPath);
                    lblDetailName.Text = dir.Name; lblDetailPath.Text = dir.FullName;
                    lblDetailExt.Text = "Folder"; lblDetailSize.Text = "Directory";
                    lblDetailAttr.Text = dir.Attributes.ToString();
                    lblDetailCreated.Text = dir.CreationTime.ToString("yyyy-MM-dd HH:mm");
                    lblDetailMod.Text = dir.LastWriteTime.ToString("yyyy-MM-dd HH:mm");
                    if (imgListQuick.Images.Count > 2) pictureBox1.Image = imgListQuick.Images[2];
                }
                else if (File.Exists(fullPath))
                {
                    var file = new FileInfo(fullPath);
                    lblDetailName.Text = file.Name; lblDetailPath.Text = file.FullName;
                    lblDetailExt.Text = string.IsNullOrEmpty(file.Extension) ? "None" : file.Extension;
                    lblDetailSize.Text = FormatSize(file.Length);
                    lblDetailAttr.Text = file.Attributes.ToString();
                    lblDetailCreated.Text = file.CreationTime.ToString("yyyy-MM-dd HH:mm");
                    lblDetailMod.Text = file.LastWriteTime.ToString("yyyy-MM-dd HH:mm");
                    pictureBox1.Image = Icon.ExtractAssociatedIcon(fullPath)?.ToBitmap();
                }
            }
            catch { }
        }

        // =========================================================
        // 2. تحميل المجلدات والدرايفات
        // =========================================================
        private async Task LoadDirectoryAsync(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            if (path == "This PC") { await LoadDrivesAsync(); return; }
            if (!Directory.Exists(path)) { MessageBox.Show("المسار غير موجود."); return; }

            currentPath = path;
            textBox1.Text = currentPath;
            ClearDetails();
            StartOperationUI("Loading...");

            var items = await Task.Run(() =>
            {
                UpdateThreadLabel($"Worker Thread #{Environment.CurrentManagedThreadId}");
                var list = new List<ListViewItem>();
                var dirInfo = new DirectoryInfo(path);

                foreach (var dir in dirInfo.GetDirectories().Where(d => (d.Attributes & FileAttributes.System) == 0))
                {
                    try
                    {
                        var item = new ListViewItem(dir.Name, 2);
                        item.SubItems.AddRange(new[] { "Folder", "-", dir.LastWriteTime.ToString("yyyy-MM-dd HH:mm") });
                        item.Tag = dir.FullName;
                        list.Add(item);
                    }
                    catch { }
                }

                foreach (var file in dirInfo.GetFiles().Where(f => (f.Attributes & FileAttributes.System) == 0))
                {
                    try
                    {
                        string ext = string.IsNullOrEmpty(file.Extension) ? "File" : file.Extension.ToUpper().TrimStart('.') + " File";
                        var item = new ListViewItem(file.Name, GetIconIndex(file.Extension));
                        item.SubItems.AddRange(new[] { ext, FormatSize(file.Length), file.LastWriteTime.ToString("yyyy-MM-dd HH:mm") });
                        item.Tag = file.FullName;
                        list.Add(item);
                    }
                    catch { }
                }
                return list;
            });

            lvFiles.BeginUpdate();
            lvFiles.Items.Clear();
            lvFiles.Items.AddRange(items.ToArray());
            lvFiles.EndUpdate();

            CompleteOperationUI($"Loaded {items.Count} items.");
            Log($"Opened: {currentPath} ({items.Count} items)", Color.DimGray);
        }

        private async Task LoadDrivesAsync()
        {
            currentPath = textBox1.Text = "This PC";
            ClearDetails();
            StartOperationUI("Loading Drives...");

            var items = await Task.Run(() =>
            {
                UpdateThreadLabel($"Worker Thread #{Environment.CurrentManagedThreadId}");
                return DriveInfo.GetDrives().Where(d => d.IsReady).Select(d =>
                {
                    var item = new ListViewItem($"{(string.IsNullOrEmpty(d.VolumeLabel) ? "Local Disk" : d.VolumeLabel)} ({d.Name.TrimEnd('\\')})", 6);
                    item.SubItems.AddRange(new[] { d.DriveType.ToString(), $"{FormatSize(d.AvailableFreeSpace)} free / {FormatSize(d.TotalSize)}", "-" });
                    item.Tag = d.RootDirectory.FullName;
                    return item;
                }).ToArray();
            });

            lvFiles.BeginUpdate();
            lvFiles.Items.Clear();
            lvFiles.Items.AddRange(items);
            lvFiles.EndUpdate();

            CompleteOperationUI("Drives loaded.");
            Log("Loaded system drives (This PC).", Color.DimGray);
        }

        // =========================================================
        // 3. العمليات الـ 9 (مع Mutex و FileStream و Append)
        // =========================================================
        private async Task CreateFileAsync()
        {
            if (!EnsureValidDirectory()) return;
            string name = PromptInput("Create File", "اسم الملف (مثال: notes.txt):", "NewFile.txt");
            if (string.IsNullOrWhiteSpace(name)) return;

            StartOperationUI($"Creating {name}...");
            await Task.Run(() =>
            {
                UpdateThreadLabel($"Worker Thread #{Environment.CurrentManagedThreadId}");
                fileMutex.WaitOne();
                try { using var fs = new FileStream(Path.Combine(currentPath, name), FileMode.CreateNew); }
                finally { fileMutex.ReleaseMutex(); }
            });

            Log($"Created file: {name}", Color.SeaGreen);
            await LoadDirectoryAsync(currentPath);
        }

        private async Task CreateFolderAsync()
        {
            if (!EnsureValidDirectory()) return;
            string name = PromptInput("Create Folder", "اسم المجلد الجديد:", "New Folder");
            if (string.IsNullOrWhiteSpace(name)) return;

            StartOperationUI($"Creating {name}...");
            await Task.Run(() =>
            {
                UpdateThreadLabel($"Worker Thread #{Environment.CurrentManagedThreadId}");
                Directory.CreateDirectory(Path.Combine(currentPath, name));
            });

            Log($"Created folder: {name}", Color.SeaGreen);
            await LoadDirectoryAsync(currentPath);
        }

        private void OpenSelectedItem()
        {
            if (lvFiles.SelectedItems.Count == 0) MessageBox.Show("حدد عنصراً أولاً.");
            else lvFiles_DoubleClick(this, EventArgs.Empty);
        }

        private async Task DeleteSelectedAsync()
        {
            if (lvFiles.SelectedItems.Count == 0) { MessageBox.Show("حدد عنصراً لحذفه."); return; }
            string path = lvFiles.SelectedItems[0].Tag?.ToString() ?? "";
            string name = Path.GetFileName(path);

            if (MessageBox.Show($"حذف '{name}' نهائياً؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            StartOperationUI($"Deleting {name}...");
            await Task.Run(() =>
            {
                UpdateThreadLabel($"Worker Thread #{Environment.CurrentManagedThreadId}");
                fileMutex.WaitOne();
                try
                {
                    if (Directory.Exists(path)) Directory.Delete(path, true);
                    else if (File.Exists(path)) File.Delete(path);
                }
                finally { fileMutex.ReleaseMutex(); }
            });

            Log($"Deleted: {name}", Color.IndianRed);
            await LoadDirectoryAsync(currentPath);
        }

        private async Task CopyOrMoveSelectedAsync()
        {
            if (lvFiles.SelectedItems.Count == 0) { MessageBox.Show("حدد عنصراً أولاً."); return; }
            string src = lvFiles.SelectedItems[0].Tag?.ToString() ?? "";
            string name = Path.GetFileName(src);

            var choice = MessageBox.Show("Yes للنسخ (Copy)\nNo للنقل (Move)", "Copy / Move", MessageBoxButtons.YesNoCancel);
            if (choice == DialogResult.Cancel) return;
            bool isCopy = (choice == DialogResult.Yes);

            using var fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog() != DialogResult.OK) return;
            string dst = Path.Combine(fbd.SelectedPath, name);

            StartOperationUI($"{(isCopy ? "Copying" : "Moving")} {name}...");
            await Task.Run(() =>
            {
                UpdateThreadLabel($"Worker Thread #{Environment.CurrentManagedThreadId}");
                fileMutex.WaitOne();
                try
                {
                    if (File.Exists(src))
                    {
                        if (isCopy) CopyFileStreamWithProgress(src, dst);
                        else { File.Move(src, dst, true); SetProgress(100); }
                    }
                    else if (Directory.Exists(src))
                    {
                        if (isCopy) CopyDirectoryRecursive(src, dst);
                        else Directory.Move(src, dst);
                        SetProgress(100);
                    }
                }
                finally { fileMutex.ReleaseMutex(); }
            });

            Log($"{(isCopy ? "Copied" : "Moved")}: {name}", Color.Teal);
            await LoadDirectoryAsync(currentPath);
        }

        private void CopyFileStreamWithProgress(string source, string dest)
        {
            using var src = new FileStream(source, FileMode.Open, FileAccess.Read);
            using var dst = new FileStream(dest, FileMode.Create, FileAccess.Write);
            byte[] buffer = new byte[81920];
            long total = src.Length, copied = 0;
            int read;
            while ((read = src.Read(buffer, 0, buffer.Length)) > 0)
            {
                dst.Write(buffer, 0, read);
                copied += read;
                SetProgress(total == 0 ? 100 : (int)((copied * 100) / total));
            }
        }

        private void CopyDirectoryRecursive(string srcDir, string dstDir)
        {
            Directory.CreateDirectory(dstDir);
            foreach (var f in Directory.GetFiles(srcDir)) File.Copy(f, Path.Combine(dstDir, Path.GetFileName(f)), true);
            foreach (var d in Directory.GetDirectories(srcDir)) CopyDirectoryRecursive(d, Path.Combine(dstDir, Path.GetFileName(d)));
        }

        private async Task WriteToFileAsync()
        {
            string? filePath = GetTargetFile();
            if (string.IsNullOrEmpty(filePath)) return;

            string content = PromptInput("Write File", "اكتب النص المراد حفظه:", "", multiline: true);
            if (string.IsNullOrEmpty(content)) return;

            var modeRes = MessageBox.Show("Yes = Append (إضافة للنص القديم)\nNo = Create (مسح القديم والكتابة من جديد)", "FileMode", MessageBoxButtons.YesNoCancel);
            if (modeRes == DialogResult.Cancel) return;
            FileMode mode = (modeRes == DialogResult.Yes) ? FileMode.Append : FileMode.Create;

            StartOperationUI("Writing to file...");
            await Task.Run(() =>
            {
                UpdateThreadLabel($"Worker Thread #{Environment.CurrentManagedThreadId}");
                fileMutex.WaitOne(); // حماية الملف بالـ Mutex
                try
                {
                    using var fs = new FileStream(filePath, mode, FileAccess.Write);
                    using var sw = new StreamWriter(fs);
                    sw.WriteLine(content);
                }
                finally { fileMutex.ReleaseMutex(); }
            });

            Log($"Wrote ({mode}) to {Path.GetFileName(filePath)}", Color.DarkOrange);
            await LoadDirectoryAsync(currentPath);
        }

        private async Task ReadFromFileAsync()
        {
            if (lvFiles.SelectedItems.Count == 0) { MessageBox.Show("حدد ملفاً لقراءته."); return; }
            string filePath = lvFiles.SelectedItems[0].Tag?.ToString() ?? "";
            if (!File.Exists(filePath)) { MessageBox.Show("اختر ملفاً وليس مجلداً."); return; }

            StartOperationUI("Reading file...");
            string content = await Task.Run(() =>
            {
                UpdateThreadLabel($"Worker Thread #{Environment.CurrentManagedThreadId}");
                fileMutex.WaitOne();
                try
                {
                    using var fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
                    using var sr = new StreamReader(fs);
                    return sr.ReadToEnd();
                }
                finally { fileMutex.ReleaseMutex(); }
            });

            CompleteOperationUI("Read completed.");
            Log($"Read file: {Path.GetFileName(filePath)}", Color.Purple);
            ShowTextViewerDialog(Path.GetFileName(filePath), content);
        }

        private async Task StartSearchAsync()
        {
            if (!EnsureValidDirectory()) return;
            string keyword = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                keyword = PromptInput("Search", "أدخل اسم الملف أو الامتداد:", "");
                if (string.IsNullOrWhiteSpace(keyword)) return;
                txtSearch.Text = keyword;
            }

            cts?.Cancel();
            cts = new CancellationTokenSource();
            var token = cts.Token;

            StartOperationUI($"Searching '{keyword}'...");
            lvFiles.Items.Clear();

            var found = await Task.Run(() =>
            {
                UpdateThreadLabel($"Search Thread #{Environment.CurrentManagedThreadId}");
                var results = new List<ListViewItem>();
                SearchRecursive(currentPath, keyword, results, token);
                return results;
            });

            lvFiles.BeginUpdate();
            lvFiles.Items.AddRange(found.ToArray());
            lvFiles.EndUpdate();

            CompleteOperationUI($"Found {found.Count} matches.");
            Log($"Search '{keyword}': {found.Count} results.", Color.Indigo);
        }

        private void SearchRecursive(string dir, string keyword, List<ListViewItem> results, CancellationToken token)
        {
            if (token.IsCancellationRequested) return;
            try
            {
                foreach (var file in Directory.GetFiles(dir))
                {
                    if (Path.GetFileName(file).Contains(keyword.Replace("*", ""), StringComparison.OrdinalIgnoreCase))
                    {
                        var fi = new FileInfo(file);
                        var item = new ListViewItem(fi.Name, GetIconIndex(fi.Extension));
                        item.SubItems.AddRange(new[] { fi.Extension.ToUpper(), FormatSize(fi.Length), fi.LastWriteTime.ToString("yyyy-MM-dd HH:mm") });
                        item.Tag = fi.FullName;
                        results.Add(item);
                    }
                }
                foreach (var sub in Directory.GetDirectories(dir)) SearchRecursive(sub, keyword, results, token);
            }
            catch { }
        }

        // =========================================================
        // 4. Get Drive Info باستخدام BackgroundWorker ودواله التلاتة
        // =========================================================
        private void StartDriveInfoWorker()
        {
            if (!driveWorker.IsBusy)
            {
                StartOperationUI("Reading Drives (BackgroundWorker)...");
                driveWorker.RunWorkerAsync();
            }
        }

        private void DriveWorker_DoWork(object? sender, DoWorkEventArgs e)
        {
            UpdateThreadLabel($"BackgroundWorker Thread #{Environment.CurrentManagedThreadId}");
            var drives = DriveInfo.GetDrives().Where(x => x.IsReady).ToList();
            var sb = new StringBuilder();

            for (int i = 0; i < drives.Count; i++)
            {
                var d = drives[i];
                double freePct = 100.0 * d.AvailableFreeSpace / d.TotalSize;
                sb.AppendLine($"Drive: {d.Name} ({d.VolumeLabel}) | {d.DriveFormat}");
                sb.AppendLine($"  Total: {FormatSize(d.TotalSize)} | Free: {FormatSize(d.AvailableFreeSpace)} ({freePct:F1}% free)\n");
                driveWorker.ReportProgress((int)(((i + 1) / (double)drives.Count) * 100));
            }
            e.Result = sb.ToString();
        }

        private void DriveWorker_ProgressChanged(object? sender, ProgressChangedEventArgs e)
        {
            pbOperation.Value = e.ProgressPercentage;
            lblPercent.Text = $"{e.ProgressPercentage}%";
        }

        private void DriveWorker_RunWorkerCompleted(object? sender, RunWorkerCompletedEventArgs e)
        {
            CompleteOperationUI("Drive info ready.");
            Log("Drive info fetched via BackgroundWorker.", Color.FromArgb(30, 90, 180));
            if (e.Result != null) ShowTextViewerDialog("System Drive Info", e.Result.ToString()!);
        }

        // =========================================================
        // 5. دوال مساعدة (UI Helpers & Dialogs)
        // =========================================================
        private void StartOperationUI(string text)
        {
            if (InvokeRequired) { Invoke(() => StartOperationUI(text)); return; }
            lblCurrentTask.Text = text; pbOperation.Value = 30; lblPercent.Text = "30%";
        }

        private void SetProgress(int percent)
        {
            percent = Math.Clamp(percent, 0, 100);
            if (InvokeRequired) { Invoke(() => SetProgress(percent)); return; }
            pbOperation.Value = percent; lblPercent.Text = $"{percent}%";
        }

        private void CompleteOperationUI(string text)
        {
            if (InvokeRequired) { Invoke(() => CompleteOperationUI(text)); return; }
            lblCurrentTask.Text = text; pbOperation.Value = 100; lblPercent.Text = "100%";
            lblThreadInfo.Text = "Running in: Idle (UI Thread)";
        }

        private void UpdateThreadLabel(string text)
        {
            if (InvokeRequired) { Invoke(() => UpdateThreadLabel(text)); return; }
            lblThreadInfo.Text = $"Running in: {text}";
        }

        private void Log(string msg, Color color)
        {
            if (InvokeRequired) { Invoke(() => Log(msg, color)); return; }
            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionColor = Color.Gray; rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss}] ");
            rtbLog.SelectionColor = color; rtbLog.AppendText(msg + Environment.NewLine);
            rtbLog.ScrollToCaret();
        }

        private void ClearDetails()
        {
            lblDetailName.Text = lblDetailPath.Text = lblDetailExt.Text = lblDetailSize.Text =
            lblDetailAttr.Text = lblDetailCreated.Text = lblDetailMod.Text = "-";
            pictureBox1.Image = null;
        }

        private bool EnsureValidDirectory()
        {
            if (string.IsNullOrEmpty(currentPath) || currentPath == "This PC" || !Directory.Exists(currentPath))
            {
                MessageBox.Show("افتح مجلداً أولاً."); return false;
            }
            return true;
        }

        private string? GetTargetFile()
        {
            if (lvFiles.SelectedItems.Count > 0 && File.Exists(lvFiles.SelectedItems[0].Tag?.ToString()))
                return lvFiles.SelectedItems[0].Tag?.ToString();
            if (!EnsureValidDirectory()) return null;
            string name = PromptInput("Target File", "اسم الملف النصي:", "output.txt");
            return string.IsNullOrWhiteSpace(name) ? null : Path.Combine(currentPath, name);
        }

        private static string FormatSize(long bytes)
        {
            string[] units = { "B", "KB", "MB", "GB", "TB" };
            double size = bytes; int i = 0;
            while (size >= 1024 && i < units.Length - 1) { size /= 1024; i++; }
            return $"{size:0.##} {units[i]}";
        }

        private static int GetIconIndex(string ext) => ext.ToLower() switch
        {
            ".jpg" or ".jpeg" or ".png" or ".gif" => 3,
            ".mp3" or ".wav" => 4,
            ".mp4" or ".avi" or ".mkv" => 5,
            _ => 2
        };

        private static string PromptInput(string title, string promptText, string defaultVal, bool multiline = false)
        {
            using Form f = new Form { Width = 420, Height = multiline ? 260 : 165, Text = title, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false };
            Label lbl = new Label { Left = 15, Top = 12, Width = 370, Text = promptText };
            TextBox txt = new TextBox { Left = 15, Top = 38, Width = 370, Height = multiline ? 130 : 25, Multiline = multiline, Text = defaultVal };
            Button ok = new Button { Text = "OK", Left = 225, Width = 75, Top = multiline ? 180 : 80, DialogResult = DialogResult.OK };
            Button cancel = new Button { Text = "Cancel", Left = 310, Width = 75, Top = multiline ? 180 : 80, DialogResult = DialogResult.Cancel };
            f.Controls.AddRange(new Control[] { lbl, txt, ok, cancel });
            if (!multiline) f.AcceptButton = ok;
            return f.ShowDialog() == DialogResult.OK ? txt.Text : string.Empty;
        }

        private static void ShowTextViewerDialog(string title, string content)
        {
            using Form f = new Form { Width = 500, Height = 380, Text = title, StartPosition = FormStartPosition.CenterParent };
            f.Controls.Add(new RichTextBox { Dock = DockStyle.Fill, ReadOnly = true, Font = new Font("Consolas", 10f), Text = content });
            f.ShowDialog();
        }

        private void lblBadge_Click(object? sender, EventArgs e) { }
        private void label1_Click(object? sender, EventArgs e) { }
        private void picLogo_Click(object? sender, EventArgs e) { }
        private void pnlQuickAccess_Paint(object? sender, PaintEventArgs e) { }
        private void label2_Click(object? sender, EventArgs e) { }
        private void lvFiles_DoubleClick_1(object? sender, EventArgs e) { }
    }
}
