using Entities.DTOs;
using PersonnelTracking.ApiServices;
using System;
using System.Linq;
using System.Windows.Forms;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ApiServices;

namespace Personnel_Tracking_System
{
    public partial class Positionn : Form
    {
        PositionApiService _positionApiService = new PositionApiService();
        public Positionn()
        {
            InitializeComponent();
        }
        private async void Positionn_Load(object sender, EventArgs e)
        {
            await LoadAllPositions();
        }

        #region Fonsiyon LoadAllPositions
        private async Task LoadAllPositions()
        {
            var result = await _positionApiService.GetAllAsync();
            dataGridView1.DataSource = result;

            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns["DepartmentId"].Visible = false;
                GridHeaderName();
            }
            else
            {
                MessageBox.Show("Pozisyonlar yüklenemedi.");
            }
        }
        #endregion

        #region Kolon İsimlendirme
        private void GridHeaderName()
        {
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
            dataGridView1.Columns["PositionId"].HeaderText = "Pozisyon ID";
            dataGridView1.Columns["PositionId"].Visible = false;
            dataGridView1.Columns["PositionName"].HeaderText = "Pozisyon Adı";
            dataGridView1.Columns["DepartmentName"].HeaderText = "Departman Adı";
            dataGridView1.Columns["BranchName"].HeaderText = "Şube Adı";
        }
        #endregion

        #region Ekleme İşlemi
        private void button2_Click(object sender, EventArgs e)
        {
            SavePosition saveForm = new SavePosition();
            var result = saveForm.ShowDialog();
            if (result == DialogResult.OK)
            {
                _ = LoadAllPositions();
            }
        }
        #endregion

        #region TÜMÜNÜ LİSTELEME İŞLEMİ
        private async void button5_Click(object sender, EventArgs e)
        {
            await LoadAllPositions();
            tbFilter.Text = "";
        }
        #endregion

        #region Filtre İle Arama  
        private async void button1_Click(object sender, EventArgs e)
        {
            try
            {
                try
                {
                    string selectedFilter = luFilter.Text;
                    string filterValue = tbFilter.Text.Trim();

                    var result = await _positionApiService.GetFilteredAsync(selectedFilter, filterValue);
                    dataGridView1.DataSource = result;
                    GridHeaderName();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        private void luFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            tbFilter.Text = "";
            LoadAllPositions();
        }
        private void tbFilter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnFilter.PerformClick(); // Arama butonunu tetikle
            }
        }

        #endregion

        #region Silme İşlemi
        private async void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    int selectedPositionId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PositionId"].Value);

                    // Kullanıcıya onay mesajı göster
                    DialogResult dialogResult = MessageBox.Show(
                        "Seçili pozisyonu silmek istediğinize emin misiniz?",
                        "Silme Onayı",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    // Eğer kullanıcı 'Evet' derse sil
                    if (dialogResult == DialogResult.Yes)
                    {
                        var result = await _positionApiService.DeleteAsync(selectedPositionId);
                        if (result.Message.Contains("bağlı") || result.Message.Contains("departman"))
                        {
                            MessageBox.Show(result.Message, "Silme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else if (result.Message.Contains("başarıyla"))
                        {
                            MessageBox.Show(result.Message, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            await LoadAllPositions();
                        }
                        else
                        {
                            MessageBox.Show("Silme işlemi başarısız: " + result, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Silme işlemi iptal edildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                else
                {
                    MessageBox.Show("Lütfen silmek için bir satır seçin.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        #endregion

        #region GÜNCELLEME İŞLEMİ
        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PositionId"].Value);

                    SavePosition form = new SavePosition(id);
                    var result = form.ShowDialog();

                    if (result == DialogResult.OK)
                    {
                        _ = LoadAllPositions();
                    }
                }
                else
                {
                    MessageBox.Show("Lütfen bir seçim yapınız.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        #endregion

        #region Ana Sayfa
        private void button6_Click(object sender, EventArgs e)
        {
            Start start = new Start();
            start.Show();
            this.Hide();
        }
        #endregion



       
    }
}
