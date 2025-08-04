namespace Personnel_Tracking_System
{
    partial class SavePosition
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            luBranchName = new ComboBox();
            label3 = new Label();
            luDepartmentName = new ComboBox();
            btnSave = new Button();
            tbPositionName = new TextBox();
            label2 = new Label();
            ad = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.None;
            panel1.BackColor = Color.WhiteSmoke;
            panel1.Controls.Add(luBranchName);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(luDepartmentName);
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(tbPositionName);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(ad);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(328, 67);
            panel1.Name = "panel1";
            panel1.Size = new Size(584, 434);
            panel1.TabIndex = 4;
            // 
            // luBranchName
            // 
            luBranchName.DropDownStyle = ComboBoxStyle.DropDownList;
            luBranchName.FormattingEnabled = true;
            luBranchName.Location = new Point(339, 212);
            luBranchName.Name = "luBranchName";
            luBranchName.Size = new Size(151, 28);
            luBranchName.TabIndex = 30;
            luBranchName.SelectedIndexChanged += luBranch_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.Location = new Point(121, 215);
            label3.Name = "label3";
            label3.Size = new Size(102, 25);
            label3.TabIndex = 29;
            label3.Text = "Şube Adı :";
            // 
            // luDepartmentName
            // 
            luDepartmentName.DropDownStyle = ComboBoxStyle.DropDownList;
            luDepartmentName.FormattingEnabled = true;
            luDepartmentName.Location = new Point(339, 259);
            luDepartmentName.Name = "luDepartmentName";
            luDepartmentName.Size = new Size(151, 28);
            luDepartmentName.TabIndex = 27;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSave.Location = new Point(207, 320);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(160, 52);
            btnSave.TabIndex = 26;
            btnSave.Text = "Kaydet";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += button1_Click;
            // 
            // tbPositionName
            // 
            tbPositionName.Location = new Point(339, 165);
            tbPositionName.Name = "tbPositionName";
            tbPositionName.Size = new Size(151, 27);
            tbPositionName.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.Location = new Point(121, 262);
            label2.Name = "label2";
            label2.Size = new Size(158, 25);
            label2.TabIndex = 2;
            label2.Text = "Departman Adı :";
            // 
            // ad
            // 
            ad.AutoSize = true;
            ad.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            ad.Location = new Point(121, 167);
            ad.Name = "ad";
            ad.Size = new Size(136, 25);
            ad.TabIndex = 1;
            ad.Text = "Pozisyon Adı :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(110, 55);
            label1.Name = "label1";
            label1.Size = new Size(380, 57);
            label1.TabIndex = 0;
            label1.Text = "Pozisyon İşlemleri";
            // 
            // SavePosition
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(1366, 663);
            Controls.Add(panel1);
            Name = "SavePosition";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pozisyon";
            WindowState = FormWindowState.Maximized;
            Load += AddPosition_Load;
            Resize += SavePosition_Resize;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private ComboBox luDepartmentName;
        private Button btnSave;
        private TextBox tbPositionName;
        private Label label2;
        private Label ad;
        private Label label1;
        private ComboBox luBranchName;
        private Label label3;
    }
}