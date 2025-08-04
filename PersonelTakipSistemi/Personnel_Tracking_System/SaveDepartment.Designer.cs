namespace Personnel_Tracking_System
{
    partial class SaveDepartment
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
            luBranch = new ComboBox();
            btnSave = new Button();
            tbDepartment = new TextBox();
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
            panel1.Controls.Add(luBranch);
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(tbDepartment);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(ad);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(300, 84);
            panel1.Name = "panel1";
            panel1.Size = new Size(584, 434);
            panel1.TabIndex = 3;
            // 
            // luBranch
            // 
            luBranch.DropDownStyle = ComboBoxStyle.DropDownList;
            luBranch.FormattingEnabled = true;
            luBranch.Location = new Point(321, 209);
            luBranch.Name = "luBranch";
            luBranch.Size = new Size(151, 28);
            luBranch.TabIndex = 27;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSave.Location = new Point(197, 311);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(160, 52);
            btnSave.TabIndex = 26;
            btnSave.Text = "Kaydet";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // tbDepartment
            // 
            tbDepartment.Location = new Point(321, 154);
            tbDepartment.Name = "tbDepartment";
            tbDepartment.Size = new Size(151, 27);
            tbDepartment.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.Location = new Point(103, 212);
            label2.Name = "label2";
            label2.Size = new Size(102, 25);
            label2.TabIndex = 2;
            label2.Text = "Şube Adı :";
            // 
            // ad
            // 
            ad.AutoSize = true;
            ad.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            ad.Location = new Point(103, 156);
            ad.Name = "ad";
            ad.Size = new Size(158, 25);
            ad.TabIndex = 1;
            ad.Text = "Departman Adı :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(81, 44);
            label1.Name = "label1";
            label1.Size = new Size(428, 57);
            label1.TabIndex = 0;
            label1.Text = "Departman İşlemleri";
            // 
            // SaveDepartment
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(1185, 602);
            Controls.Add(panel1);
            Name = "SaveDepartment";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Departman";
            WindowState = FormWindowState.Maximized;
            Load += AddDepartment_Load;
            Resize += SaveDepartment_Resize;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button btnSave;
        private TextBox tbDepartment;
        private Label label2;
        private Label ad;
        private Label label1;
        private ComboBox luBranch;
    }
}