namespace Personnel_Tracking_System
{
    partial class Departmentt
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
            groupBox2 = new GroupBox();
            btnDelete = new Button();
            btnMainPage = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            groupBox1 = new GroupBox();
            btnFilter = new Button();
            btnList = new Button();
            tbFilter = new TextBox();
            luFilter = new ComboBox();
            dataGridView1 = new DataGridView();
            splitContainer1 = new SplitContainer();
            panel1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(groupBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(236, 944);
            panel1.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnDelete);
            groupBox2.Controls.Add(btnMainPage);
            groupBox2.Controls.Add(btnAdd);
            groupBox2.Controls.Add(btnUpdate);
            groupBox2.Dock = DockStyle.Bottom;
            groupBox2.Location = new Point(0, 421);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(236, 523);
            groupBox2.TabIndex = 14;
            groupBox2.TabStop = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Dock = DockStyle.Top;
            btnDelete.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(3, 147);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(230, 62);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Sil";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += button3_Click;
            // 
            // btnMainPage
            // 
            btnMainPage.BackColor = Color.Blue;
            btnMainPage.Dock = DockStyle.Bottom;
            btnMainPage.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMainPage.ForeColor = Color.White;
            btnMainPage.Location = new Point(3, 458);
            btnMainPage.Name = "btnMainPage";
            btnMainPage.Size = new Size(230, 62);
            btnMainPage.TabIndex = 5;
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
            btnAdd.ImageAlign = ContentAlignment.MiddleRight;
            btnAdd.Location = new Point(3, 85);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(230, 62);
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
            btnUpdate.Size = new Size(230, 62);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "Güncelle";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += button4_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnFilter);
            groupBox1.Controls.Add(btnList);
            groupBox1.Controls.Add(tbFilter);
            groupBox1.Controls.Add(luFilter);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(236, 258);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            // 
            // btnFilter
            // 
            btnFilter.BackColor = Color.LightSkyBlue;
            btnFilter.Dock = DockStyle.Bottom;
            btnFilter.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnFilter.ForeColor = Color.White;
            btnFilter.Location = new Point(3, 131);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(230, 62);
            btnFilter.TabIndex = 2;
            btnFilter.Text = "Ara";
            btnFilter.UseVisualStyleBackColor = false;
            btnFilter.Click += button1_Click;
            // 
            // btnList
            // 
            btnList.BackColor = Color.DarkGray;
            btnList.Dock = DockStyle.Bottom;
            btnList.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnList.ForeColor = Color.White;
            btnList.Location = new Point(3, 193);
            btnList.Name = "btnList";
            btnList.Size = new Size(230, 62);
            btnList.TabIndex = 8;
            btnList.Text = "Tümünü Listele";
            btnList.UseVisualStyleBackColor = false;
            btnList.Click += button5_Click;
            // 
            // tbFilter
            // 
            tbFilter.Dock = DockStyle.Top;
            tbFilter.Location = new Point(3, 51);
            tbFilter.Name = "tbFilter";
            tbFilter.Size = new Size(230, 27);
            tbFilter.TabIndex = 3;
            tbFilter.KeyDown += tbFilter_KeyDown;
            // 
            // luFilter
            // 
            luFilter.Dock = DockStyle.Top;
            luFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            luFilter.FormattingEnabled = true;
            luFilter.Items.AddRange(new object[] { "Departman Adı", "Şube Adı", "Şehir" });
            luFilter.Location = new Point(3, 23);
            luFilter.Name = "luFilter";
            luFilter.Size = new Size(230, 28);
            luFilter.TabIndex = 11;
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
            dataGridView1.Size = new Size(1601, 944);
            dataGridView1.TabIndex = 4;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(panel1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(dataGridView1);
            splitContainer1.Size = new Size(1841, 944);
            splitContainer1.SplitterDistance = 236;
            splitContainer1.TabIndex = 5;
            // 
            // Departmentt
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(1841, 944);
            Controls.Add(splitContainer1);
            Name = "Departmentt";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Departman İşlemleri";
            WindowState = FormWindowState.Maximized;
            Load += Department_Load;
            panel1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox tbFilter;
        private Button btnFilter;
        private DataGridView dataGridView1;
        private Button btnList;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnAdd;
        private Button btnMainPage;
        private SplitContainer splitContainer1;
        private ComboBox luFilter;
        private GroupBox groupBox2;
        private GroupBox groupBox1;
    }
}