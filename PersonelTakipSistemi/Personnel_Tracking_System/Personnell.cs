using ApiServices;
using Business.Concrete;
using Core.Utilities.Results;
using DataAccess.Concrete.EntityFramework;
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
    public partial class Personnell : Form
    {
        PersonnelApiService _personnelApiService = new PersonnelApiService();
        public Personnell()
        {
            InitializeComponent();
        }
        private async void Personnel_Load(object sender, EventArgs e)
        {
            await LoadAllPersonnels();
            rbAll.Checked = true;

        }

        #region Fonsiyon LoadAllPersonnels
        private async Task LoadAllPersonnels()
        {
            var result = await _personnelApiService.GetAllAsync();
            dataGridView1.DataSource = result;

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
            dataGridView1.Columns["PersonnelId"].HeaderText = "Personel ID";
            dataGridView1.Columns["PersonnelName"].HeaderText = "Personel Adı";
            dataGridView1.Columns["PersonnelSurname"].HeaderText = "Personel Soyadı";
            dataGridView1.Columns["BranchName"].HeaderText = "Şube Adı";
            dataGridView1.Columns["BranchId"].Visible = false;
            dataGridView1.Columns["DepartmentId"].Visible = false;
            dataGridView1.Columns["PositionId"].Visible = false;
            dataGridView1.Columns["DepartmentName"].HeaderText = "Departman Adı";
            dataGridView1.Columns["PositionName"].HeaderText = "Pozisyon Adı";
            dataGridView1.Columns["IdentityNumber"].HeaderText = "T.C Kimlik No";
            dataGridView1.Columns["IdentityNumber"].Visible = false;
            dataGridView1.Columns["BirthDate"].HeaderText = "Doğum Tarihi";
            dataGridView1.Columns["BirthDate"].Visible = false;
            dataGridView1.Columns["Address"].HeaderText = "Adresi";
            dataGridView1.Columns["Address"].Visible = false;
            dataGridView1.Columns["BirthPlace"].HeaderText = "Doğum Yeri";
            dataGridView1.Columns["BirthPlace"].Visible = false;
            dataGridView1.Columns["PhoneNumber"].HeaderText = "Telefon No";
            dataGridView1.Columns["PhoneNumber"].Visible = false;
            dataGridView1.Columns["Education"].HeaderText = "Eğitim Durumu";
            dataGridView1.Columns["Education"].Visible = false;
            dataGridView1.Columns["HireDate"].HeaderText = "Başlangıç Tarihi";
            dataGridView1.Columns["TerminationDate"].HeaderText = "Çıkış Tarihi";
            dataGridView1.Columns["IsActive"].HeaderText = "Çalışma Durumu";
        }
        #endregion

        #region Ekleme İşlemi
        private void button2_Click(object sender, EventArgs e)
        {
            SavePersonnel saveForm = new SavePersonnel();
            var result = saveForm.ShowDialog();
            if (result == DialogResult.OK)
            {
                _ = LoadAllPersonnels();
            }
        }
        #endregion

        #region TÜMÜNÜ LİSTELEME İŞLEMİ
        private async void button5_Click(object sender, EventArgs e)
        {
            await LoadAllPersonnels();
            tbFilter.Text = "";
        }
        #endregion

        #region Filtreleme İşlemi 

        private async void btnFilter_Click(object sender, EventArgs e)
        {
            string selectedFilter = luFilter.Text;
            string filterValue = tbFilter.Text.Trim();
            bool? isActive = null;

            if (rbActive.Checked)
                isActive = true;
            else if (rbPasif.Checked)
                isActive = false;

            var result = await _personnelApiService.GetFilteredAsync(selectedFilter, filterValue, isActive);
            dataGridView1.DataSource = result;
            GridHeaderName();
        }

        private void luFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            tbFilter.Text = "";
            LoadAllPersonnels();
        }
        private void tbFilter_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnFilter.PerformClick();
            }
        }
        #endregion

        #region Güncelleme İşlemi
        private async void button4_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["PersonnelId"].Value);
                SavePersonnel form = new SavePersonnel(id);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    // lısteyi yenile
                    button5_Click(null, null);
                }
            }
            else
            {
                MessageBox.Show("Lütfen bir personel seçiniz.");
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


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

