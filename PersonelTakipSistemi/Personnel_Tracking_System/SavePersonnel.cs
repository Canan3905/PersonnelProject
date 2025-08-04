using ApiServices;
using Business.ValidationRules.FluentValidation;
using Entities.Concrete;
using Entities.DTOs;
using FluentValidation.Results;
using Microsoft.EntityFrameworkCore;
using PersonnelTracking.ApiServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Personnel_Tracking_System
{
    public partial class SavePersonnel : Form
    {
        private readonly PersonnelApiService _personnelApiService = new PersonnelApiService();
        private readonly PositionApiService _positionApiService = new PositionApiService();
        private readonly DepartmentApiService _departmentApiService = new DepartmentApiService();
        private readonly BranchApiService _branchApiService = new BranchApiService();
        private int? _personnelId = null;

        public SavePersonnel()
        {
            InitializeComponent();
            label12.Visible = false;
            dtTerminationDate.Visible = false;

            luBranch.SelectedIndexChanged += luBranch_SelectedIndexChanged;
            luDepartment.SelectedIndexChanged += luDepartment_SelectedIndexChanged;
        }

        public SavePersonnel(int id) : this()
        {
            _personnelId = id;
            dtTerminationDate.ValueChanged += dtTerminationDate_ValueChanged;

        }

        private async void AddPersonnel_Load(object sender, EventArgs e)
        {
            CenterPanel();
            await LoadBranches();
            await LoadDepartments();
            await LoadPositions();
            dtHireDate.Value = DateTime.Now.Date;
            dtTerminationDate.Value = DateTime.Now.Date;
            if (_personnelId > 0)
            {
                GetPersonnelData(Convert.ToInt32(_personnelId));
            }

        }
        private void SavePersonnel_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }
        private void CenterPanel()
        {
            int x = (this.ClientSize.Width - panel1.Width) / 2;
            int y = (this.ClientSize.Height - panel1.Height) / 2;
            panel1.Location = new Point(Math.Max(0, x), Math.Max(0, y));
        }

        public async void GetPersonnelData(int id)
        {
            var response = await _personnelApiService.GetByIdAsync(id);
            var personnel = response.Data;
            label12.Visible = true;
            dtTerminationDate.Visible = true;
            _personnelId = id;
            tbName.Text = personnel.PersonnelName;
            tbSurname.Text = personnel.PersonnelSurname;
            mtbIdentity.Text = personnel.IdentityNumber;
            dtBirthDate.Value = personnel.BirthDate;
            tbBirtPlace.Text = personnel.BirthPlace;
            tbAdress.Text = personnel.Address;
            mtbPhone.Text = personnel.PhoneNumber;
            luEducation.Text = personnel.Education;
            dtHireDate.Value = personnel.HireDate;

            if (personnel.TerminationDate != null)
            {
                dtTerminationDate.Value = (DateTime)personnel.TerminationDate;
                dtTerminationDate.Checked = true;
            }
            else
            {
                dtTerminationDate.Checked = false;
            }

            await LoadBranches(personnel.BranchId);
            await LoadDepartments(personnel.DepartmentId);
            await LoadPositions(personnel.PositionId);

            luBranch.SelectedValue = personnel.BranchId;
            luDepartment.SelectedValue = personnel.DepartmentId;
            luPosition.SelectedValue = personnel.PositionId;

        }

        public async Task LoadBranches(int selectedBranch = 0)
        {
            var branches = await _branchApiService.GetAllAsync();
            luBranch.DataSource = branches;
            luBranch.DisplayMember = "BranchName";
            luBranch.ValueMember = "BranchId";

            if (selectedBranch > 0)
                luBranch.SelectedValue = selectedBranch;
        }

        public async Task LoadDepartments(int selectedDepartment = 0)
        {
            var departments = await _departmentApiService.GetAllAsync();

            if (luBranch.SelectedValue != null && int.TryParse(luBranch.SelectedValue.ToString(), out int branchId))
            {
                luDepartment.DataSource = departments.Where(x => x.BranchId == branchId).ToList();
            }
            else
            {
                luDepartment.DataSource = departments;
            }

            luDepartment.DisplayMember = "DepartmentName";
            luDepartment.ValueMember = "DepartmentId";

            if (selectedDepartment > 0)
                luDepartment.SelectedValue = selectedDepartment;
        }

        public async Task LoadPositions(int selectedPosition = 0)
        {
            var positions = await _positionApiService.GetAllAsync();

            if (luDepartment.SelectedValue != null && int.TryParse(luDepartment.SelectedValue.ToString(), out int departmentId))
            {
                luPosition.DataSource = positions.Where(x => x.DepartmentId == departmentId).ToList();
            }
            else
            {
                luPosition.DataSource = positions;
            }

            luPosition.DisplayMember = "PositionName";
            luPosition.ValueMember = "PositionId";

            if (selectedPosition > 0)
                luPosition.SelectedValue = selectedPosition;
        }

        // Şube seçilince departmanları getir
        private async void luBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            await LoadDepartments();
        }

        // Departman seçilince pozisyonları getir
        private async void luDepartment_SelectedIndexChanged(object sender, EventArgs e)
        {
            await LoadPositions();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Combobox boş mu kontrolü
                if (luBranch.SelectedValue == null || luDepartment.SelectedValue == null || luPosition.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen şube, departman ve pozisyon seçiniz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tarih ve diğer veriler
                DateTime birthDate = dtBirthDate.Value;
                DateTime hireDate = dtHireDate.Value;
                DateTime? terminationDate = dtTerminationDate.Checked ? dtTerminationDate.Value : null;
                bool isActive = terminationDate == null;

                // Personel nesnesi oluştur
                Personnel personnel = new Personnel
                {
                    PersonnelId = _personnelId ?? 0,
                    PersonnelName = tbName.Text.Trim(),
                    PersonnelSurname = tbSurname.Text.Trim(),
                    IdentityNumber = mtbIdentity.Text.Trim(),
                    BirthDate = birthDate,
                    BirthPlace = tbBirtPlace.Text.Trim(),
                    Address = tbAdress.Text.Trim(),
                    PhoneNumber = mtbPhone.Text.Trim(),
                    Education = luEducation.Text.Trim(),
                    HireDate = hireDate,
                    TerminationDate = terminationDate,
                    BranchId = Convert.ToInt32(luBranch.SelectedValue),
                    DepartmentId = Convert.ToInt32(luDepartment.SelectedValue),
                    PositionId = Convert.ToInt32(luPosition.SelectedValue),
                };

                // VALIDATION
                PersonnelValidator validator = new PersonnelValidator();
                ValidationResult result = validator.Validate(personnel);

                if (!result.IsValid)
                {
                    string errorMessage = string.Join(Environment.NewLine, result.Errors.Select(e => "- " + e.ErrorMessage));
                    MessageBox.Show("Hatalar:\n" + errorMessage, "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // === >>> KAYIT DURUMUNA GÖRE KARAR VER (YENİ KAYIT vs. GÜNCELLEME)
                string resultMessage = "";

                if (_personnelId == null || _personnelId == 0)
                {
                    // Yeni kayıt
                    var response = await _personnelApiService.AddAsync(personnel);
                    resultMessage = response.Message;

                    MessageBox.Show(resultMessage, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    // Mevcut kaydı kontrol et
                    var existingResult = await _personnelApiService.GetByIdAsync(_personnelId.Value);
                    if (!existingResult.Success)
                    {
                        MessageBox.Show("Mevcut personel bilgisi alınamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    var existingPersonnel = existingResult.Data;

                    if (existingPersonnel.TerminationDate != null)
                    {
                        // Kullanıcı çıkış tarihini sildiyse = yeniden işe alım
                        personnel.PersonnelId = 0; // Yeni personel gibi ekle
                        var response = await _personnelApiService.NewAddAsync(personnel);

                        MessageBox.Show(response.Message, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        if (response.Success)
                        {
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                    }
                    else
                    {
                        // Normal güncelleme
                        var response = await _personnelApiService.UpdateAsync(personnel);
                        MessageBox.Show(response.Message, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        if (response.Success)
                        {
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                    }
                }


            }
            catch (DbUpdateException dbEx)
            {
                MessageBox.Show("Veritabanı güncelleme hatası: " + dbEx.InnerException?.Message ?? dbEx.Message, "DbUpdateException", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Genel hata: " + ex.Message + "\n\n" + ex.InnerException?.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtTerminationDate_ValueChanged(object sender, EventArgs e)
        {
            if (!dtTerminationDate.Checked)
            {
                dtHireDate.Value = DateTime.Today;
            }
        }
    }
}