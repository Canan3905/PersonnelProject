using ApiServices;
using Business.Concrete;
using DataAccess.Concrete.EntityFramework;
using Entities.DTOs;
using PersonnelTracking.ApiServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Personnel_Tracking_System
{
    public partial class Departmentt : Form
    {
        DepartmentApiService _departmentApiService = new DepartmentApiService();
        public Departmentt()
        {
            InitializeComponent();
        }
        private async void Department_Load(object sender, EventArgs e)
        {
            await LoadAllDepartments();
        }

        #region Fonsiyon LoadAllDepartments
        private async Task LoadAllDepartments()
        {
            var result = await _departmentApiService.GetAllAsync();
            dataGridView1.DataSource = result;

            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns["BranchId"].Visible = false;
                GridHeaderName();
            }
        }
        #endregion

        #region Kolon İsimlendirme
        private void GridHeaderName()
        {

            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font(dataGridView1.Font, FontStyle.Bold);
            dataGridView1.Columns["DepartmentId"].HeaderText = "Departman ID";
            dataGridView1.Columns["DepartmentId"].Visible = false;
            dataGridView1.Columns["DepartmentName"].HeaderText = "Departman Adı";
            dataGridView1.Columns["BranchName"].HeaderText = "Şube Adı";
            dataGridView1.Columns["City"].HeaderText = "Şehir";
        }
        #endregion

        #region Ekleme İşlemi
        private void button2_Click(object sender, EventArgs e)
        {
            SaveDepartment saveForm = new SaveDepartment();
            var result = saveForm.ShowDialog();
            if (result == DialogResult.OK)
            {
                _ = LoadAllDepartments();
            }
        }
        #endregion       

        #region TÜMÜNÜ LİSTELEME İŞLEMİ
        private async void button5_Click(object sender, EventArgs e)
        {
            await LoadAllDepartments();
            tbFilter.Text = "";
        }
        #endregion

        #region Filtre İle Arama  
        private async void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string selectedFilter = luFilter.Text;
                string filterValue = tbFilter.Text.Trim();

                var result = await _departmentApiService.GetFilteredAsync(selectedFilter, filterValue);
                dataGridView1.DataSource = result;
                GridHeaderName();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void luFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            tbFilter.Text = "";
            LoadAllDepartments();
        }
        private void tbFilter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnFilter.PerformClick(); // Arama butonunu tetikle
            }
        }

        #endregion

        #region SİLME İŞLEMİ
        private async void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.CurrentRow != null)
                {
                    int selectedDepartmentId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["DepartmentId"].Value);

                    // Kullanıcıya onay mesajı göster
                    DialogResult dialogResult = MessageBox.Show(
                        "Seçili departmanı silmek istediğinize emin misiniz?",
                        "Silme Onayı",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);


                    // Eğer kullanıcı 'Evet' derse sil
                    if (dialogResult == DialogResult.Yes)
                    {
                        var result = await _departmentApiService.DeleteAsync(selectedDepartmentId);

                        if (result.Message.Contains("bağlı") || result.Message.Contains("departman"))
                        {
                            MessageBox.Show(result.Message, "Silme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else if (result.Message.Contains("başarıyla"))
                        {
                            MessageBox.Show(result.Message, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            await LoadAllDepartments();
                        }
                        else
                        {
                            MessageBox.Show("Silme işlemi başarısız: " + result, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        //MessageBox.Show(result.Message);
                        //await LoadAllDepartments();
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
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["DepartmentId"].Value);

                SaveDepartment form = new SaveDepartment(id);
                var result = form.ShowDialog();

                if (result == DialogResult.OK)
                {
                    _ = LoadAllDepartments();
                }
            }
            else
            {
                MessageBox.Show("Lütfen bir Departman seçiniz.");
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
