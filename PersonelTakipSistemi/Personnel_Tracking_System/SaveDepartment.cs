using ApiServices;
using Business.Concrete;
using Business.ValidationRules.FluentValidation;
using DataAccess.Concrete.EntityFramework;
using Entities.Concrete;
using Entities.DTOs;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Data.SqlClient;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace Personnel_Tracking_System
{
    public partial class SaveDepartment : Form
    {
        private readonly DepartmentApiService _departmentApiService = new DepartmentApiService();
        private readonly BranchApiService _branchApiService = new BranchApiService();
        private int? _departmentId;

        public SaveDepartment()
        {
            InitializeComponent();
        }

        public SaveDepartment(int id)
        {
            InitializeComponent();
            _departmentId = id;
        }
        private void AddDepartment_Load(object sender, EventArgs e)
        {
            CenterPanel();
            LoadBranches();
            if (_departmentId > 0)
            {
                GetDepartmentData(Convert.ToInt32(_departmentId));
            }
        }
        private void SaveDepartment_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }
        private void CenterPanel()
        {
            int x = (this.ClientSize.Width - panel1.Width) / 2;
            int y = (this.ClientSize.Height - panel1.Height) / 2;
            panel1.Location = new Point(Math.Max(0, x), Math.Max(0, y));
        }

        private async void GetDepartmentData(int id)
        {
            var departments = await _departmentApiService.GetByIdAsync(id);
            var department = departments.Data;

            tbDepartment.Text = department.DepartmentName;
            LoadBranches(department.BranchId);
        }

        private async void LoadBranches(int selectedBranch = 0)
        {

            var branches = await _branchApiService.GetAllAsync();
            luBranch.DataSource = branches;
            luBranch.DisplayMember = "BranchName";
            luBranch.ValueMember = "BranchId";
            if (selectedBranch > 0)
            {
                luBranch.SelectedValue = Convert.ToInt32(selectedBranch);
            }
        }

        #region ComboBoxItem
        public class ComboBoxItem
        {
            public string Text { get; set; }
            public int Value { get; set; }

            public ComboBoxItem(string text, int value)
            {
                Text = text;
                Value = value;
            }

            public override string ToString()
            {
                return Text;
            }
        }
        #endregion


        private async void btnSave_Click(object sender, EventArgs e)
        {
            Department department = new Department
            {
                DepartmentId = Convert.ToInt32(_departmentId),
                DepartmentName = tbDepartment.Text.Trim(),
                BranchId = Convert.ToInt32(luBranch.SelectedValue),
            };
            DepartmentValidator validator = new DepartmentValidator();
            ValidationResult results = validator.Validate(department);

            if (!results.IsValid)
            {
                StringBuilder errorMessages = new StringBuilder();
                foreach (var error in results.Errors)
                {
                    errorMessages.AppendLine(error.ErrorMessage);
                }

                MessageBox.Show(errorMessages.ToString(), "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (_departmentId > 0)
                {
                    var x = await _departmentApiService.UpdateAsync(department);
                    if (x.Success == true)
                    {
                        MessageBox.Show(x.Message);
                        this.DialogResult = DialogResult.OK; // Önemli!
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(x.Message);
                    }
                }
                else
                {
                    var x = await _departmentApiService.AddAsync(department);
                    if (x.Success == true)
                    {
                        MessageBox.Show(x.Message);
                        this.DialogResult = DialogResult.OK; // Önemli!
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(x.Message);
                    }
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
    }
}
