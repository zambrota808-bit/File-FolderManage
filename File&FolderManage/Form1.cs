using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace File_FolderManage
{
    public partial class lblQuickTitle : Form
    {
        private string currentPath = string.Empty;
        private CancellationTokenSource? cts;

        public lblQuickTitle()
        {
            InitializeComponent();
            WireUpEvents();
        }

        private void WireUpEvents()
        {
            this.Load += Form_Load;

            // التنقل والمسار
            btnBrowse.Click += btnBrowse_Click;
            textBox1.KeyDown += textBox1_KeyDown;
            lvFiles.SelectedIndexChanged += lvFiles_SelectedIndexChanged;
            lvFiles.DoubleClick += lvFiles_DoubleClick;

            // البحث
            btnSearch.Click += async (s, e) => await StartSearchAsync();
            btnSearchOp.Click += async (s, e) => await StartSearchAsync();
            txtSearch.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await StartSearchAsync();
                }
            };

            // أزرار العمليات الـ 9
            btnCreateFile.Click += async (s, e) => await CreateFileAsync();
            btnCreateFolder.Click += async (s, e) => await CreateFolderAsync();
            btnOpen.Click += (s, e) => OpenSelectedItem();
            btnDelete.Click += async (s, e) => await DeleteSelectedAsync();
            btnCopyMove.Click += async (s, e) => await CopyOrMoveSelectedAsync();
            btnWriteFile.Click += async (s, e) => await WriteToFileAsync();
            btnReadFile.Click += async (s, e) => await ReadFromFileAsync();
            btnDriveInfo.Click += async (s, e) => await ShowDriveInfoAsync();
        }

        private async void Form_Load(object? sender, EventArgs e)
        {
            // ضبط أبعاد جدول الملفات ليملى البانل بالكامل
            lvFiles.Dock = DockStyle.Fill;

            // تحميل سطح المكتب كبداية افتراضية
            string desktop = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            Log("Application started successfully.", Color.FromArgb(30, 90, 180));
            await LoadDirectoryAsync(desktop);
        }

        // =========================================================
        // 1. تحميل الملفات والمجلدات بالـ Multithreading (Task.Run)
        // =========================================================
        private async Task LoadDirectoryAsync(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;

            if (path == "This PC")
            {
                await LoadDrivesAsync();
                return;
            }

            if (!Directory.Exists(path))
            {
                MessageBox.Show("المسار غير موجود أو لا يمكن الوصول إليه.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentPath = path;
            textBox1.Text = currentPath;
            ClearFileDetails();

            StartOperationUI($"Loading: {(string.IsNullOrEmpty(Path.GetFileName(path)) ? path : Path.GetFileName(path))}");
            try
            {
                var items = await Task.Run(() =>
                {
                    int threadId = Environment.CurrentManagedThreadId;
                    UpdateThreadLabel($"Worker Thread #{threadId}");

                    var result = new List<ListViewItem>();
                    var dirInfo = new DirectoryInfo(path);

                    // 1. المجلدات أولاً
                    foreach (var dir in dirInfo.GetDirectories())
                    {
                        try
                        {
                            if ((dir.Attributes & FileAttributes.System) != 0) continue;

                            var item = new ListViewItem(dir.Name, 2); // أيقونة الفولدر
                            item.SubItems.Add("Folder");
                            item.SubItems.Add("-");
                            item.SubItems.Add(dir.LastWriteTime.ToString("yyyy-MM-dd HH:mm"));
                            item.Tag = dir.FullName;
                            result.Add(item);
                        }
                        catch { /* تجاهل المجلدات المحمية */ }
                    }

                    // 2. الملفات ثانياً
                    foreach (var file in dirInfo.GetFiles())
                    {
                        try
                        {
                            if ((file.Attributes & FileAttributes.System) != 0) continue;

                            string ext = string.IsNullOrEmpty(file.Extension) ? "File" : file.Extension.ToUpper().TrimStart('.') + " File";
                            var item = new ListViewItem(file.Name, GetIconIndexForExtension(file.Extension));
                            item.SubItems.Add(ext);
                            item.SubItems.Add(FormatSize(file.Length));
                            item.SubItems.Add(file.LastWriteTime.ToString("yyyy-MM-dd HH:mm"));
                            item.Tag = file.FullName;
                            result.Add(item);
                        }
                        catch { }
                    }

                    return result;
                });

                lvFiles.BeginUpdate();
                lvFiles.Items.Clear();
                lvFiles.Items.AddRange(items.ToArray());
                lvFiles.EndUpdate();

                CompleteOperationUI($"Loaded {items.Count} items.");
                Log($"Opened: {currentPath} ({items.Count} items)", Color.DimGray);
            }
            catch (Exception ex)
            {
                CompleteOperationUI("Error loading folder.");
                Log($"Error: {ex.Message}", Color.Crimson);
            }
        }

        private async Task LoadDrivesAsync()
        {
            currentPath = "This PC";
            textBox1.Text = "This PC";
            ClearFileDetails();
            StartOperationUI("Loading Drives...");

            var driveItems = await Task.Run(() =>
            {
                UpdateThreadLabel($"Worker Thread #{Environment.CurrentManagedThreadId}");
                var list = new List<ListViewItem>();
                foreach (var drive in DriveInfo.GetDrives().Where(d => d.IsReady))
                {
                    string label = string.IsNullOrEmpty(drive.VolumeLabel) ? "Local Disk" : drive.VolumeLabel;
                    var item = new ListViewItem($"{label} ({drive.Name.TrimEnd('\\')})", 6);
                    item.SubItems.Add(drive.DriveType.ToString());
                    item.SubItems.Add($"{FormatSize(drive.AvailableFreeSpace)} free / {FormatSize(drive.TotalSize)}");
                    item.SubItems.Add("-");
                    item.Tag = drive.RootDirectory.FullName;
                    list.Add(item);
                }
                return list;
            });

            lvFiles.BeginUpdate();
            lvFiles.Items.Clear();
            lvFiles.Items.AddRange(driveItems.ToArray());
            lvFiles.EndUpdate();

            CompleteOperationUI("Drives loaded.");
            Log("Loaded system drives (This PC).", Color.DimGray);
        }

        // =========================================================
        // 2. التنقل من Quick Access و Browse وشريط المسار
        // =========================================================
        private async void lvQuickAccess_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lvQuickAccess.SelectedItems.Count == 0) return;

            string selected = lvQuickAccess.SelectedItems[0].Text;
            string targetPath = selected switch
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

        private async void btnBrowse_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "اختر المجلد المراد فتحه",
                UseDescriptionForTitle = true
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                await LoadDirectoryAsync(dialog.SelectedPath);
            }
        }

        private async void textBox1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await LoadDirectoryAsync(textBox1.Text.Trim());
            }
        }

        private async void lvFiles_DoubleClick(object? sender, EventArgs e)
        {
            if (lvFiles.SelectedItems.Count == 0) return;
            string fullPath = lvFiles.SelectedItems[0].Tag?.ToString() ?? "";

            if (Directory.Exists(fullPath))
                await LoadDirectoryAsync(fullPath);
            else if (File.Exists(fullPath))
                OpenFileWithDefaultApp(fullPath);
        }

        // =========================================================
        // 3. عرض تفاصيل العنصر المحدد في File Details
        // =========================================================
        private void lvFiles_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lvFiles.SelectedItems.Count == 0)
            {
                ClearFileDetails();
                return;
            }

            string fullPath = lvFiles.SelectedItems[0].Tag?.ToString() ?? "";
            if (string.IsNullOrEmpty(fullPath)) return;

            try
            {
                if (Directory.Exists(fullPath))
                {
                    var dir = new DirectoryInfo(fullPath);
                    lblDetailName.Text = dir.Name;
                    lblDetailPath.Text = dir.FullName;
                    lblDetailExt.Text = "Folder";
                    lblDetailSize.Text = "Directory";
                    lblDetailAttr.Text = dir.Attributes.ToString();
                    lblDetailCreated.Text = dir.CreationTime.ToString("yyyy-MM-dd HH:mm");
                    lblDetailMod.Text = dir.LastWriteTime.ToString("yyyy-MM-dd HH:mm");

                    if (imgListQuick.Images.Count > 2)
                        pictureBox1.Image = imgListQuick.Images[2];
                }
                else if (File.Exists(fullPath))
                {
                    var file = new FileInfo(fullPath);
                    lblDetailName.Text = file.Name;
                    lblDetailPath.Text = file.FullName;
                    lblDetailExt.Text = string.IsNullOrEmpty(file.Extension) ? "None" : file.Extension;
                    lblDetailSize.Text = FormatSize(file.Length);
                    lblDetailAttr.Text = file.Attributes.ToString();
                    lblDetailCreated.Text = file.CreationTime.ToString("yyyy-MM-dd HH:mm");
                    lblDetailMod.Text = file.LastWriteTime.ToString("yyyy-MM-dd HH:mm");

                    // استخراج أيقونة الملف الحقيقية من الويندوز تلقائياً
                    Icon? sysIcon = Icon.ExtractAssociatedIcon(fullPath);
                    if (sysIcon != null)
                        pictureBox1.Image = sysIcon.ToBitmap();
                }
            }
            catch { }
        }

        private void ClearFileDetails()
        {
            lblDetailName.Text = "-";
            lblDetailPath.Text = "-";
            lblDetailExt.Text = "-";
            lblDetailSize.Text = "-";
            lblDetailAttr.Text = "-";
            lblDetailCreated.Text = "-";
            lblDetailMod.Text = "-";
            pictureBox1.Image = null;
        }

        // =========================================================
        // 4. العمليات الـ 9 (Multithreaded Operations)
        // =========================================================

        // (1) Create File
        private async Task CreateFileAsync()
        {
            if (!EnsureValidDirectory()) return;

            string fileName = PromptInput("Create New File", "أدخل اسم الملف مع الامتداد (مثال: notes.txt):", "NewFile.txt");
            if (string.IsNullOrWhiteSpace(fileName)) return;

            string fullPath = Path.Combine(currentPath, fileName);
            StartOperationUI($"Creating file: {fileName}");

            try
            {
                await Task.Run(() =>
                {
                    UpdateThreadLabel($"Worker Thread #{Environment.CurrentManagedThreadId}");
                    if (File.Exists(fullPath))
                        throw new IOException("الملف موجود بالفعل!");

                    using var fs = File.Create(fullPath);
                });

                Log($"Created file: {fileName}", Color.SeaGreen);
                await LoadDirectoryAsync(currentPath);
            }
            catch (Exception ex)
            {
                CompleteOperationUI("Create file failed.");
                Log($"Failed to create file: {ex.Message}", Color.Crimson);
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // (2) Create Folder
        private async Task CreateFolderAsync()
        {
            if (!EnsureValidDirectory()) return;

            string folderName = PromptInput("Create New Folder", "أدخل اسم المجلد الجديد:", "New Folder");
            if (string.IsNullOrWhiteSpace(folderName)) return;

            string fullPath = Path.Combine(currentPath, folderName);
            StartOperationUI($"Creating folder: {folderName}");

            try
            {
                await Task.Run(() =>
                {
                    UpdateThreadLabel($"Worker Thread #{Environment.CurrentManagedThreadId}");
                    if (Directory.Exists(fullPath))
                        throw new IOException("المجلد موجود بالفعل!");

                    Directory.CreateDirectory(fullPath);
                });

                Log($"Created folder: {folderName}", Color.SeaGreen);
                await LoadDirectoryAsync(currentPath);
            }
            catch (Exception ex)
            {
                CompleteOperationUI("Create folder failed.");
                Log($"Failed to create folder: {ex.Message}", Color.Crimson);
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // (3) Open (File / Folder)
        private void OpenSelectedItem()
        {
            if (lvFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("من فضلك حدد ملفاً أو مجلداً أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            lvFiles_DoubleClick(this, EventArgs.Empty);
        }

        private void OpenFileWithDefaultApp(string filePath)
        {
            try
            {
                Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
                Log($"Opened file: {Path.GetFileName(filePath)}", Color.FromArgb(30, 90, 180));
            }
            catch (Exception ex)
            {
                Log($"Cannot open file: {ex.Message}", Color.Crimson);
                MessageBox.Show($"تعذر فتح الملف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // (4) Delete (File / Folder)
        private async Task DeleteSelectedAsync()
        {
            if (lvFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("حدد ملفاً أو مجلداً لحذفه أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string targetPath = lvFiles.SelectedItems[0].Tag?.ToString() ?? "";
            string name = Path.GetFileName(targetPath);

            var confirm = MessageBox.Show($"هل أنت متأكد من حذف '{name}' نهائياً؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            StartOperationUI($"Deleting: {name}");

            try
            {
                await Task.Run(() =>
                {
                    UpdateThreadLabel($"Worker Thread #{Environment.CurrentManagedThreadId}");
                    if (Directory.Exists(targetPath))
                        Directory.Delete(targetPath, recursive: true);
                    else if (File.Exists(targetPath))
                        File.Delete(targetPath);
                });

                Log($"Deleted: {name}", Color.IndianRed);
                await LoadDirectoryAsync(currentPath);
            }
            catch (Exception ex)
            {
                CompleteOperationUI("Delete failed.");
                Log($"Delete error: {ex.Message}", Color.Crimson);
                MessageBox.Show($"فشل الحذف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // (5) Copy / Move
        private async Task CopyOrMoveSelectedAsync()
        {
            if (lvFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("حدد ملفاً أو مجلداً لنسخه أو نقله.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string sourcePath = lvFiles.SelectedItems[0].Tag?.ToString() ?? "";
            string itemName = Path.GetFileName(sourcePath);

            var choice = MessageBox.Show(
                "اضغط [Yes] لـ النسخ (Copy)\nاضغط [No] لـ النقل (Move)\nاضغط [Cancel] للإلغاء",
                "Copy or Move",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (choice == DialogResult.Cancel) return;
            bool isCopy = (choice == DialogResult.Yes);

            using var folderDialog = new FolderBrowserDialog { Description = "اختر المجلد الوجهة (Destination)" };
            if (folderDialog.ShowDialog() != DialogResult.OK) return;

            string destPath = Path.Combine(folderDialog.SelectedPath, itemName);
            StartOperationUI($"{(isCopy ? "Copying" : "Moving")}: {itemName}");

            try
            {
                await Task.Run(() =>
                {
                    UpdateThreadLabel($"Worker Thread #{Environment.CurrentManagedThreadId}");

                    if (File.Exists(sourcePath))
                    {
                        if (isCopy)
                            CopyFileWithProgress(sourcePath, destPath);
                        else
                        {
                            if (File.Exists(destPath)) File.Delete(destPath);
                            File.Move(sourcePath, destPath);
                            SetProgress(100);
                        }
                    }
                    else if (Directory.Exists(sourcePath))
                    {
                        if (isCopy)
                        {
                            CopyDirectoryRecursive(sourcePath, destPath);
                            SetProgress(100);
                        }
                        else
                        {
                            Directory.Move(sourcePath, destPath);
                            SetProgress(100);
                        }
                    }
                });

                Log($"{(isCopy ? "Copied" : "Moved")} '{itemName}' -> {folderDialog.SelectedPath}", Color.Teal);
                await LoadDirectoryAsync(currentPath);
            }
            catch (Exception ex)
            {
                CompleteOperationUI("Operation failed.");
                Log($"Copy/Move error: {ex.Message}", Color.Crimson);
                MessageBox.Show(ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CopyFileWithProgress(string source, string dest)
        {
            const int bufferSize = 81920; // 80 KB
            using var srcStream = new FileStream(source, FileMode.Open, FileAccess.Read);
            using var dstStream = new FileStream(dest, FileMode.Create, FileAccess.Write);

            long totalBytes = srcStream.Length;
            long copiedBytes = 0;
            byte[] buffer = new byte[bufferSize];
            int bytesRead;

            while ((bytesRead = srcStream.Read(buffer, 0, buffer.Length)) > 0)
            {
                dstStream.Write(buffer, 0, bytesRead);
                copiedBytes += bytesRead;
                int percent = totalBytes == 0 ? 100 : (int)((copiedBytes * 100) / totalBytes);
                SetProgress(percent);
            }
        }

        private void CopyDirectoryRecursive(string sourceDir, string destDir)
        {
            Directory.CreateDirectory(destDir);
            foreach (var file in Directory.GetFiles(sourceDir))
            {
                string targetFile = Path.Combine(destDir, Path.GetFileName(file));
                File.Copy(file, targetFile, overwrite: true);
            }
            foreach (var subDir in Directory.GetDirectories(sourceDir))
            {
                string targetSubDir = Path.Combine(destDir, Path.GetFileName(subDir));
                CopyDirectoryRecursive(subDir, targetSubDir);
            }
        }

        // (6) Write File
        private async Task WriteToFileAsync()
        {
            string? filePath = GetSelectedFileOrCreatePrompt();
            if (string.IsNullOrEmpty(filePath)) return;

            string content = PromptInput("Write to File", $"اكتب النص المراد حفظه في {Path.GetFileName(filePath)}:", "", multiline: true);
            if (content == null) return;

            StartOperationUI($"Writing to: {Path.GetFileName(filePath)}");

            try
            {
                await Task.Run(async () =>
                {
                    UpdateThreadLabel($"Worker Thread #{Environment.CurrentManagedThreadId}");
                    await File.WriteAllTextAsync(filePath, content);
                });

                Log($"Wrote {content.Length} chars to {Path.GetFileName(filePath)}", Color.DarkOrange);
                await LoadDirectoryAsync(currentPath);
            }
            catch (Exception ex)
            {
                CompleteOperationUI("Write failed.");
                Log($"Write error: {ex.Message}", Color.Crimson);
            }
        }

        // (7) Read File
        private async Task ReadFromFileAsync()
        {
            if (lvFiles.SelectedItems.Count == 0)
            {
                MessageBox.Show("حدد ملفاً نصياً لقراءته أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string filePath = lvFiles.SelectedItems[0].Tag?.ToString() ?? "";
            if (!File.Exists(filePath))
            {
                MessageBox.Show("العنصر المحدد مجلد وليس ملفاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            StartOperationUI($"Reading: {Path.GetFileName(filePath)}");

            try
            {
                string content = await Task.Run(async () =>
                {
                    UpdateThreadLabel($"Worker Thread #{Environment.CurrentManagedThreadId}");
                    return await File.ReadAllTextAsync(filePath);
                });

                CompleteOperationUI("File read completed.");
                Log($"Read file: {Path.GetFileName(filePath)} ({content.Length} chars)", Color.Purple);

                ShowTextViewerDialog(Path.GetFileName(filePath), content);
            }
            catch (Exception ex)
            {
                CompleteOperationUI("Read failed.");
                Log($"Read error: {ex.Message}", Color.Crimson);
            }
        }

        // (8) Search Files (Parallel / Async Search)
        private async Task StartSearchAsync()
        {
            if (!EnsureValidDirectory()) return;

            string keyword = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                keyword = PromptInput("Search Files", "أدخل اسم الملف أو الامتداد للبحث عنه (مثال: *.pdf أو report):", "");
                if (string.IsNullOrWhiteSpace(keyword)) return;
                txtSearch.Text = keyword;
            }

            cts?.Cancel();
            cts = new CancellationTokenSource();
            var token = cts.Token;

            StartOperationUI($"Searching for '{keyword}'...");
            lvFiles.Items.Clear();

            try
            {
                var foundItems = await Task.Run(() =>
                {
                    UpdateThreadLabel($"Search Thread #{Environment.CurrentManagedThreadId}");
                    var matches = new List<ListViewItem>();
                    SearchRecursive(currentPath, keyword, matches, token);
                    return matches;
                }, token);

                lvFiles.BeginUpdate();
                lvFiles.Items.AddRange(foundItems.ToArray());
                lvFiles.EndUpdate();

                CompleteOperationUI($"Found {foundItems.Count} matches.");
                Log($"Search '{keyword}' found {foundItems.Count} results.", Color.Indigo);
            }
            catch (OperationCanceledException)
            {
                CompleteOperationUI("Search canceled.");
            }
            catch (Exception ex)
            {
                CompleteOperationUI("Search error.");
                Log($"Search error: {ex.Message}", Color.Crimson);
            }
        }

        private void SearchRecursive(string dir, string keyword, List<ListViewItem> results, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            try
            {
                foreach (var file in Directory.GetFiles(dir))
                {
                    string fileName = Path.GetFileName(file);
                    bool isMatch = keyword.Contains('*')
                        ? fileName.EndsWith(keyword.Replace("*", ""), StringComparison.OrdinalIgnoreCase)
                        : fileName.Contains(keyword, StringComparison.OrdinalIgnoreCase);

                    if (isMatch)
                    {
                        var fi = new FileInfo(file);
                        var item = new ListViewItem(fi.Name, GetIconIndexForExtension(fi.Extension));
                        item.SubItems.Add(fi.Extension.ToUpper());
                        item.SubItems.Add(FormatSize(fi.Length));
                        item.SubItems.Add(fi.LastWriteTime.ToString("yyyy-MM-dd HH:mm"));
                        item.Tag = fi.FullName;
                        results.Add(item);
                    }
                }

                foreach (var subDir in Directory.GetDirectories(dir))
                {
                    SearchRecursive(subDir, keyword, results, token);
                }
            }
            catch (UnauthorizedAccessException) { }
            catch (PathTooLongException) { }
        }

        // (9) Get Drive Info
        private async Task ShowDriveInfoAsync()
        {
            StartOperationUI("Reading Drive Information...");

            string report = await Task.Run(() =>
            {
                UpdateThreadLabel($"Worker Thread #{Environment.CurrentManagedThreadId}");
                var lines = new List<string>();

                foreach (var d in DriveInfo.GetDrives().Where(x => x.IsReady))
                {
                    double usedPercent = 100.0 * (d.TotalSize - d.AvailableFreeSpace) / d.TotalSize;
                    lines.Add(
                        $"Drive: {d.Name} ({d.VolumeLabel})\n" +
                        $"  • Type: {d.DriveType} | Format: {d.DriveFormat}\n" +
                        $"  • Total Size: {FormatSize(d.TotalSize)}\n" +
                        $"  • Free Space: {FormatSize(d.AvailableFreeSpace)} ({100 - usedPercent:F1}% free)\n" +
                        new string('-', 42));
                }
                return string.Join("\n", lines);
            });

            CompleteOperationUI("Drive info ready.");
            Log("Retrieved system drive information.", Color.FromArgb(30, 90, 180));
            ShowTextViewerDialog("System Drive Information", report);
        }

        // =========================================================
        // 5. دوال مساعدة للواجهة والـ Multithreading (Thread-Safe UI)
        // =========================================================
        private void StartOperationUI(string taskText)
        {
            if (InvokeRequired) { Invoke(() => StartOperationUI(taskText)); return; }
            lblCurrentTask.Text = taskText;
            pbOperation.Value = 30;
            lblPercent.Text = "30%";
        }

        private void SetProgress(int percent)
        {
            percent = Math.Clamp(percent, 0, 100);
            if (InvokeRequired) { Invoke(() => SetProgress(percent)); return; }
            pbOperation.Value = percent;
            lblPercent.Text = $"{percent}%";
        }

        private void CompleteOperationUI(string statusText)
        {
            if (InvokeRequired) { Invoke(() => CompleteOperationUI(statusText)); return; }
            lblCurrentTask.Text = statusText;
            pbOperation.Value = 100;
            lblPercent.Text = "100%";
            lblThreadInfo.Text = "Running in: Idle (UI Thread)";
        }

        private void UpdateThreadLabel(string threadText)
        {
            if (InvokeRequired) { Invoke(() => UpdateThreadLabel(threadText)); return; }
            lblThreadInfo.Text = $"Running in: {threadText}";
        }

        private void Log(string message, Color color)
        {
            if (InvokeRequired) { Invoke(() => Log(message, color)); return; }
            rtbLog.SelectionStart = rtbLog.TextLength;
            rtbLog.SelectionLength = 0;
            rtbLog.SelectionColor = Color.Gray;
            rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss}] ");
            rtbLog.SelectionColor = color;
            rtbLog.AppendText(message + Environment.NewLine);
            rtbLog.ScrollToCaret();
        }

        private bool EnsureValidDirectory()
        {
            if (string.IsNullOrEmpty(currentPath) || currentPath == "This PC" || !Directory.Exists(currentPath))
            {
                MessageBox.Show("افتح مجلداً أولاً لتنفيذ هذه العملية بداخله.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            return true;
        }

        private string? GetSelectedFileOrCreatePrompt()
        {
            if (lvFiles.SelectedItems.Count > 0)
            {
                string selected = lvFiles.SelectedItems[0].Tag?.ToString() ?? "";
                if (File.Exists(selected)) return selected;
            }

            if (!EnsureValidDirectory()) return null;
            string name = PromptInput("Target File", "حدد اسماً للملف النصي للكتابة بداخله:", "output.txt");
            return string.IsNullOrWhiteSpace(name) ? null : Path.Combine(currentPath, name);
        }

        private static string FormatSize(long bytes)
        {
            string[] units = { "B", "KB", "MB", "GB", "TB" };
            double size = bytes;
            int unitIndex = 0;
            while (size >= 1024 && unitIndex < units.Length - 1)
            {
                size /= 1024;
                unitIndex++;
            }
            return $"{size:0.##} {units[unitIndex]}";
        }

        private static int GetIconIndexForExtension(string ext)
        {
            return ext.ToLower() switch
            {
                ".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp" => 3, // Pictures icon
                ".mp3" or ".wav" or ".flac" => 4,                     // Music icon
                ".mp4" or ".avi" or ".mkv" => 5,                      // Video icon
                _ => 2                                                // Default document icon
            };
        }

        // نافذة إدخال سريعة مدمجة بدون الحاجة لـ VisualBasic
        private static string PromptInput(string title, string promptText, string defaultValue, bool multiline = false)
        {
            using Form prompt = new Form()
            {
                Width = 440,
                Height = multiline ? 280 : 175,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = title,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label lbl = new Label() { Left = 16, Top = 15, Width = 390, Text = promptText, Font = new Font("Segoe UI", 9.5f) };
            TextBox txt = new TextBox()
            {
                Left = 16,
                Top = 45,
                Width = 390,
                Height = multiline ? 135 : 27,
                Multiline = multiline,
                ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None,
                Text = defaultValue,
                Font = new Font("Segoe UI", 9.5f)
            };

            Button okBtn = new Button()
            {
                Text = "OK",
                Left = 240,
                Width = 80,
                Top = multiline ? 192 : 90,
                DialogResult = DialogResult.OK,
                BackColor = Color.FromArgb(30, 90, 180),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            Button cancelBtn = new Button()
            {
                Text = "Cancel",
                Left = 326,
                Width = 80,
                Top = multiline ? 192 : 90,
                DialogResult = DialogResult.Cancel,
                FlatStyle = FlatStyle.Flat
            };

            prompt.Controls.AddRange(new Control[] { lbl, txt, okBtn, cancelBtn });
            if (!multiline) prompt.AcceptButton = okBtn;
            prompt.CancelButton = cancelBtn;

            return prompt.ShowDialog() == DialogResult.OK ? txt.Text : string.Empty;
        }

        private static void ShowTextViewerDialog(string title, string content)
        {
            using Form viewer = new Form()
            {
                Width = 520,
                Height = 400,
                Text = title,
                StartPosition = FormStartPosition.CenterParent
            };

            RichTextBox box = new RichTextBox()
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Font = new Font("Consolas", 10f),
                Text = content,
                BackColor = Color.White
            };

            viewer.Controls.Add(box);
            viewer.ShowDialog();
        }

        // أحداث فارغة مربوطة في ملف Designer لمنع أي خطأ
        private void lblBadge_Click(object? sender, EventArgs e) { }
        private void label1_Click(object? sender, EventArgs e) { }
        private void picLogo_Click(object? sender, EventArgs e) { }
        private void pnlQuickAccess_Paint(object? sender, PaintEventArgs e) { }
        private void label2_Click(object? sender, EventArgs e) { }
    }
}