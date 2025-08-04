namespace Personnel_Tracking_System
{
    partial class SavePersonnel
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
            luEducation = new ComboBox();
            dtTerminationDate = new DateTimePicker();
            label12 = new Label();
            dtHireDate = new DateTimePicker();
            dtBirthDate = new DateTimePicker();
            tbAdress = new TextBox();
            button1 = new Button();
            mtbIdentity = new MaskedTextBox();
            tbBirtPlace = new TextBox();
            mtbPhone = new MaskedTextBox();
            luBranch = new ComboBox();
            luDepartment = new ComboBox();
            luPosition = new ComboBox();
            tbSurname = new TextBox();
            tbName = new TextBox();
            label13 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label3 = new Label();
            label4 = new Label();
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
            panel1.Controls.Add(luEducation);
            panel1.Controls.Add(dtTerminationDate);
            panel1.Controls.Add(label12);
            panel1.Controls.Add(dtHireDate);
            panel1.Controls.Add(dtBirthDate);
            panel1.Controls.Add(tbAdress);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(mtbIdentity);
            panel1.Controls.Add(tbBirtPlace);
            panel1.Controls.Add(mtbPhone);
            panel1.Controls.Add(luBranch);
            panel1.Controls.Add(luDepartment);
            panel1.Controls.Add(luPosition);
            panel1.Controls.Add(tbSurname);
            panel1.Controls.Add(tbName);
            panel1.Controls.Add(label13);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(label10);
            panel1.Controls.Add(label11);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(ad);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(165, 20);
            panel1.Name = "panel1";
            panel1.Size = new Size(954, 682);
            panel1.TabIndex = 1;
            // 
            // luEducation
            // 
            luEducation.DropDownStyle = ComboBoxStyle.DropDownList;
            luEducation.FormattingEnabled = true;
            luEducation.Items.AddRange(new object[] { "İlköğretim", "Ortaokul", "Lise", "Ön Lisans", "Lisans", "Yüksek Lisans", "Doktora" });
            luEducation.Location = new Point(536, 344);
            luEducation.Name = "luEducation";
            luEducation.Size = new Size(183, 28);
            luEducation.TabIndex = 35;
            // 
            // dtTerminationDate
            // 
            dtTerminationDate.Checked = false;
            dtTerminationDate.Format = DateTimePickerFormat.Short;
            dtTerminationDate.Location = new Point(536, 495);
            dtTerminationDate.MinDate = new DateTime(2008, 1, 1, 0, 0, 0, 0);
            dtTerminationDate.Name = "dtTerminationDate";
            dtTerminationDate.ShowCheckBox = true;
            dtTerminationDate.Size = new Size(183, 27);
            dtTerminationDate.TabIndex = 34;
            dtTerminationDate.Value = new DateTime(2025, 7, 14, 0, 0, 0, 0);
            dtTerminationDate.ValueChanged += dtTerminationDate_ValueChanged;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label12.Location = new Point(295, 497);
            label12.Name = "label12";
            label12.Size = new Size(111, 25);
            label12.TabIndex = 33;
            label12.Text = "İşten Çıkış :";
            // 
            // dtHireDate
            // 
            dtHireDate.Format = DateTimePickerFormat.Short;
            dtHireDate.Location = new Point(536, 465);
            dtHireDate.MaxDate = new DateTime(2100, 12, 31, 0, 0, 0, 0);
            dtHireDate.MinDate = new DateTime(2000, 1, 1, 0, 0, 0, 0);
            dtHireDate.Name = "dtHireDate";
            dtHireDate.Size = new Size(183, 27);
            dtHireDate.TabIndex = 30;
            dtHireDate.Value = new DateTime(2025, 7, 16, 0, 0, 0, 0);
            // 
            // dtBirthDate
            // 
            dtBirthDate.Format = DateTimePickerFormat.Short;
            dtBirthDate.Location = new Point(536, 225);
            dtBirthDate.MaxDate = new DateTime(2010, 12, 31, 0, 0, 0, 0);
            dtBirthDate.MinDate = new DateTime(1900, 1, 1, 0, 0, 0, 0);
            dtBirthDate.Name = "dtBirthDate";
            dtBirthDate.Size = new Size(183, 27);
            dtBirthDate.TabIndex = 29;
            dtBirthDate.Value = new DateTime(2000, 1, 1, 0, 0, 0, 0);
            // 
            // tbAdress
            // 
            tbAdress.Location = new Point(536, 285);
            tbAdress.Name = "tbAdress";
            tbAdress.Size = new Size(183, 27);
            tbAdress.TabIndex = 19;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button1.Location = new Point(418, 545);
            button1.Name = "button1";
            button1.Size = new Size(160, 52);
            button1.TabIndex = 26;
            button1.Text = "Kaydet";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // mtbIdentity
            // 
            mtbIdentity.Location = new Point(536, 195);
            mtbIdentity.Mask = "00000000000";
            mtbIdentity.Name = "mtbIdentity";
            mtbIdentity.Size = new Size(183, 27);
            mtbIdentity.TabIndex = 16;
            mtbIdentity.ValidatingType = typeof(int);
            // 
            // tbBirtPlace
            // 
            tbBirtPlace.Location = new Point(536, 255);
            tbBirtPlace.Name = "tbBirtPlace";
            tbBirtPlace.Size = new Size(183, 27);
            tbBirtPlace.TabIndex = 18;
            // 
            // mtbPhone
            // 
            mtbPhone.Location = new Point(536, 315);
            mtbPhone.Mask = "0(999) 000-0000";
            mtbPhone.Name = "mtbPhone";
            mtbPhone.Size = new Size(183, 27);
            mtbPhone.TabIndex = 20;
            // 
            // luBranch
            // 
            luBranch.DropDownStyle = ComboBoxStyle.DropDownList;
            luBranch.FormattingEnabled = true;
            luBranch.Location = new Point(536, 374);
            luBranch.Name = "luBranch";
            luBranch.Size = new Size(183, 28);
            luBranch.TabIndex = 22;
            // 
            // luDepartment
            // 
            luDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            luDepartment.FormattingEnabled = true;
            luDepartment.Location = new Point(536, 404);
            luDepartment.Name = "luDepartment";
            luDepartment.Size = new Size(183, 28);
            luDepartment.TabIndex = 23;
            // 
            // luPosition
            // 
            luPosition.DropDownStyle = ComboBoxStyle.DropDownList;
            luPosition.FormattingEnabled = true;
            luPosition.Location = new Point(536, 434);
            luPosition.Name = "luPosition";
            luPosition.Size = new Size(183, 28);
            luPosition.TabIndex = 24;
            // 
            // tbSurname
            // 
            tbSurname.Location = new Point(536, 168);
            tbSurname.Name = "tbSurname";
            tbSurname.Size = new Size(183, 27);
            tbSurname.TabIndex = 15;
            // 
            // tbName
            // 
            tbName.Location = new Point(536, 141);
            tbName.Name = "tbName";
            tbName.Size = new Size(183, 27);
            tbName.TabIndex = 14;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label13.Location = new Point(295, 467);
            label13.Name = "label13";
            label13.Size = new Size(134, 25);
            label13.TabIndex = 12;
            label13.Text = "İşe Başlangıç :";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label9.Location = new Point(295, 437);
            label9.Name = "label9";
            label9.Size = new Size(113, 25);
            label9.TabIndex = 11;
            label9.Text = "Pozisyonu :";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label10.Location = new Point(295, 407);
            label10.Name = "label10";
            label10.Size = new Size(128, 25);
            label10.TabIndex = 10;
            label10.Text = "Departmanı :";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label11.Location = new Point(295, 377);
            label11.Name = "label11";
            label11.Size = new Size(80, 25);
            label11.TabIndex = 9;
            label11.Text = "Şubesi :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label5.Location = new Point(295, 347);
            label5.Name = "label5";
            label5.Size = new Size(158, 25);
            label5.TabIndex = 8;
            label5.Text = "Eğitim Durumu :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label6.Location = new Point(295, 317);
            label6.Name = "label6";
            label6.Size = new Size(119, 25);
            label6.TabIndex = 7;
            label6.Text = "Telefon No :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label7.Location = new Point(295, 287);
            label7.Name = "label7";
            label7.Size = new Size(78, 25);
            label7.TabIndex = 6;
            label7.Text = "Adresi :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label8.Location = new Point(295, 257);
            label8.Name = "label8";
            label8.Size = new Size(122, 25);
            label8.TabIndex = 5;
            label8.Text = "DoğumYeri :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label3.Location = new Point(295, 227);
            label3.Name = "label3";
            label3.Size = new Size(142, 25);
            label3.TabIndex = 4;
            label3.Text = "Doğum Tarihi :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label4.Location = new Point(295, 197);
            label4.Name = "label4";
            label4.Size = new Size(140, 25);
            label4.TabIndex = 3;
            label4.Text = "T.C Kimlik No :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.Location = new Point(295, 168);
            label2.Name = "label2";
            label2.Size = new Size(82, 25);
            label2.TabIndex = 2;
            label2.Text = "Soyadı :";
            // 
            // ad
            // 
            ad.AutoSize = true;
            ad.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            ad.Location = new Point(295, 143);
            ad.Name = "ad";
            ad.Size = new Size(52, 25);
            ad.TabIndex = 1;
            ad.Text = "Adı :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ControlDarkDark;
            label1.Location = new Point(313, 54);
            label1.Name = "label1";
            label1.Size = new Size(374, 57);
            label1.TabIndex = 0;
            label1.Text = "Personel İşlemleri";
            // 
            // SavePersonnel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(1232, 717);
            Controls.Add(panel1);
            Name = "SavePersonnel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Personel";
            WindowState = FormWindowState.Maximized;
            Load += AddPersonnel_Load;
            Resize += SavePersonnel_Resize;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label3;
        private Label label4;
        private Label label2;
        private Label ad;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private TextBox tbSurname;
        private TextBox tbName;
        private Label label13;
        private MaskedTextBox mtbIdentity;
        private TextBox tbBirtPlace;
        private MaskedTextBox mtbPhone;
        private ComboBox luBranch;
        private ComboBox luDepartment;
        private ComboBox luPosition;
        private Button button1;
        private TextBox tbAdress;
        private DateTimePicker dtBirthDate;
        private DateTimePicker dtHireDate;
        private DateTimePicker dtTerminationDate;
        private Label label12;
        private ComboBox luEducation;
    }
}