using Entities.Concrete;
using PersonnelTracking.ApiServices;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Personnel_Tracking_System
{
    public partial class Brancch : Form
    {
        BranchApiService _branchApiService = new BranchApiService();

        public Brancch()
        {
            InitializeComponent();
        }

        private async void Brancch_Load(object sender, EventArgs e)
        {
            await LoadAllBranches();
        }

        #region Fonksiyon LoadAllBranches
        private async Task LoadAllBranches()
        {
            var result = await _branchApiService.GetAllAsync();
            dataGridView1.DataSource = result;

            tbFilter.Text = "";

            if (dataGridView1.Columns.Count > 0)
            {
                GridHeaderName();
            }
        }
        #endregion

        #region Kolon İsimlendirme
        private void GridHeaderName()
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
            dataGridView1.Columns["BranchId"].HeaderText = "Şube ID";
            dataGridView1.Columns["BranchId"].Visible = false;
            dataGridView1.Columns["BranchName"].HeaderText = "Şube Adı";
            dataGridView1.Columns["City"].HeaderText = "Şehir";
        }
        #endregion

        #region Tümünü Listele
        private async void btnList_Click(object sender, EventArgs e)
        {
            await LoadAllBranches();
            tbFilter.Text = "";
        }
        #endregion

        #region Filte ile Arama Yapma
        private async void btnFilter_Click_1(object sender, EventArgs e)
        {
            string city = tbFilter.Text.Trim();

            if (!string.IsNullOrEmpty(city))
            {
                var result = await _branchApiService.GetByCityAsync(city);
                if (result.Count > 0)
                {
                    dataGridView1.DataSource = result;
                    GridHeaderName();
                }
                else
                {
                    MessageBox.Show("Şube bulunamadı.");
                }
            }
            else
            {
                MessageBox.Show("Lütfen bir şehir adı yazınız.");
            }
        }
        private void tbFilter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnFilter.PerformClick(); // Arama butonunu tetikle
            }
        }
        #endregion

        #region Ekleme İşlemi
        private void btnAdd_Click(object sender, EventArgs e)
        {
            SaveBranch saveForm = new SaveBranch();
            var result = saveForm.ShowDialog();
            if (result == DialogResult.OK)
            {
                _ = LoadAllBranches();
            }
        }
        #endregion

        #region Güncelleme İşlemi
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int branchId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["BranchId"].Value);
                string branchName = dataGridView1.CurrentRow.Cells["BranchName"].Value.ToString();
                string city = dataGridView1.CurrentRow.Cells["City"].Value.ToString();

                SaveBranch form = new SaveBranch(branchId, branchName, city);
                var result = form.ShowDialog();

                if (result == DialogResult.OK)
                {
                    _ = LoadAllBranches();
                }
            }
            else
            {
                MessageBox.Show("Lütfen bir şube seçiniz.");
            }
        }
        #endregion

        #region Silme işlemi 
        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int selectedBranchId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["BranchId"].Value);

                DialogResult confirmResult = MessageBox.Show(
                    "Seçilen şubeyi silmek istediğinizden emin misiniz?",
                    "Silme Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirmResult == DialogResult.Yes)
                {
                    string result = await _branchApiService.DeleteAsync(selectedBranchId);

                    if (result.Contains("bağlı") || result.Contains("departman"))
                    {
                        MessageBox.Show(result, "Silme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else if (result.Contains("başarıyla"))
                    {
                        MessageBox.Show(result, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadAllBranches();
                    }
                    else
                    {
                        MessageBox.Show("Silme işlemi başarısız: " + result, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Lütfen silmek için bir satır seçin.");
            }
        }


        #endregion

        #region Ana Sayfa 
        private void btnMainPage_Click_1(object sender, EventArgs e)
        {
            Start start = new Start();
            start.Show();
            this.Hide();
        }

        #endregion

       
    }
}
