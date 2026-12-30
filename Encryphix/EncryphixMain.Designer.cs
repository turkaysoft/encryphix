using System.ComponentModel;
using System.Windows.Forms;
using System.Drawing;
using System;
using Encryphix.Properties;
namespace Encryphix
{
    partial class EncryphixMain
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            this.PanelBack = new Panel();
            this.Progress_BG = new TSCustomPanel();
            this.Progress_FE = new TSCustomPanel();
            this.PanelControl = new TSCustomPanel();
            this.BtnRndPssGen = new TSCustomButton();
            this.BtnCopyPassword = new TSCustomButton();
            this.Label_SaveFolder = new Label();
            this.Label_Compress = new Label();
            this.Combo_Compress = new TSCustomComboBox();
            this.CheckOrjFileDelete = new TSCustomCheckBox();
            this.PanelBtns = new Panel();
            this.BtnSelect = new TSCustomButton();
            this.BtnBurner = new TSCustomButton();
            this.BtnSavePath = new TSCustomButton();
            this.BtnShowPassword = new TSCustomButton();
            this.TextBox_SaveFolder = new TextBox();
            this.TextBox_Password = new TextBox();
            this.Label_Password = new Label();
            this.FAF_DGV = new DataGridView();
            this.HeaderMenu = new MenuStrip();
            this.settingsToolStripMenuItem = new ToolStripMenuItem();
            this.themeToolStripMenuItem = new ToolStripMenuItem();
            this.lightThemeToolStripMenuItem = new ToolStripMenuItem();
            this.darkThemeToolStripMenuItem = new ToolStripMenuItem();
            this.systemThemeToolStripMenuItem = new ToolStripMenuItem();
            this.languageToolStripMenuItem = new ToolStripMenuItem();
            this.arabicToolStripMenuItem = new ToolStripMenuItem();
            this.chineseToolStripMenuItem = new ToolStripMenuItem();
            this.englishToolStripMenuItem = new ToolStripMenuItem();
            this.dutchToolStripMenuItem = new ToolStripMenuItem();
            this.frenchToolStripMenuItem = new ToolStripMenuItem();
            this.germanToolStripMenuItem = new ToolStripMenuItem();
            this.hindiToolStripMenuItem = new ToolStripMenuItem();
            this.italianToolStripMenuItem = new ToolStripMenuItem();
            this.japaneseToolStripMenuItem = new ToolStripMenuItem();
            this.koreanToolStripMenuItem = new ToolStripMenuItem();
            this.polishToolStripMenuItem = new ToolStripMenuItem();
            this.portugueseToolStripMenuItem = new ToolStripMenuItem();
            this.russianToolStripMenuItem = new ToolStripMenuItem();
            this.spanishToolStripMenuItem = new ToolStripMenuItem();
            this.turkishToolStripMenuItem = new ToolStripMenuItem();
            this.startupToolStripMenuItem = new ToolStripMenuItem();
            this.windowedToolStripMenuItem = new ToolStripMenuItem();
            this.fullScreenToolStripMenuItem = new ToolStripMenuItem();
            this.safetyWarningsToolStripMenuItem = new ToolStripMenuItem();
            this.safetyWarningsOnToolStripMenuItem = new ToolStripMenuItem();
            this.safetyWarningsOffToolStripMenuItem = new ToolStripMenuItem();
            this.checkForUpdatesToolStripMenuItem = new ToolStripMenuItem();
            this.passwordGeneratorToolStripMenuItem = new ToolStripMenuItem();
            this.donateToolStripMenuItem = new ToolStripMenuItem();
            this.aboutToolStripMenuItem = new ToolStripMenuItem();
            this.MainToolTip = new ToolTip(this.components);
            this.PanelBack.SuspendLayout();
            this.Progress_BG.SuspendLayout();
            this.PanelControl.SuspendLayout();
            this.PanelBtns.SuspendLayout();
            ((ISupportInitialize)(this.FAF_DGV)).BeginInit();
            this.HeaderMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // PanelBack
            // 
            this.PanelBack.Controls.Add(this.Progress_BG);
            this.PanelBack.Controls.Add(this.PanelControl);
            this.PanelBack.Controls.Add(this.FAF_DGV);
            this.PanelBack.Dock = DockStyle.Fill;
            this.PanelBack.Location = new Point(0, 24);
            this.PanelBack.Name = "PanelBack";
            this.PanelBack.Padding = new Padding(15);
            this.PanelBack.Size = new Size(1008, 577);
            this.PanelBack.TabIndex = 1;
            // 
            // Progress_BG
            // 
            this.Progress_BG.Anchor = ((AnchorStyles)(((AnchorStyles.Bottom | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.Progress_BG.BackColor = Color.White;
            this.Progress_BG.BorderColor = Color.DodgerBlue;
            this.Progress_BG.BorderRadius = 3;
            this.Progress_BG.BorderSize = 0;
            this.Progress_BG.Controls.Add(this.Progress_FE);
            this.Progress_BG.Location = new Point(15, 399);
            this.Progress_BG.Name = "Progress_BG";
            this.Progress_BG.Size = new Size(978, 6);
            this.Progress_BG.TabIndex = 1;
            this.Progress_BG.Visible = false;
            // 
            // Progress_FE
            // 
            this.Progress_FE.BackColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            this.Progress_FE.BorderColor = Color.DodgerBlue;
            this.Progress_FE.BorderRadius = 3;
            this.Progress_FE.BorderSize = 0;
            this.Progress_FE.Dock = DockStyle.Left;
            this.Progress_FE.Location = new Point(0, 0);
            this.Progress_FE.Name = "Progress_FE";
            this.Progress_FE.Size = new Size(99, 6);
            this.Progress_FE.TabIndex = 0;
            // 
            // PanelControl
            // 
            this.PanelControl.BackColor = Color.White;
            this.PanelControl.BorderColor = Color.DodgerBlue;
            this.PanelControl.BorderRadius = 5;
            this.PanelControl.BorderSize = 0;
            this.PanelControl.Controls.Add(this.BtnRndPssGen);
            this.PanelControl.Controls.Add(this.BtnCopyPassword);
            this.PanelControl.Controls.Add(this.Label_SaveFolder);
            this.PanelControl.Controls.Add(this.Label_Compress);
            this.PanelControl.Controls.Add(this.Combo_Compress);
            this.PanelControl.Controls.Add(this.CheckOrjFileDelete);
            this.PanelControl.Controls.Add(this.PanelBtns);
            this.PanelControl.Controls.Add(this.BtnSavePath);
            this.PanelControl.Controls.Add(this.BtnShowPassword);
            this.PanelControl.Controls.Add(this.TextBox_SaveFolder);
            this.PanelControl.Controls.Add(this.TextBox_Password);
            this.PanelControl.Controls.Add(this.Label_Password);
            this.PanelControl.Dock = DockStyle.Bottom;
            this.PanelControl.Location = new Point(15, 418);
            this.PanelControl.Margin = new Padding(3, 10, 3, 3);
            this.PanelControl.Name = "PanelControl";
            this.PanelControl.Padding = new Padding(10);
            this.PanelControl.Size = new Size(978, 144);
            this.PanelControl.TabIndex = 2;
            // 
            // BtnRndPssGen
            // 
            this.BtnRndPssGen.BackColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            this.BtnRndPssGen.BackgroundColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            this.BtnRndPssGen.BorderColor = Color.DodgerBlue;
            this.BtnRndPssGen.BorderRadius = 5;
            this.BtnRndPssGen.BorderSize = 0;
            this.BtnRndPssGen.Cursor = Cursors.Hand;
            this.BtnRndPssGen.FlatAppearance.BorderSize = 0;
            this.BtnRndPssGen.FlatStyle = FlatStyle.Flat;
            this.BtnRndPssGen.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnRndPssGen.ForeColor = Color.White;
            this.BtnRndPssGen.Location = new Point(352, 37);
            this.BtnRndPssGen.Name = "BtnRndPssGen";
            this.BtnRndPssGen.Size = new Size(27, 27);
            this.BtnRndPssGen.TabIndex = 3;
            this.BtnRndPssGen.TextColor = Color.White;
            this.BtnRndPssGen.UseVisualStyleBackColor = false;
            this.BtnRndPssGen.Click += new EventHandler(this.BtnRndPssGen_Click);
            // 
            // BtnCopyPassword
            // 
            this.BtnCopyPassword.BackColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            this.BtnCopyPassword.BackgroundColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            this.BtnCopyPassword.BorderColor = Color.DodgerBlue;
            this.BtnCopyPassword.BorderRadius = 5;
            this.BtnCopyPassword.BorderSize = 0;
            this.BtnCopyPassword.Cursor = Cursors.Hand;
            this.BtnCopyPassword.FlatAppearance.BorderSize = 0;
            this.BtnCopyPassword.FlatStyle = FlatStyle.Flat;
            this.BtnCopyPassword.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnCopyPassword.ForeColor = Color.White;
            this.BtnCopyPassword.Location = new Point(385, 37);
            this.BtnCopyPassword.Margin = new Padding(3, 3, 12, 3);
            this.BtnCopyPassword.Name = "BtnCopyPassword";
            this.BtnCopyPassword.Size = new Size(27, 27);
            this.BtnCopyPassword.TabIndex = 4;
            this.BtnCopyPassword.TextColor = Color.White;
            this.BtnCopyPassword.UseVisualStyleBackColor = false;
            this.BtnCopyPassword.Click += new EventHandler(this.BtnCopyPassword_Click);
            // 
            // Label_SaveFolder
            // 
            this.Label_SaveFolder.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Left)));
            this.Label_SaveFolder.AutoSize = true;
            this.Label_SaveFolder.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Label_SaveFolder.ForeColor = Color.Black;
            this.Label_SaveFolder.Location = new Point(9, 81);
            this.Label_SaveFolder.Margin = new Padding(3);
            this.Label_SaveFolder.Name = "Label_SaveFolder";
            this.Label_SaveFolder.Size = new Size(143, 19);
            this.Label_SaveFolder.TabIndex = 5;
            this.Label_SaveFolder.Text = "Kaydedilecek Konum:";
            // 
            // Label_Compress
            // 
            this.Label_Compress.AutoSize = true;
            this.Label_Compress.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Label_Compress.ForeColor = Color.Black;
            this.Label_Compress.Location = new Point(423, 13);
            this.Label_Compress.Margin = new Padding(3);
            this.Label_Compress.Name = "Label_Compress";
            this.Label_Compress.Size = new Size(164, 19);
            this.Label_Compress.TabIndex = 8;
            this.Label_Compress.Text = "Klasör Sıkıştırma Düzeyi:";
            // 
            // Combo_Compress
            // 
            this.Combo_Compress.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Left)));
            this.Combo_Compress.ArrowColor = Color.White;
            this.Combo_Compress.ButtonColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            this.Combo_Compress.Cursor = Cursors.Hand;
            this.Combo_Compress.DrawMode = DrawMode.OwnerDrawFixed;
            this.Combo_Compress.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Combo_Compress.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.Combo_Compress.FormattingEnabled = true;
            this.Combo_Compress.ItemHeight = 23;
            this.Combo_Compress.Location = new Point(427, 36);
            this.Combo_Compress.Margin = new Padding(3, 3, 15, 15);
            this.Combo_Compress.Name = "Combo_Compress";
            this.Combo_Compress.Size = new Size(250, 29);
            this.Combo_Compress.TabIndex = 9;
            this.Combo_Compress.SelectedIndexChanged += new EventHandler(this.Combo_Compress_SelectedIndexChanged);
            // 
            // CheckOrjFileDelete
            // 
            this.CheckOrjFileDelete.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Left)));
            this.CheckOrjFileDelete.AutoSize = true;
            this.CheckOrjFileDelete.BorderRadius = 2F;
            this.CheckOrjFileDelete.BorderThickness = 1F;
            this.CheckOrjFileDelete.CheckedColor = Color.DodgerBlue;
            this.CheckOrjFileDelete.CheckMarkColor = Color.White;
            this.CheckOrjFileDelete.Cursor = Cursors.Hand;
            this.CheckOrjFileDelete.DrawUncheckedFill = false;
            this.CheckOrjFileDelete.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.CheckOrjFileDelete.Location = new Point(352, 108);
            this.CheckOrjFileDelete.MaxBorderRadius = 8F;
            this.CheckOrjFileDelete.MaxBorderThickness = 4F;
            this.CheckOrjFileDelete.Name = "CheckOrjFileDelete";
            this.CheckOrjFileDelete.Size = new Size(96, 21);
            this.CheckOrjFileDelete.TabIndex = 10;
            this.CheckOrjFileDelete.Text = "Orijinali Sil";
            this.CheckOrjFileDelete.TextAlign = ContentAlignment.MiddleRight;
            this.CheckOrjFileDelete.UncheckedBackColor = Color.Transparent;
            this.CheckOrjFileDelete.UncheckedBorderColor = Color.Gray;
            this.CheckOrjFileDelete.UseVisualStyleBackColor = true;
            // 
            // PanelBtns
            // 
            this.PanelBtns.Controls.Add(this.BtnSelect);
            this.PanelBtns.Controls.Add(this.BtnBurner);
            this.PanelBtns.Dock = DockStyle.Right;
            this.PanelBtns.Location = new Point(703, 10);
            this.PanelBtns.Name = "PanelBtns";
            this.PanelBtns.Padding = new Padding(0, 24, 0, 24);
            this.PanelBtns.Size = new Size(265, 124);
            this.PanelBtns.TabIndex = 11;
            // 
            // BtnSelect
            // 
            this.BtnSelect.BackColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            this.BtnSelect.BackgroundColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            this.BtnSelect.BorderColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            this.BtnSelect.BorderRadius = 10;
            this.BtnSelect.BorderSize = 0;
            this.BtnSelect.Cursor = Cursors.Hand;
            this.BtnSelect.Dock = DockStyle.Top;
            this.BtnSelect.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(106)))), ((int)(((byte)(137)))));
            this.BtnSelect.FlatAppearance.BorderSize = 0;
            this.BtnSelect.FlatStyle = FlatStyle.Flat;
            this.BtnSelect.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.BtnSelect.ForeColor = Color.White;
            this.BtnSelect.ImageAlign = ContentAlignment.MiddleLeft;
            this.BtnSelect.Location = new Point(0, 24);
            this.BtnSelect.Margin = new Padding(0, 10, 0, 0);
            this.BtnSelect.Name = "BtnSelect";
            this.BtnSelect.Padding = new Padding(10, 0, 10, 0);
            this.BtnSelect.Size = new Size(265, 35);
            this.BtnSelect.TabIndex = 0;
            this.BtnSelect.Text = " ÖĞE SEÇ";
            this.BtnSelect.TextAlign = ContentAlignment.MiddleLeft;
            this.BtnSelect.TextColor = Color.White;
            this.BtnSelect.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnSelect.UseVisualStyleBackColor = false;
            this.BtnSelect.Click += new EventHandler(this.BtnSelect_Click);
            // 
            // BtnBurner
            // 
            this.BtnBurner.BackColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            this.BtnBurner.BackgroundColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            this.BtnBurner.BorderColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            this.BtnBurner.BorderRadius = 10;
            this.BtnBurner.BorderSize = 0;
            this.BtnBurner.Cursor = Cursors.Hand;
            this.BtnBurner.Dock = DockStyle.Bottom;
            this.BtnBurner.FlatAppearance.BorderColor = Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(106)))), ((int)(((byte)(137)))));
            this.BtnBurner.FlatAppearance.BorderSize = 0;
            this.BtnBurner.FlatStyle = FlatStyle.Flat;
            this.BtnBurner.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.BtnBurner.ForeColor = Color.White;
            this.BtnBurner.ImageAlign = ContentAlignment.MiddleLeft;
            this.BtnBurner.Location = new Point(0, 65);
            this.BtnBurner.Margin = new Padding(0, 0, 0, 10);
            this.BtnBurner.Name = "BtnBurner";
            this.BtnBurner.Padding = new Padding(10, 0, 10, 0);
            this.BtnBurner.Size = new Size(265, 35);
            this.BtnBurner.TabIndex = 1;
            this.BtnBurner.Text = " ŞİFRELE";
            this.BtnBurner.TextAlign = ContentAlignment.MiddleLeft;
            this.BtnBurner.TextColor = Color.White;
            this.BtnBurner.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.BtnBurner.UseVisualStyleBackColor = false;
            this.BtnBurner.Click += new EventHandler(this.BtnBurner_Click);
            // 
            // BtnSavePath
            // 
            this.BtnSavePath.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Left)));
            this.BtnSavePath.BackColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            this.BtnSavePath.BackgroundColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            this.BtnSavePath.BorderColor = Color.DodgerBlue;
            this.BtnSavePath.BorderRadius = 5;
            this.BtnSavePath.BorderSize = 0;
            this.BtnSavePath.Cursor = Cursors.Hand;
            this.BtnSavePath.FlatAppearance.BorderSize = 0;
            this.BtnSavePath.FlatStyle = FlatStyle.Flat;
            this.BtnSavePath.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnSavePath.ForeColor = Color.White;
            this.BtnSavePath.Location = new Point(319, 105);
            this.BtnSavePath.Margin = new Padding(3, 3, 12, 3);
            this.BtnSavePath.Name = "BtnSavePath";
            this.BtnSavePath.Size = new Size(27, 27);
            this.BtnSavePath.TabIndex = 7;
            this.BtnSavePath.TextColor = Color.White;
            this.BtnSavePath.UseVisualStyleBackColor = false;
            this.BtnSavePath.Click += new EventHandler(this.BtnSavePath_Click);
            // 
            // BtnShowPassword
            // 
            this.BtnShowPassword.BackColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            this.BtnShowPassword.BackgroundColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            this.BtnShowPassword.BorderColor = Color.DodgerBlue;
            this.BtnShowPassword.BorderRadius = 5;
            this.BtnShowPassword.BorderSize = 0;
            this.BtnShowPassword.Cursor = Cursors.Hand;
            this.BtnShowPassword.FlatAppearance.BorderSize = 0;
            this.BtnShowPassword.FlatStyle = FlatStyle.Flat;
            this.BtnShowPassword.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            this.BtnShowPassword.ForeColor = Color.White;
            this.BtnShowPassword.Location = new Point(319, 37);
            this.BtnShowPassword.Name = "BtnShowPassword";
            this.BtnShowPassword.Size = new Size(27, 27);
            this.BtnShowPassword.TabIndex = 2;
            this.BtnShowPassword.TextColor = Color.White;
            this.BtnShowPassword.UseVisualStyleBackColor = false;
            this.BtnShowPassword.Click += new EventHandler(this.BtnShowPassword_Click);
            // 
            // TextBox_SaveFolder
            // 
            this.TextBox_SaveFolder.Anchor = ((AnchorStyles)((AnchorStyles.Bottom | AnchorStyles.Left)));
            this.TextBox_SaveFolder.BackColor = Color.White;
            this.TextBox_SaveFolder.BorderStyle = BorderStyle.FixedSingle;
            this.TextBox_SaveFolder.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.TextBox_SaveFolder.ForeColor = Color.Black;
            this.TextBox_SaveFolder.Location = new Point(13, 106);
            this.TextBox_SaveFolder.Name = "TextBox_SaveFolder";
            this.TextBox_SaveFolder.Size = new Size(300, 25);
            this.TextBox_SaveFolder.TabIndex = 6;
            // 
            // TextBox_Password
            // 
            this.TextBox_Password.Anchor = ((AnchorStyles)((AnchorStyles.Top | AnchorStyles.Left)));
            this.TextBox_Password.BackColor = Color.White;
            this.TextBox_Password.BorderStyle = BorderStyle.FixedSingle;
            this.TextBox_Password.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold);
            this.TextBox_Password.ForeColor = Color.Black;
            this.TextBox_Password.Location = new Point(13, 38);
            this.TextBox_Password.Margin = new Padding(3, 3, 3, 15);
            this.TextBox_Password.Name = "TextBox_Password";
            this.TextBox_Password.Size = new Size(300, 25);
            this.TextBox_Password.TabIndex = 1;
            this.TextBox_Password.UseSystemPasswordChar = true;
            // 
            // Label_Password
            // 
            this.Label_Password.AutoSize = true;
            this.Label_Password.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            this.Label_Password.ForeColor = Color.Black;
            this.Label_Password.Location = new Point(9, 13);
            this.Label_Password.Margin = new Padding(3);
            this.Label_Password.Name = "Label_Password";
            this.Label_Password.Size = new Size(41, 19);
            this.Label_Password.TabIndex = 0;
            this.Label_Password.Text = "Şifre:";
            // 
            // FAF_DGV
            // 
            this.FAF_DGV.AllowUserToAddRows = false;
            this.FAF_DGV.AllowUserToDeleteRows = false;
            this.FAF_DGV.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.FAF_DGV.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.FAF_DGV.Anchor = ((AnchorStyles)((((AnchorStyles.Top | AnchorStyles.Bottom) 
            | AnchorStyles.Left) 
            | AnchorStyles.Right)));
            this.FAF_DGV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.FAF_DGV.BackgroundColor = Color.White;
            this.FAF_DGV.BorderStyle = BorderStyle.None;
            this.FAF_DGV.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            dataGridViewCellStyle2.Font = new Font("Microsoft Sans Serif", 9.75F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(0, 3, 0, 3);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            this.FAF_DGV.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.FAF_DGV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.FAF_DGV.Cursor = Cursors.Default;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle3.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            this.FAF_DGV.DefaultCellStyle = dataGridViewCellStyle3;
            this.FAF_DGV.EnableHeadersVisualStyles = false;
            this.FAF_DGV.GridColor = Color.Gray;
            this.FAF_DGV.Location = new Point(15, 15);
            this.FAF_DGV.Margin = new Padding(3, 3, 3, 10);
            this.FAF_DGV.MultiSelect = false;
            this.FAF_DGV.Name = "FAF_DGV";
            this.FAF_DGV.ReadOnly = true;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point, ((byte)(162)));
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(111)))), ((int)(((byte)(141)))));
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            this.FAF_DGV.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.FAF_DGV.RowHeadersVisible = false;
            this.FAF_DGV.ScrollBars = ScrollBars.Vertical;
            this.FAF_DGV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.FAF_DGV.Size = new Size(978, 371);
            this.FAF_DGV.TabIndex = 0;
            this.FAF_DGV.SelectionChanged += new EventHandler(this.FAF_DGV_SelectionChanged);
            // 
            // HeaderMenu
            // 
            this.HeaderMenu.Items.AddRange(new ToolStripItem[] {
            this.settingsToolStripMenuItem,
            this.passwordGeneratorToolStripMenuItem,
            this.donateToolStripMenuItem,
            this.aboutToolStripMenuItem});
            this.HeaderMenu.Location = new Point(0, 0);
            this.HeaderMenu.Name = "HeaderMenu";
            this.HeaderMenu.Size = new Size(1008, 24);
            this.HeaderMenu.TabIndex = 0;
            this.HeaderMenu.Text = "menuStrip1";
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.themeToolStripMenuItem,
            this.languageToolStripMenuItem,
            this.startupToolStripMenuItem,
            this.safetyWarningsToolStripMenuItem,
            this.checkForUpdatesToolStripMenuItem});
            this.settingsToolStripMenuItem.ImageAlign = ContentAlignment.MiddleCenter;
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Size = new Size(61, 20);
            this.settingsToolStripMenuItem.Text = "Settings";
            // 
            // themeToolStripMenuItem
            // 
            this.themeToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.lightThemeToolStripMenuItem,
            this.darkThemeToolStripMenuItem,
            this.systemThemeToolStripMenuItem});
            this.themeToolStripMenuItem.Name = "themeToolStripMenuItem";
            this.themeToolStripMenuItem.Size = new Size(196, 22);
            this.themeToolStripMenuItem.Text = "Theme";
            // 
            // lightThemeToolStripMenuItem
            // 
            this.lightThemeToolStripMenuItem.Name = "lightThemeToolStripMenuItem";
            this.lightThemeToolStripMenuItem.ShortcutKeys = Keys.F1;
            this.lightThemeToolStripMenuItem.Size = new Size(170, 22);
            this.lightThemeToolStripMenuItem.Text = "Light Theme";
            this.lightThemeToolStripMenuItem.Click += new EventHandler(this.LightThemeToolStripMenuItem_Click);
            // 
            // darkThemeToolStripMenuItem
            // 
            this.darkThemeToolStripMenuItem.Name = "darkThemeToolStripMenuItem";
            this.darkThemeToolStripMenuItem.ShortcutKeys = Keys.F2;
            this.darkThemeToolStripMenuItem.Size = new Size(170, 22);
            this.darkThemeToolStripMenuItem.Text = "Dark Theme";
            this.darkThemeToolStripMenuItem.Click += new EventHandler(this.DarkThemeToolStripMenuItem_Click);
            // 
            // systemThemeToolStripMenuItem
            // 
            this.systemThemeToolStripMenuItem.Name = "systemThemeToolStripMenuItem";
            this.systemThemeToolStripMenuItem.ShortcutKeys = Keys.F3;
            this.systemThemeToolStripMenuItem.Size = new Size(170, 22);
            this.systemThemeToolStripMenuItem.Text = "System Theme";
            this.systemThemeToolStripMenuItem.Click += new EventHandler(this.SystemThemeToolStripMenuItem_Click);
            // 
            // languageToolStripMenuItem
            // 
            this.languageToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.arabicToolStripMenuItem,
            this.chineseToolStripMenuItem,
            this.englishToolStripMenuItem,
            this.dutchToolStripMenuItem,
            this.frenchToolStripMenuItem,
            this.germanToolStripMenuItem,
            this.hindiToolStripMenuItem,
            this.italianToolStripMenuItem,
            this.japaneseToolStripMenuItem,
            this.koreanToolStripMenuItem,
            this.polishToolStripMenuItem,
            this.portugueseToolStripMenuItem,
            this.russianToolStripMenuItem,
            this.spanishToolStripMenuItem,
            this.turkishToolStripMenuItem});
            this.languageToolStripMenuItem.Name = "languageToolStripMenuItem";
            this.languageToolStripMenuItem.Size = new Size(196, 22);
            this.languageToolStripMenuItem.Text = "Language";
            // 
            // arabicToolStripMenuItem
            // 
            this.arabicToolStripMenuItem.Name = "arabicToolStripMenuItem";
            this.arabicToolStripMenuItem.Size = new Size(134, 22);
            this.arabicToolStripMenuItem.Text = "Arabic";
            // 
            // chineseToolStripMenuItem
            // 
            this.chineseToolStripMenuItem.Name = "chineseToolStripMenuItem";
            this.chineseToolStripMenuItem.Size = new Size(134, 22);
            this.chineseToolStripMenuItem.Text = "Chinese";
            // 
            // englishToolStripMenuItem
            // 
            this.englishToolStripMenuItem.Name = "englishToolStripMenuItem";
            this.englishToolStripMenuItem.Size = new Size(134, 22);
            this.englishToolStripMenuItem.Text = "English";
            // 
            // dutchToolStripMenuItem
            // 
            this.dutchToolStripMenuItem.Name = "dutchToolStripMenuItem";
            this.dutchToolStripMenuItem.Size = new Size(134, 22);
            this.dutchToolStripMenuItem.Text = "Dutch";
            // 
            // frenchToolStripMenuItem
            // 
            this.frenchToolStripMenuItem.Name = "frenchToolStripMenuItem";
            this.frenchToolStripMenuItem.Size = new Size(134, 22);
            this.frenchToolStripMenuItem.Text = "French";
            // 
            // germanToolStripMenuItem
            // 
            this.germanToolStripMenuItem.Name = "germanToolStripMenuItem";
            this.germanToolStripMenuItem.Size = new Size(134, 22);
            this.germanToolStripMenuItem.Text = "German";
            // 
            // hindiToolStripMenuItem
            // 
            this.hindiToolStripMenuItem.Name = "hindiToolStripMenuItem";
            this.hindiToolStripMenuItem.Size = new Size(134, 22);
            this.hindiToolStripMenuItem.Text = "Hindi";
            // 
            // italianToolStripMenuItem
            // 
            this.italianToolStripMenuItem.Name = "italianToolStripMenuItem";
            this.italianToolStripMenuItem.Size = new Size(134, 22);
            this.italianToolStripMenuItem.Text = "Italian";
            // 
            // japaneseToolStripMenuItem
            // 
            this.japaneseToolStripMenuItem.Name = "japaneseToolStripMenuItem";
            this.japaneseToolStripMenuItem.Size = new Size(134, 22);
            this.japaneseToolStripMenuItem.Text = "Japanese";
            // 
            // koreanToolStripMenuItem
            // 
            this.koreanToolStripMenuItem.Name = "koreanToolStripMenuItem";
            this.koreanToolStripMenuItem.Size = new Size(134, 22);
            this.koreanToolStripMenuItem.Text = "Korean";
            // 
            // polishToolStripMenuItem
            // 
            this.polishToolStripMenuItem.Name = "polishToolStripMenuItem";
            this.polishToolStripMenuItem.Size = new Size(134, 22);
            this.polishToolStripMenuItem.Text = "Polish";
            // 
            // portugueseToolStripMenuItem
            // 
            this.portugueseToolStripMenuItem.Name = "portugueseToolStripMenuItem";
            this.portugueseToolStripMenuItem.Size = new Size(134, 22);
            this.portugueseToolStripMenuItem.Text = "Portuguese";
            // 
            // russianToolStripMenuItem
            // 
            this.russianToolStripMenuItem.Name = "russianToolStripMenuItem";
            this.russianToolStripMenuItem.Size = new Size(134, 22);
            this.russianToolStripMenuItem.Text = "Russian";
            // 
            // spanishToolStripMenuItem
            // 
            this.spanishToolStripMenuItem.Name = "spanishToolStripMenuItem";
            this.spanishToolStripMenuItem.Size = new Size(134, 22);
            this.spanishToolStripMenuItem.Text = "Spanish";
            // 
            // turkishToolStripMenuItem
            // 
            this.turkishToolStripMenuItem.Name = "turkishToolStripMenuItem";
            this.turkishToolStripMenuItem.Size = new Size(134, 22);
            this.turkishToolStripMenuItem.Text = "Turkish";
            // 
            // startupToolStripMenuItem
            // 
            this.startupToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.windowedToolStripMenuItem,
            this.fullScreenToolStripMenuItem});
            this.startupToolStripMenuItem.Name = "startupToolStripMenuItem";
            this.startupToolStripMenuItem.Size = new Size(196, 22);
            this.startupToolStripMenuItem.Text = "Startup Mode";
            // 
            // windowedToolStripMenuItem
            // 
            this.windowedToolStripMenuItem.Name = "windowedToolStripMenuItem";
            this.windowedToolStripMenuItem.ShortcutKeys = Keys.F4;
            this.windowedToolStripMenuItem.Size = new Size(150, 22);
            this.windowedToolStripMenuItem.Text = "Windowed";
            this.windowedToolStripMenuItem.Click += new EventHandler(this.WindowedToolStripMenuItem_Click);
            // 
            // fullScreenToolStripMenuItem
            // 
            this.fullScreenToolStripMenuItem.Name = "fullScreenToolStripMenuItem";
            this.fullScreenToolStripMenuItem.ShortcutKeys = Keys.F5;
            this.fullScreenToolStripMenuItem.Size = new Size(150, 22);
            this.fullScreenToolStripMenuItem.Text = "Full Screen";
            this.fullScreenToolStripMenuItem.Click += new EventHandler(this.FullScreenToolStripMenuItem_Click);
            // 
            // safetyWarningsToolStripMenuItem
            // 
            this.safetyWarningsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
            this.safetyWarningsOnToolStripMenuItem,
            this.safetyWarningsOffToolStripMenuItem});
            this.safetyWarningsToolStripMenuItem.Name = "safetyWarningsToolStripMenuItem";
            this.safetyWarningsToolStripMenuItem.Size = new Size(196, 22);
            this.safetyWarningsToolStripMenuItem.Text = "Safety Warnings";
            // 
            // safetyWarningsOnToolStripMenuItem
            // 
            this.safetyWarningsOnToolStripMenuItem.Name = "safetyWarningsOnToolStripMenuItem";
            this.safetyWarningsOnToolStripMenuItem.ShortcutKeys = Keys.F6;
            this.safetyWarningsOnToolStripMenuItem.Size = new Size(145, 22);
            this.safetyWarningsOnToolStripMenuItem.Text = "Safety On";
            this.safetyWarningsOnToolStripMenuItem.Click += new EventHandler(this.SafetyOnToolStripMenuItem_Click);
            // 
            // safetyWarningsOffToolStripMenuItem
            // 
            this.safetyWarningsOffToolStripMenuItem.Name = "safetyWarningsOffToolStripMenuItem";
            this.safetyWarningsOffToolStripMenuItem.ShortcutKeys = Keys.F7;
            this.safetyWarningsOffToolStripMenuItem.Size = new Size(145, 22);
            this.safetyWarningsOffToolStripMenuItem.Text = "Safety Off";
            this.safetyWarningsOffToolStripMenuItem.Click += new EventHandler(this.SafetyOffToolStripMenuItem_Click);
            // 
            // checkForUpdatesToolStripMenuItem
            // 
            this.checkForUpdatesToolStripMenuItem.Name = "checkForUpdatesToolStripMenuItem";
            this.checkForUpdatesToolStripMenuItem.ShortcutKeys = Keys.F11;
            this.checkForUpdatesToolStripMenuItem.Size = new Size(196, 22);
            this.checkForUpdatesToolStripMenuItem.Text = "Check for Updates";
            this.checkForUpdatesToolStripMenuItem.Click += new EventHandler(this.CheckForUpdatesToolStripMenuItem_Click);
            // 
            // passwordGeneratorToolStripMenuItem
            // 
            this.passwordGeneratorToolStripMenuItem.ImageAlign = ContentAlignment.MiddleCenter;
            this.passwordGeneratorToolStripMenuItem.Name = "passwordGeneratorToolStripMenuItem";
            this.passwordGeneratorToolStripMenuItem.ShortcutKeys = ((Keys)((Keys.Control | Keys.P)));
            this.passwordGeneratorToolStripMenuItem.Size = new Size(124, 20);
            this.passwordGeneratorToolStripMenuItem.Text = "Password Generator";
            this.passwordGeneratorToolStripMenuItem.Click += new EventHandler(this.PasswordGeneratorToolStripMenuItem_Click);
            // 
            // donateToolStripMenuItem
            // 
            this.donateToolStripMenuItem.ImageAlign = ContentAlignment.MiddleCenter;
            this.donateToolStripMenuItem.Name = "donateToolStripMenuItem";
            this.donateToolStripMenuItem.ShortcutKeys = ((Keys)(((Keys.Control | Keys.Alt) 
            | Keys.D)));
            this.donateToolStripMenuItem.Size = new Size(57, 20);
            this.donateToolStripMenuItem.Text = "Donate";
            this.donateToolStripMenuItem.Click += new EventHandler(this.DonateToolStripMenuItem_Click);
            // 
            // aboutToolStripMenuItem
            // 
            this.aboutToolStripMenuItem.ImageAlign = ContentAlignment.MiddleCenter;
            this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            this.aboutToolStripMenuItem.ShortcutKeys = Keys.F12;
            this.aboutToolStripMenuItem.Size = new Size(52, 20);
            this.aboutToolStripMenuItem.Text = "About";
            this.aboutToolStripMenuItem.Click += new EventHandler(this.AboutToolStripMenuItem_Click);
            // 
            // MainToolTip
            // 
            this.MainToolTip.OwnerDraw = true;
            this.MainToolTip.Draw += new DrawToolTipEventHandler(this.MainToolTip_Draw);
            // 
            // EncryphixMain
            // 
            this.AcceptButton = this.BtnBurner;
            this.AllowDrop = true;
            this.AutoScaleDimensions = new SizeF(96F, 96F);
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.ClientSize = new Size(1008, 601);
            this.Controls.Add(this.PanelBack);
            this.Controls.Add(this.HeaderMenu);
            this.DoubleBuffered = true;
            this.Icon = Resources.EncryphixLogo;
            this.MinimumSize = new Size(1024, 640);
            this.Name = "EncryphixMain";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Encryphix";
            this.FormClosing += new FormClosingEventHandler(this.Encryphix_FormClosing);
            this.Load += new EventHandler(this.Encryphix_Load);
            this.DragDrop += new DragEventHandler(this.Encryphix_DragDrop);
            this.DragEnter += new DragEventHandler(this.Encryphix_DragEnter);
            this.PanelBack.ResumeLayout(false);
            this.Progress_BG.ResumeLayout(false);
            this.PanelControl.ResumeLayout(false);
            this.PanelControl.PerformLayout();
            this.PanelBtns.ResumeLayout(false);
            ((ISupportInitialize)(this.FAF_DGV)).EndInit();
            this.HeaderMenu.ResumeLayout(false);
            this.HeaderMenu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Panel PanelBack;
        private TSCustomPanel PanelControl;
        private TSCustomButton BtnBurner;
        private Label Label_Password;
        private TextBox TextBox_Password;
        private TSCustomPanel Progress_BG;
        private TSCustomPanel Progress_FE;
        private TSCustomButton BtnSelect;
        private TextBox TextBox_SaveFolder;
        private Label Label_SaveFolder;
        private TSCustomButton BtnShowPassword;
        private TSCustomButton BtnSavePath;
        private Panel PanelBtns;
        private MenuStrip HeaderMenu;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private ToolStripMenuItem themeToolStripMenuItem;
        private ToolStripMenuItem lightThemeToolStripMenuItem;
        private ToolStripMenuItem darkThemeToolStripMenuItem;
        private ToolStripMenuItem languageToolStripMenuItem;
        private ToolStripMenuItem englishToolStripMenuItem;
        private ToolStripMenuItem turkishToolStripMenuItem;
        private ToolStripMenuItem startupToolStripMenuItem;
        private ToolStripMenuItem checkForUpdatesToolStripMenuItem;
        private ToolStripMenuItem donateToolStripMenuItem;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem windowedToolStripMenuItem;
        private ToolStripMenuItem fullScreenToolStripMenuItem;
        private DataGridView FAF_DGV;
        private TSCustomCheckBox CheckOrjFileDelete;
        private ToolTip MainToolTip;
        private ToolStripMenuItem systemThemeToolStripMenuItem;
        private ToolStripMenuItem safetyWarningsToolStripMenuItem;
        private ToolStripMenuItem safetyWarningsOnToolStripMenuItem;
        private ToolStripMenuItem safetyWarningsOffToolStripMenuItem;
        private TSCustomComboBox Combo_Compress;
        private Label Label_Compress;
        private ToolStripMenuItem arabicToolStripMenuItem;
        private ToolStripMenuItem chineseToolStripMenuItem;
        private ToolStripMenuItem frenchToolStripMenuItem;
        private ToolStripMenuItem germanToolStripMenuItem;
        private ToolStripMenuItem hindiToolStripMenuItem;
        private ToolStripMenuItem italianToolStripMenuItem;
        private ToolStripMenuItem japaneseToolStripMenuItem;
        private ToolStripMenuItem koreanToolStripMenuItem;
        private ToolStripMenuItem polishToolStripMenuItem;
        private ToolStripMenuItem portugueseToolStripMenuItem;
        private ToolStripMenuItem russianToolStripMenuItem;
        private ToolStripMenuItem spanishToolStripMenuItem;
        private ToolStripMenuItem dutchToolStripMenuItem;
        private ToolStripMenuItem passwordGeneratorToolStripMenuItem;
        private TSCustomButton BtnCopyPassword;
        private TSCustomButton BtnRndPssGen;
    }
}

