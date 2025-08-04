namespace Personnel_Tracking_System
{
    partial class Brancch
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
            dataGridView1 = new DataGridView();
            splitContainer1 = new SplitContainer();
            panel1 = new Panel();
            groupBox2 = new GroupBox();
            btnList = new Button();
            btnDelete = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnMainPage = new Button();
            groupBox1 = new GroupBox();
            tbFilter = new TextBox();
            label2 = new Label();
            btnFilter = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            panel1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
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
            dataGridView1.Size = new Size(1600, 944);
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
            splitContainer1.SplitterDistance = 237;
            splitContainer1.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.Controls.Add(groupBox2);
            panel1.Controls.Add(groupBox1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(237, 944);
            panel1.TabIndex = 3;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnDelete);
            groupBox2.Controls.Add(btnAdd);
            groupBox2.Controls.Add(btnUpdate);
            groupBox2.Controls.Add(btnMainPage);
            groupBox2.Dock = DockStyle.Bottom;
            groupBox2.Location = new Point(0, 411);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(237, 533);
            groupBox2.TabIndex = 10;
            groupBox2.TabStop = false;
            // 
            // btnList
            // 
            btnList.BackColor = Color.DarkGray;
            btnList.Dock = DockStyle.Bottom;
            btnList.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnList.ForeColor = Color.White;
            btnList.Location = new Point(3, 195);
            btnList.Name = "btnList";
            btnList.Size = new Size(231, 62);
            btnList.TabIndex = 8;
            btnList.Text = "Tümünü Listele";
            btnList.UseVisualStyleBackColor = false;
            btnList.Click += btnList_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Dock = DockStyle.Top;
            btnDelete.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(3, 147);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(231, 61);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Sil";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Lime;
            btnAdd.Dock = DockStyle.Top;
            btnAdd.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(3, 85);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(231, 62);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Ekle";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(255, 128, 0);
            btnUpdate.Dock = DockStyle.Top;
            btnUpdate.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(3, 23);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(231, 62);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "Güncelle";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnMainPage
            // 
            btnMainPage.BackColor = Color.Blue;
            btnMainPage.Dock = DockStyle.Bottom;
            btnMainPage.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMainPage.ForeColor = Color.White;
            btnMainPage.Location = new Point(3, 471);
            btnMainPage.Name = "btnMainPage";
            btnMainPage.Size = new Size(231, 59);
            btnMainPage.TabIndex = 5;
            btnMainPage.Text = "ANA SAYFA";
            btnMainPage.UseVisualStyleBackColor = false;
            btnMainPage.Click += btnMainPage_Click_1;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(tbFilter);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnFilter);
            groupBox1.Controls.Add(btnList);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(237, 260);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            // 
            // tbFilter
            // 
            tbFilter.Dock = DockStyle.Top;
            tbFilter.Location = new Point(3, 58);
            tbFilter.Name = "tbFilter";
            tbFilter.Size = new Size(231, 27);
            tbFilter.TabIndex = 3;
            tbFilter.KeyDown += tbFilter_KeyDown;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Top;
            label2.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(3, 23);
            label2.Name = "label2";
            label2.Size = new Size(122, 35);
            label2.TabIndex = 1;
            label2.Text = "Şehir Adı";
            // 
            // btnFilter
            // 
            btnFilter.BackColor = Color.LightSkyBlue;
            btnFilter.Dock = DockStyle.Bottom;
            btnFilter.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnFilter.ForeColor = Color.White;
            btnFilter.Location = new Point(3, 134);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(231, 61);
            btnFilter.TabIndex = 2;
            btnFilter.Text = "Ara";
            btnFilter.UseVisualStyleBackColor = false;
            btnFilter.Click += btnFilter_Click_1;
            // 
            // Brancch
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(1841, 944);
            Controls.Add(splitContainer1);
            Name = "Brancch";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Şube İşlemleri";
            WindowState = FormWindowState.Maximized;
            Load += Brancch_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private DataGridView dataGridView1;
        private SplitContainer splitContainer1;
        private Panel panel1;
        private Button btnMainPage;
        private Button btnList;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnAdd;
        private TextBox tbFilter;
        private Button btnFilter;
        private Label label2;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
    }
}