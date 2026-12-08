namespace File_FolderManage
{
    partial class lblQuickTitle
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Label lblBadge;
            ListViewItem listViewItem1 = new ListViewItem(new string[] { "This PC" }, 0, Color.Empty, Color.Empty, new Font("Calibri", 13.8F, FontStyle.Bold));
            ListViewItem listViewItem2 = new ListViewItem(new string[] { "Desktop" }, 1, Color.Empty, Color.Empty, new Font("Calibri", 13.8F, FontStyle.Bold));
            ListViewItem listViewItem3 = new ListViewItem(new string[] { "Documents" }, 2, Color.Empty, Color.Empty, new Font("Calibri", 13.8F, FontStyle.Bold));
            ListViewItem listViewItem4 = new ListViewItem(new string[] { "Pictures" }, 3, Color.Empty, Color.Empty, new Font("Calibri", 13.8F, FontStyle.Bold));
            ListViewItem listViewItem5 = new ListViewItem(new string[] { "Music" }, 4, Color.Empty, Color.Empty, new Font("Calibri", 13.8F, FontStyle.Bold));
            ListViewItem listViewItem6 = new ListViewItem(new string[] { "Video" }, 5, Color.Empty, Color.Empty, new Font("Calibri", 13.8F, FontStyle.Bold));
            ListViewItem listViewItem7 = new ListViewItem(new string[] { "Local Disk (C:)" }, 6, Color.Empty, Color.Empty, new Font("Calibri", 13.8F, FontStyle.Bold));
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(lblQuickTitle));
            pnlHeader = new Panel();
            lblSubtitle = new Label();
            lblTitle = new Label();
            picLogo = new PictureBox();
            pnlQuickAccess = new Panel();
            lvQuickAccess = new ListView();
            imgListQuick = new ImageList(components);
            lblQuickAccessTitle = new Label();
            pnlCenter = new Panel();
            lvFiles = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            lblPath = new Label();
            textBox1 = new TextBox();
            btnBrowse = new Button();
            txtSearch = new TextBox();
            btnSearch = new Button();
            pnlOperations = new Panel();
            btnDriveInfo = new Button();
            imgListButtons = new ImageList(components);
            btnSearchOp = new Button();
            btnOpen = new Button();
            btnCopyMove = new Button();
            btnWriteFile = new Button();
            btnReadFile = new Button();
            btnDelete = new Button();
            btnCreateFolder = new Button();
            btnCreateFile = new Button();
            lblOperations = new Label();
            pnlCurrentOp = new Panel();
            lblThreadInfo = new Label();
            lblPercent = new Label();
            pbOperation = new ProgressBar();
            lblCurrentTask = new Label();
            lblCurrentOpTitle = new Label();
            pnlFileDetails = new Panel();
            lblDetailMod = new Label();
            label2 = new Label();
            lblDetailCreated = new Label();
            label7 = new Label();
            lblDetailAttr = new Label();
            label6 = new Label();
            lblDetailSize = new Label();
            Label4 = new Label();
            lblDetailExt = new Label();
            label5 = new Label();
            lblDetailPath = new Label();
            label3 = new Label();
            lblDetailName = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            lblFileDetailsHeader = new Label();
            pnlOperationsLog = new Panel();
            rtbLog = new RichTextBox();
            label8 = new Label();
            lblBadge = new Label();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            pnlQuickAccess.SuspendLayout();
            pnlCenter.SuspendLayout();
            pnlOperations.SuspendLayout();
            pnlCurrentOp.SuspendLayout();
            pnlFileDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlOperationsLog.SuspendLayout();
            SuspendLayout();
            // 
            // lblBadge
            // 
            lblBadge.BackColor = Color.White;
            lblBadge.Font = new Font("Calibri", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBadge.ForeColor = Color.FromArgb(30, 90, 180);
            lblBadge.Location = new Point(797, 12);
            lblBadge.Name = "lblBadge";
            lblBadge.Padding = new Padding(8, 4, 8, 4);
            lblBadge.Size = new Size(248, 37);
            lblBadge.TabIndex = 8;
            lblBadge.Text = "Fast • Responsive • Reliable";
            lblBadge.TextAlign = ContentAlignment.MiddleCenter;
            lblBadge.Click += lblBadge_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 90, 180);
            pnlHeader.Controls.Add(lblBadge);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(picLogo);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1082, 65);
            pnlHeader.TabIndex = 4;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.Transparent;
            lblSubtitle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblSubtitle.ForeColor = Color.LightCyan;
            lblSubtitle.Location = new Point(186, 41);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(196, 20);
            lblSubtitle.TabIndex = 7;
            lblSubtitle.Text = "Powered by Multithreading";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(72, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(312, 38);
            lblTitle.TabIndex = 8;
            lblTitle.Text = "File && Folder Manager";
            lblTitle.Click += label1_Click;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = Properties.Resources.R;
            picLogo.Location = new Point(12, 12);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(45, 45);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 5;
            picLogo.TabStop = false;
            picLogo.Click += picLogo_Click;
            // 
            // pnlQuickAccess
            // 
            pnlQuickAccess.BackColor = Color.White;
            pnlQuickAccess.BorderStyle = BorderStyle.FixedSingle;
            pnlQuickAccess.Controls.Add(lvQuickAccess);
            pnlQuickAccess.Controls.Add(lblQuickAccessTitle);
            pnlQuickAccess.Location = new Point(12, 78);
            pnlQuickAccess.Name = "pnlQuickAccess";
            pnlQuickAccess.Size = new Size(190, 240);
            pnlQuickAccess.TabIndex = 5;
            pnlQuickAccess.Paint += pnlQuickAccess_Paint;
            // 
            // lvQuickAccess
            // 
            lvQuickAccess.Alignment = ListViewAlignment.Left;
            lvQuickAccess.BackColor = Color.White;
            lvQuickAccess.BorderStyle = BorderStyle.None;
            lvQuickAccess.Dock = DockStyle.Fill;
            lvQuickAccess.FullRowSelect = true;
            lvQuickAccess.HeaderStyle = ColumnHeaderStyle.None;
            lvQuickAccess.Items.AddRange(new ListViewItem[] { listViewItem1, listViewItem2, listViewItem3, listViewItem4, listViewItem5, listViewItem6, listViewItem7 });
            lvQuickAccess.Location = new Point(0, 28);
            lvQuickAccess.Name = "lvQuickAccess";
            lvQuickAccess.Size = new Size(188, 210);
            lvQuickAccess.SmallImageList = imgListQuick;
            lvQuickAccess.TabIndex = 1;
            lvQuickAccess.UseCompatibleStateImageBehavior = false;
            lvQuickAccess.View = View.SmallIcon;
            lvQuickAccess.SelectedIndexChanged += lvQuickAccess_SelectedIndexChanged;
            // 
            // imgListQuick
            // 
            imgListQuick.ColorDepth = ColorDepth.Depth32Bit;
            imgListQuick.ImageStream = (ImageListStreamer)resources.GetObject("imgListQuick.ImageStream");
            imgListQuick.TransparentColor = Color.Transparent;
            imgListQuick.Images.SetKeyName(0, "This PC.png");
            imgListQuick.Images.SetKeyName(1, "Desktop.png");
            imgListQuick.Images.SetKeyName(2, "Documents.png");
            imgListQuick.Images.SetKeyName(3, "Pictures.png");
            imgListQuick.Images.SetKeyName(4, "Music.png");
            imgListQuick.Images.SetKeyName(5, "Videos.png");
            imgListQuick.Images.SetKeyName(6, "Local Disk (C).png");
            // 
            // lblQuickAccessTitle
            // 
            lblQuickAccessTitle.BackColor = Color.FromArgb(30, 90, 180);
            lblQuickAccessTitle.Dock = DockStyle.Top;
            lblQuickAccessTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblQuickAccessTitle.ForeColor = Color.White;
            lblQuickAccessTitle.Location = new Point(0, 0);
            lblQuickAccessTitle.Name = "lblQuickAccessTitle";
            lblQuickAccessTitle.Size = new Size(188, 28);
            lblQuickAccessTitle.TabIndex = 0;
            lblQuickAccessTitle.Text = "Quick Access";
            lblQuickAccessTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCenter
            // 
            pnlCenter.BackColor = Color.White;
            pnlCenter.BorderStyle = BorderStyle.FixedSingle;
            pnlCenter.Controls.Add(lvFiles);
            pnlCenter.Location = new Point(210, 122);
            pnlCenter.Name = "pnlCenter";
            pnlCenter.Size = new Size(559, 196);
            pnlCenter.TabIndex = 6;
            // 
            // lvFiles
            // 
            lvFiles.BorderStyle = BorderStyle.None;
            lvFiles.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4 });
            lvFiles.FullRowSelect = true;
            lvFiles.GridLines = true;
            lvFiles.Location = new Point(-1, 3);
            lvFiles.Name = "lvFiles";
            lvFiles.Size = new Size(570, 246);
            lvFiles.SmallImageList = imgListQuick;
            lvFiles.TabIndex = 0;
            lvFiles.UseCompatibleStateImageBehavior = false;
            lvFiles.View = View.Details;
            lvFiles.SelectedIndexChanged += lvFiles_SelectedIndexChanged;
            lvFiles.DoubleClick += lvFiles_DoubleClick_1;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Name";
            columnHeader1.Width = 230;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Type";
            columnHeader2.Width = 115;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Size";
            columnHeader3.Width = 95;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Data Modified";
            columnHeader4.Width = 120;
            // 
            // lblPath
            // 
            lblPath.AutoSize = true;
            lblPath.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPath.Location = new Point(210, 85);
            lblPath.Name = "lblPath";
            lblPath.Size = new Size(51, 23);
            lblPath.TabIndex = 7;
            lblPath.Text = "Path:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(255, 85);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(238, 27);
            textBox1.TabIndex = 8;
            textBox1.KeyDown += textBox1_KeyDown;
            // 
            // btnBrowse
            // 
            btnBrowse.BackColor = Color.WhiteSmoke;
            btnBrowse.FlatStyle = FlatStyle.Flat;
            btnBrowse.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBrowse.ForeColor = Color.Black;
            btnBrowse.Location = new Point(498, 85);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(85, 26);
            btnBrowse.TabIndex = 9;
            btnBrowse.Text = "Browse";
            btnBrowse.UseVisualStyleBackColor = false;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(591, 85);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search files...";
            txtSearch.Size = new Size(125, 27);
            txtSearch.TabIndex = 10;
            txtSearch.KeyDown += txtSearch_KeyDown;
            // 
            // btnSearch
            // 
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Location = new Point(722, 85);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(47, 29);
            btnSearch.TabIndex = 11;
            btnSearch.Text = "🔍";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // pnlOperations
            // 
            pnlOperations.BackColor = Color.FromArgb(235, 244, 255);
            pnlOperations.BorderStyle = BorderStyle.FixedSingle;
            pnlOperations.Controls.Add(btnDriveInfo);
            pnlOperations.Controls.Add(btnSearchOp);
            pnlOperations.Controls.Add(btnOpen);
            pnlOperations.Controls.Add(btnCopyMove);
            pnlOperations.Controls.Add(btnWriteFile);
            pnlOperations.Controls.Add(btnReadFile);
            pnlOperations.Controls.Add(btnDelete);
            pnlOperations.Controls.Add(btnCreateFolder);
            pnlOperations.Controls.Add(btnCreateFile);
            pnlOperations.Controls.Add(lblOperations);
            pnlOperations.Location = new Point(780, 85);
            pnlOperations.Name = "pnlOperations";
            pnlOperations.Size = new Size(298, 415);
            pnlOperations.TabIndex = 12;
            // 
            // btnDriveInfo
            // 
            btnDriveInfo.BackColor = Color.WhiteSmoke;
            btnDriveInfo.Cursor = Cursors.Hand;
            btnDriveInfo.FlatStyle = FlatStyle.Flat;
            btnDriveInfo.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDriveInfo.ForeColor = Color.Black;
            btnDriveInfo.ImageAlign = ContentAlignment.MiddleLeft;
            btnDriveInfo.ImageIndex = 2;
            btnDriveInfo.ImageList = imgListButtons;
            btnDriveInfo.Location = new Point(65, 369);
            btnDriveInfo.Name = "btnDriveInfo";
            btnDriveInfo.Size = new Size(170, 40);
            btnDriveInfo.TabIndex = 9;
            btnDriveInfo.Text = "Get Drive Info";
            btnDriveInfo.TextAlign = ContentAlignment.MiddleRight;
            btnDriveInfo.UseVisualStyleBackColor = false;
            btnDriveInfo.Click += btnDriveInfo_Click;
            // 
            // imgListButtons
            // 
            imgListButtons.ColorDepth = ColorDepth.Depth32Bit;
            imgListButtons.ImageStream = (ImageListStreamer)resources.GetObject("imgListButtons.ImageStream");
            imgListButtons.TransparentColor = Color.Transparent;
            imgListButtons.Images.SetKeyName(0, "Create File.png");
            imgListButtons.Images.SetKeyName(1, "Create Folder.png");
            imgListButtons.Images.SetKeyName(2, "Get Drive Info.png");
            imgListButtons.Images.SetKeyName(3, "Search Files.png");
            imgListButtons.Images.SetKeyName(4, "Open.png");
            imgListButtons.Images.SetKeyName(5, "Copy Move.png");
            imgListButtons.Images.SetKeyName(6, "Write File.png");
            imgListButtons.Images.SetKeyName(7, "Read File.png");
            imgListButtons.Images.SetKeyName(8, "Delete.png");
            // 
            // btnSearchOp
            // 
            btnSearchOp.BackColor = Color.FromArgb(108, 92, 231);
            btnSearchOp.Cursor = Cursors.Hand;
            btnSearchOp.FlatStyle = FlatStyle.Flat;
            btnSearchOp.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSearchOp.ForeColor = Color.White;
            btnSearchOp.ImageAlign = ContentAlignment.TopCenter;
            btnSearchOp.ImageIndex = 3;
            btnSearchOp.ImageList = imgListButtons;
            btnSearchOp.Location = new Point(153, 292);
            btnSearchOp.Name = "btnSearchOp";
            btnSearchOp.Size = new Size(133, 72);
            btnSearchOp.TabIndex = 8;
            btnSearchOp.Text = "Search Files";
            btnSearchOp.TextAlign = ContentAlignment.BottomCenter;
            btnSearchOp.UseVisualStyleBackColor = false;
            btnSearchOp.Click += btnSearchOp_Click;
            // 
            // btnOpen
            // 
            btnOpen.BackColor = Color.FromArgb(41, 128, 185);
            btnOpen.Cursor = Cursors.Hand;
            btnOpen.FlatStyle = FlatStyle.Flat;
            btnOpen.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOpen.ForeColor = Color.White;
            btnOpen.ImageAlign = ContentAlignment.TopCenter;
            btnOpen.ImageIndex = 4;
            btnOpen.ImageList = imgListButtons;
            btnOpen.Location = new Point(153, 117);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(133, 91);
            btnOpen.TabIndex = 7;
            btnOpen.Text = "Open (File/Folder)";
            btnOpen.TextAlign = ContentAlignment.BottomCenter;
            btnOpen.UseVisualStyleBackColor = false;
            btnOpen.Click += btnOpen_Click;
            // 
            // btnCopyMove
            // 
            btnCopyMove.BackColor = Color.FromArgb(22, 160, 133);
            btnCopyMove.Cursor = Cursors.Hand;
            btnCopyMove.FlatStyle = FlatStyle.Flat;
            btnCopyMove.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCopyMove.ForeColor = Color.White;
            btnCopyMove.ImageAlign = ContentAlignment.TopCenter;
            btnCopyMove.ImageIndex = 5;
            btnCopyMove.ImageList = imgListButtons;
            btnCopyMove.Location = new Point(153, 214);
            btnCopyMove.Name = "btnCopyMove";
            btnCopyMove.Size = new Size(133, 72);
            btnCopyMove.TabIndex = 6;
            btnCopyMove.Text = "Copy / Move";
            btnCopyMove.TextAlign = ContentAlignment.BottomCenter;
            btnCopyMove.UseVisualStyleBackColor = false;
            btnCopyMove.Click += btnCopyMove_Click;
            // 
            // btnWriteFile
            // 
            btnWriteFile.BackColor = Color.FromArgb(243, 156, 18);
            btnWriteFile.Cursor = Cursors.Hand;
            btnWriteFile.FlatStyle = FlatStyle.Flat;
            btnWriteFile.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnWriteFile.ForeColor = Color.White;
            btnWriteFile.ImageAlign = ContentAlignment.TopCenter;
            btnWriteFile.ImageIndex = 6;
            btnWriteFile.ImageList = imgListButtons;
            btnWriteFile.Location = new Point(10, 214);
            btnWriteFile.Name = "btnWriteFile";
            btnWriteFile.Size = new Size(133, 72);
            btnWriteFile.TabIndex = 5;
            btnWriteFile.Text = "Write File";
            btnWriteFile.TextAlign = ContentAlignment.BottomCenter;
            btnWriteFile.UseVisualStyleBackColor = false;
            btnWriteFile.Click += btnWriteFile_Click;
            // 
            // btnReadFile
            // 
            btnReadFile.BackColor = Color.FromArgb(142, 68, 173);
            btnReadFile.Cursor = Cursors.Hand;
            btnReadFile.FlatStyle = FlatStyle.Flat;
            btnReadFile.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReadFile.ForeColor = Color.White;
            btnReadFile.ImageAlign = ContentAlignment.TopCenter;
            btnReadFile.ImageIndex = 7;
            btnReadFile.ImageList = imgListButtons;
            btnReadFile.Location = new Point(12, 292);
            btnReadFile.Name = "btnReadFile";
            btnReadFile.Size = new Size(133, 72);
            btnReadFile.TabIndex = 4;
            btnReadFile.Text = "Read File";
            btnReadFile.TextAlign = ContentAlignment.BottomCenter;
            btnReadFile.UseVisualStyleBackColor = false;
            btnReadFile.Click += btnReadFile_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.White;
            btnDelete.ImageAlign = ContentAlignment.TopCenter;
            btnDelete.ImageIndex = 8;
            btnDelete.ImageList = imgListButtons;
            btnDelete.Location = new Point(10, 117);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(133, 89);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete (File/Folder)";
            btnDelete.TextAlign = ContentAlignment.BottomCenter;
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnCreateFolder
            // 
            btnCreateFolder.BackColor = Color.FromArgb(75, 181, 67);
            btnCreateFolder.Cursor = Cursors.Hand;
            btnCreateFolder.FlatStyle = FlatStyle.Flat;
            btnCreateFolder.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCreateFolder.ForeColor = Color.White;
            btnCreateFolder.ImageAlign = ContentAlignment.TopCenter;
            btnCreateFolder.ImageIndex = 1;
            btnCreateFolder.ImageList = imgListButtons;
            btnCreateFolder.Location = new Point(153, 37);
            btnCreateFolder.Name = "btnCreateFolder";
            btnCreateFolder.Size = new Size(133, 72);
            btnCreateFolder.TabIndex = 2;
            btnCreateFolder.Text = "Create Folder";
            btnCreateFolder.TextAlign = ContentAlignment.BottomCenter;
            btnCreateFolder.UseVisualStyleBackColor = false;
            btnCreateFolder.Click += btnCreateFolder_Click;
            // 
            // btnCreateFile
            // 
            btnCreateFile.BackColor = Color.FromArgb(29, 143, 225);
            btnCreateFile.Cursor = Cursors.Hand;
            btnCreateFile.FlatStyle = FlatStyle.Flat;
            btnCreateFile.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCreateFile.ForeColor = Color.White;
            btnCreateFile.ImageAlign = ContentAlignment.TopCenter;
            btnCreateFile.ImageIndex = 0;
            btnCreateFile.ImageList = imgListButtons;
            btnCreateFile.Location = new Point(10, 37);
            btnCreateFile.Name = "btnCreateFile";
            btnCreateFile.Size = new Size(133, 72);
            btnCreateFile.TabIndex = 1;
            btnCreateFile.Text = "Create File";
            btnCreateFile.TextAlign = ContentAlignment.BottomCenter;
            btnCreateFile.UseVisualStyleBackColor = false;
            btnCreateFile.Click += btnCreateFile_Click;
            // 
            // lblOperations
            // 
            lblOperations.BackColor = Color.FromArgb(30, 90, 180);
            lblOperations.Dock = DockStyle.Top;
            lblOperations.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOperations.ForeColor = Color.White;
            lblOperations.Location = new Point(0, 0);
            lblOperations.Name = "lblOperations";
            lblOperations.Size = new Size(296, 30);
            lblOperations.TabIndex = 0;
            lblOperations.Text = "⚙️ Operations";
            lblOperations.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlCurrentOp
            // 
            pnlCurrentOp.BackColor = Color.White;
            pnlCurrentOp.BorderStyle = BorderStyle.FixedSingle;
            pnlCurrentOp.Controls.Add(lblThreadInfo);
            pnlCurrentOp.Controls.Add(lblPercent);
            pnlCurrentOp.Controls.Add(pbOperation);
            pnlCurrentOp.Controls.Add(lblCurrentTask);
            pnlCurrentOp.Controls.Add(lblCurrentOpTitle);
            pnlCurrentOp.Location = new Point(780, 506);
            pnlCurrentOp.Name = "pnlCurrentOp";
            pnlCurrentOp.Size = new Size(296, 135);
            pnlCurrentOp.TabIndex = 13;
            // 
            // lblThreadInfo
            // 
            lblThreadInfo.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThreadInfo.ForeColor = Color.DimGray;
            lblThreadInfo.Location = new Point(6, 98);
            lblThreadInfo.Name = "lblThreadInfo";
            lblThreadInfo.Size = new Size(270, 20);
            lblThreadInfo.TabIndex = 4;
            lblThreadInfo.Text = "Running in: Idle";
            // 
            // lblPercent
            // 
            lblPercent.AutoSize = true;
            lblPercent.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPercent.ForeColor = Color.Black;
            lblPercent.Location = new Point(256, 64);
            lblPercent.Name = "lblPercent";
            lblPercent.Size = new Size(35, 23);
            lblPercent.TabIndex = 3;
            lblPercent.Text = "0%";
            // 
            // pbOperation
            // 
            pbOperation.Location = new Point(6, 65);
            pbOperation.Name = "pbOperation";
            pbOperation.Size = new Size(245, 22);
            pbOperation.TabIndex = 2;
            // 
            // lblCurrentTask
            // 
            lblCurrentTask.AutoSize = true;
            lblCurrentTask.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrentTask.ForeColor = Color.Black;
            lblCurrentTask.Location = new Point(6, 31);
            lblCurrentTask.Name = "lblCurrentTask";
            lblCurrentTask.Size = new Size(73, 23);
            lblCurrentTask.TabIndex = 1;
            lblCurrentTask.Text = "Ready...";
            // 
            // lblCurrentOpTitle
            // 
            lblCurrentOpTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrentOpTitle.ForeColor = Color.FromArgb(30, 90, 180);
            lblCurrentOpTitle.Location = new Point(6, 3);
            lblCurrentOpTitle.Name = "lblCurrentOpTitle";
            lblCurrentOpTitle.Size = new Size(270, 22);
            lblCurrentOpTitle.TabIndex = 0;
            lblCurrentOpTitle.Text = "📶Current Operation";
            // 
            // pnlFileDetails
            // 
            pnlFileDetails.BackColor = Color.White;
            pnlFileDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlFileDetails.Controls.Add(lblDetailMod);
            pnlFileDetails.Controls.Add(label2);
            pnlFileDetails.Controls.Add(lblDetailCreated);
            pnlFileDetails.Controls.Add(label7);
            pnlFileDetails.Controls.Add(lblDetailAttr);
            pnlFileDetails.Controls.Add(label6);
            pnlFileDetails.Controls.Add(lblDetailSize);
            pnlFileDetails.Controls.Add(Label4);
            pnlFileDetails.Controls.Add(lblDetailExt);
            pnlFileDetails.Controls.Add(label5);
            pnlFileDetails.Controls.Add(lblDetailPath);
            pnlFileDetails.Controls.Add(label3);
            pnlFileDetails.Controls.Add(lblDetailName);
            pnlFileDetails.Controls.Add(label1);
            pnlFileDetails.Controls.Add(pictureBox1);
            pnlFileDetails.Controls.Add(lblFileDetailsHeader);
            pnlFileDetails.Location = new Point(12, 395);
            pnlFileDetails.Name = "pnlFileDetails";
            pnlFileDetails.Size = new Size(388, 246);
            pnlFileDetails.TabIndex = 14;
            // 
            // lblDetailMod
            // 
            lblDetailMod.AutoSize = true;
            lblDetailMod.Font = new Font("Segoe UI", 8F);
            lblDetailMod.Location = new Point(150, 192);
            lblDetailMod.Name = "lblDetailMod";
            lblDetailMod.Size = new Size(15, 19);
            lblDetailMod.TabIndex = 15;
            lblDetailMod.Text = "-";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 8F);
            label2.Location = new Point(88, 192);
            label2.Name = "label2";
            label2.Size = new Size(66, 19);
            label2.TabIndex = 14;
            label2.Text = "Modified:";
            // 
            // lblDetailCreated
            // 
            lblDetailCreated.AutoSize = true;
            lblDetailCreated.Font = new Font("Segoe UI", 8F);
            lblDetailCreated.Location = new Point(143, 167);
            lblDetailCreated.Name = "lblDetailCreated";
            lblDetailCreated.Size = new Size(15, 19);
            lblDetailCreated.TabIndex = 13;
            lblDetailCreated.Text = "-";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 8F);
            label7.Location = new Point(88, 167);
            label7.Name = "label7";
            label7.Size = new Size(60, 19);
            label7.TabIndex = 12;
            label7.Text = "Created:";
            // 
            // lblDetailAttr
            // 
            lblDetailAttr.AutoSize = true;
            lblDetailAttr.Font = new Font("Segoe UI", 8F);
            lblDetailAttr.Location = new Point(158, 143);
            lblDetailAttr.Name = "lblDetailAttr";
            lblDetailAttr.Size = new Size(15, 19);
            lblDetailAttr.TabIndex = 11;
            lblDetailAttr.Text = "-";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 8F);
            label6.Location = new Point(88, 142);
            label6.Name = "label6";
            label6.Size = new Size(73, 19);
            label6.TabIndex = 10;
            label6.Text = "Attributes:";
            // 
            // lblDetailSize
            // 
            lblDetailSize.AutoSize = true;
            lblDetailSize.Font = new Font("Segoe UI", 8F);
            lblDetailSize.Location = new Point(120, 118);
            lblDetailSize.Name = "lblDetailSize";
            lblDetailSize.Size = new Size(15, 19);
            lblDetailSize.TabIndex = 9;
            lblDetailSize.Text = "-";
            // 
            // Label4
            // 
            Label4.AutoSize = true;
            Label4.Font = new Font("Segoe UI", 8F);
            Label4.Location = new Point(88, 117);
            Label4.Name = "Label4";
            Label4.Size = new Size(35, 19);
            Label4.TabIndex = 8;
            Label4.Text = "Size:";
            // 
            // lblDetailExt
            // 
            lblDetailExt.AutoSize = true;
            lblDetailExt.Font = new Font("Segoe UI", 8F);
            lblDetailExt.Location = new Point(153, 86);
            lblDetailExt.Name = "lblDetailExt";
            lblDetailExt.Size = new Size(15, 19);
            lblDetailExt.TabIndex = 7;
            lblDetailExt.Text = "-";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 8F);
            label5.Location = new Point(88, 92);
            label5.Name = "label5";
            label5.Size = new Size(70, 19);
            label5.TabIndex = 6;
            label5.Text = "Extension:";
            // 
            // lblDetailPath
            // 
            lblDetailPath.AutoEllipsis = true;
            lblDetailPath.Font = new Font("Segoe UI", 8F);
            lblDetailPath.Location = new Point(153, 62);
            lblDetailPath.Name = "lblDetailPath";
            lblDetailPath.Size = new Size(170, 16);
            lblDetailPath.TabIndex = 5;
            lblDetailPath.Text = "-";
            lblDetailPath.Click += label2_Click;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 8F);
            label3.Location = new Point(88, 67);
            label3.Name = "label3";
            label3.Size = new Size(74, 19);
            label3.TabIndex = 4;
            label3.Text = "Full Path:";
            // 
            // lblDetailName
            // 
            lblDetailName.AutoSize = true;
            lblDetailName.Font = new Font("Segoe UI", 8F);
            lblDetailName.Location = new Point(136, 41);
            lblDetailName.Name = "lblDetailName";
            lblDetailName.Size = new Size(15, 19);
            lblDetailName.TabIndex = 3;
            lblDetailName.Text = "-";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 8F);
            label1.Location = new Point(88, 42);
            label1.Name = "label1";
            label1.Size = new Size(48, 19);
            label1.TabIndex = 2;
            label1.Text = "Name:";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(12, 65);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(59, 71);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // lblFileDetailsHeader
            // 
            lblFileDetailsHeader.BackColor = Color.FromArgb(30, 90, 180);
            lblFileDetailsHeader.Dock = DockStyle.Top;
            lblFileDetailsHeader.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFileDetailsHeader.ForeColor = Color.White;
            lblFileDetailsHeader.Location = new Point(0, 0);
            lblFileDetailsHeader.Name = "lblFileDetailsHeader";
            lblFileDetailsHeader.Size = new Size(386, 32);
            lblFileDetailsHeader.TabIndex = 0;
            lblFileDetailsHeader.Text = "ℹ️ File Details";
            lblFileDetailsHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlOperationsLog
            // 
            pnlOperationsLog.BackColor = Color.White;
            pnlOperationsLog.BorderStyle = BorderStyle.FixedSingle;
            pnlOperationsLog.Controls.Add(rtbLog);
            pnlOperationsLog.Controls.Add(label8);
            pnlOperationsLog.Location = new Point(411, 395);
            pnlOperationsLog.Name = "pnlOperationsLog";
            pnlOperationsLog.Size = new Size(358, 246);
            pnlOperationsLog.TabIndex = 15;
            // 
            // rtbLog
            // 
            rtbLog.BackColor = Color.White;
            rtbLog.BorderStyle = BorderStyle.None;
            rtbLog.Dock = DockStyle.Fill;
            rtbLog.ForeColor = Color.FromArgb(45, 45, 48);
            rtbLog.Location = new Point(0, 32);
            rtbLog.Name = "rtbLog";
            rtbLog.ReadOnly = true;
            rtbLog.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtbLog.Size = new Size(356, 212);
            rtbLog.TabIndex = 1;
            rtbLog.Text = "";
            // 
            // label8
            // 
            label8.BackColor = Color.FromArgb(30, 90, 180);
            label8.Dock = DockStyle.Top;
            label8.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.White;
            label8.Location = new Point(0, 0);
            label8.Name = "label8";
            label8.Size = new Size(356, 32);
            label8.TabIndex = 0;
            label8.Text = "📑Operations Log";
            // 
            // lblQuickTitle
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(232, 240, 250);
            ClientSize = new Size(1082, 704);
            Controls.Add(pnlOperationsLog);
            Controls.Add(pnlFileDetails);
            Controls.Add(pnlCurrentOp);
            Controls.Add(pnlOperations);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(btnBrowse);
            Controls.Add(textBox1);
            Controls.Add(lblPath);
            Controls.Add(pnlCenter);
            Controls.Add(pnlQuickAccess);
            Controls.Add(pnlHeader);
            Name = "lblQuickTitle";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "File&FolderManger";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            pnlQuickAccess.ResumeLayout(false);
            pnlCenter.ResumeLayout(false);
            pnlOperations.ResumeLayout(false);
            pnlCurrentOp.ResumeLayout(false);
            pnlCurrentOp.PerformLayout();
            pnlFileDetails.ResumeLayout(false);
            pnlFileDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlOperationsLog.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPath;
        private TextBox txtPath;
        private Button btnBrowse;
        private TextBox txtSearch;
        private Panel pnlHeader;
        private PictureBox picLogo;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblBadge;
        private Panel pnlQuickAccess;
        private Label lblQuickAccessTitle;
        private ListView lvQuickAccess;
        private ImageList imgListQuick;
        private Panel pnlCenter;
        private ListView lvFiles;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private TextBox textBox1;
        private Button btnSearch;
        private Panel pnlOperations;
        private Label lblOperations;
        private Button btnCreateFile;
        private ImageList imgListButtons;
        private Button btnCreateFolder;
        private Button btnCopyMove;
        private Button btnWriteFile;
        private Button btnReadFile;
        private Button btnDelete;
        private Button btnOpen;
        private Button btnDriveInfo;
        private Button btnSearchOp;
        private Panel pnlCurrentOp;
        private Label lblCurrentTask;
        private Label lblCurrentOpTitle;
        private Label lblThreadInfo;
        private Label lblPercent;
        private ProgressBar pbOperation;
        private Panel pnlFileDetails;
        private Label lblFileDetailsHeader;
        private PictureBox pictureBox1;
        private Label lblDetailPath;
        private Label label3;
        private Label lblDetailName;
        private Label label1;
        private Label lblDetailExt;
        private Label label5;
        private Label lblDetailAttr;
        private Label label6;
        private Label lblDetailSize;
        private Label Label4;
        private Label lblDetailCreated;
        private Label label7;
        private Label lblDetailMod;
        private Label label2;
        private Panel pnlOperationsLog;
        private Label label8;
        private RichTextBox rtbLog;
    }
}

