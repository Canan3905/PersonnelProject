namespace Personnel_Tracking_System
{
    partial class Personnell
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
            splitContainer1 = new SplitContainer();
            panel2 = new Panel();
            groupBox2 = new GroupBox();
            btnMainPage = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            Filtre = new GroupBox();
            rbPasif = new RadioButton();
            btnFilter = new Button();
            btnList = new Button();
            rbAll = new RadioButton();
            rbActive = new RadioButton();
            tbFilter = new TextBox();
            luFilter = new ComboBox();
            dataGridView1 = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            panel2.SuspendLayout();
            groupBox2.SuspendLayout();
            Filtre.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.Controls.Add(splitContainer1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1841, 944);
            panel1.TabIndex = 3;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(panel2);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dataGridView1);
            splitContainer1.Size = new Size(1841, 944);
            splitContainer1.SplitterDistance = 219;
            splitContainer1.TabIndex = 14;
            // 
            // panel2
            // 
            panel2.Controls.Add(groupBox2);
            panel2.Controls.Add(Filtre);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(219, 944);
            panel2.TabIndex = 15;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnMainPage);
            groupBox2.Controls.Add(btnAdd);
            groupBox2.Controls.Add(btnUpdate);
            groupBox2.Dock = DockStyle.Bottom;
            groupBox2.Location = new Point(0, 410);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(219, 534);
            groupBox2.TabIndex = 15;
            groupBox2.TabStop = false;
            // 
            // btnMainPage
            // 
            btnMainPage.BackColor = Color.Blue;
            btnMainPage.Dock = DockStyle.Bottom;
            btnMainPage.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMainPage.ForeColor = Color.White;
            btnMainPage.Location = new Point(3, 473);
            btnMainPage.Name = "btnMainPage";
            btnMainPage.Size = new Size(213, 58);
            btnMainPage.TabIndex = 4;
            btnMainPage.Text = "ANA SAYFA";
            btnMainPage.UseVisualStyleBackColor = false;
            btnMainPage.Click += button6_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Lime;
            btnAdd.Dock = DockStyle.Top;
            btnAdd.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(3, 85);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(213, 62);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Ekle";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += button2_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(255, 128, 0);
            btnUpdate.Dock = DockStyle.Top;
            btnUpdate.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(3, 23);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(213, 62);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "Güncelle";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += button4_Click;
            // 
            // Filtre
            // 
            Filtre.Controls.Add(rbPasif);
            Filtre.Controls.Add(btnFilter);
            Filtre.Controls.Add(btnList);
            Filtre.Controls.Add(rbAll);
            Filtre.Controls.Add(rbActive);
            Filtre.Controls.Add(tbFilter);
            Filtre.Controls.Add(luFilter);
            Filtre.Dock = DockStyle.Top;
            Filtre.Location = new Point(0, 0);
            Filtre.Name = "Filtre";
            Filtre.Size = new Size(219, 316);
            Filtre.TabIndex = 14;
            Filtre.TabStop = false;
            // 
            // rbPasif
            // 
            rbPasif.AutoSize = true;
            rbPasif.Dock = DockStyle.Top;
            rbPasif.Location = new Point(3, 126);
            rbPasif.Name = "rbPasif";
            rbPasif.Size = new Size(213, 24);
            rbPasif.TabIndex = 12;
            rbPasif.TabStop = true;
            rbPasif.Text = "Ayrılmış";
            rbPasif.UseVisualStyleBackColor = true;
            // 
            // btnFilter
            // 
            btnFilter.BackColor = Color.LightSkyBlue;
            btnFilter.Dock = DockStyle.Bottom;
            btnFilter.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnFilter.ForeColor = Color.White;
            btnFilter.Location = new Point(3, 190);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(213, 61);
            btnFilter.TabIndex = 2;
            btnFilter.Text = "Ara";
            btnFilter.UseVisualStyleBackColor = false;
            btnFilter.Click += btnFilter_Click;
            // 
            // btnList
            // 
            btnList.BackColor = Color.DarkGray;
            btnList.Dock = DockStyle.Bottom;
            btnList.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnList.ForeColor = Color.White;
            btnList.Location = new Point(3, 251);
            btnList.Name = "btnList";
            btnList.Size = new Size(213, 62);
            btnList.TabIndex = 8;
            btnList.Text = "Tümünü Listele";
            btnList.UseVisualStyleBackColor = false;
            btnList.Click += button5_Click;
            // 
            // rbAll
            // 
            rbAll.AutoSize = true;
            rbAll.Dock = DockStyle.Top;
            rbAll.Location = new Point(3, 102);
            rbAll.Name = "rbAll";
            rbAll.Size = new Size(213, 24);
            rbAll.TabIndex = 13;
            rbAll.TabStop = true;
            rbAll.Text = "Tümü";
            rbAll.UseVisualStyleBackColor = true;
            // 
            // rbActive
            // 
            rbActive.AutoSize = true;
            rbActive.Dock = DockStyle.Top;
            rbActive.Location = new Point(3, 78);
            rbActive.Name = "rbActive";
            rbActive.Size = new Size(213, 24);
            rbActive.TabIndex = 11;
            rbActive.TabStop = true;
            rbActive.Text = "Çalışıyor";
            rbActive.UseVisualStyleBackColor = true;
            // 
            // tbFilter
            // 
            tbFilter.Dock = DockStyle.Top;
            tbFilter.Location = new Point(3, 51);
            tbFilter.Name = "tbFilter";
            tbFilter.Size = new Size(213, 27);
            tbFilter.TabIndex = 3;
            tbFilter.KeyDown += tbFilter_KeyDown;
            // 
            // luFilter
            // 
            luFilter.Dock = DockStyle.Top;
            luFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            luFilter.FormattingEnabled = true;
            luFilter.Items.AddRange(new object[] { "Personel Adı", "T.C Kimlik No", "Şube Adı", "Departman Adı", "Pozisyon Adı" });
            luFilter.Location = new Point(3, 23);
            luFilter.Name = "luFilter";
            luFilter.Size = new Size(213, 28);
            luFilter.TabIndex = 10;
            luFilter.SelectedIndexChanged += luFilter_SelectedIndexChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = SystemColors.ButtonFace;
            dataGridView1.ColumnHeadersHeight = 29;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1618, 944);
            dataGridView1.TabIndex = 4;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // Personnell
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(1841, 944);
            Controls.Add(panel1);
            Name = "Personnell";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Personel İşlemleri";
            WindowState = FormWindowState.Maximized;
            Load += Personnel_Load;
            panel1.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            Filtre.ResumeLayout(false);
            Filtre.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private ComboBox luFilter;
        private Button btnList;
        private Button btnUpdate;
        private Button btnAdd;
        private DataGridView dataGridView1;
        private TextBox tbFilter;
        private Button btnFilter;
        private Button btnMainPage;
        private RadioButton rbPasif;
        private RadioButton rbActive;
        private RadioButton rbAll;
        private SplitContainer splitContainer1;
        private Panel panel2;
        private GroupBox Filtre;
        private GroupBox groupBox2;
    }
}