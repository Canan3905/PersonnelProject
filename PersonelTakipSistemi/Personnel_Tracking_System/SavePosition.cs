using ApiServices;
using Business.Concrete;
using Business.ValidationRules.FluentValidation;
using Core.Utilities.Results;
using DataAccess.Concrete.EntityFramework;
using Entities.Concrete;
using Entities.DTOs;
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
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace Personnel_Tracking_System
{
    public partial class SavePosition : Form
    {
        private readonly PositionApiService _positionApiService = new PositionApiService();
        private readonly DepartmentApiService _departmentApiService = new DepartmentApiService();
        private readonly BranchApiService _branchApiService = new BranchApiService();
        private int? _positionId;


        public SavePosition()
        {
            InitializeComponent();
        }

        public SavePosition(int id)
        {
            InitializeComponent();
            _positionId = id;
        }
        private async void AddPosition_Load(object sender, EventArgs e)
        {
            CenterPanel();
            await LoadDepartments();
            await LoadBranches();

            if (_positionId > 0)
            {
                GetPositionData(Convert.ToInt32(_positionId));
            }
        }
        private void SavePosition_Resize(object sender, EventArgs e)
        {
            CenterPanel();
        }

        private void CenterPanel()
        {
            int x = (this.ClientSize.Width - panel1.Width) / 2;
            int y = (this.ClientSize.Height - panel1.Height) / 2;
            panel1.Location = new Point(Math.Max(0, x), Math.Max(0, y));
        }

        private async void GetPositionData(int id)
        {
            var response = await _positionApiService.GetByIdAsync(id);
            var position = response.Data;
            var departments = await _departmentApiService.GetAllAsync();

            tbPositionName.Text = position.PositionName;

            if (position != null)
            {
                if (position.DepartmentId > 0)
                {
                    var department = departments.FirstOrDefault(d => d.DepartmentId == position.DepartmentId);
                    if (department != null)
                    {
                        luBranchName.SelectedValue = department.BranchId;
                        luDepartmentName.SelectedValue = department.DepartmentId;
                    }
                }
            }

        }

        public async Task LoadDepartments(int selectedDepartment = 0)
        {
            var departments = await _departmentApiService.GetAllAsync();

            if (luBranchName.SelectedValue != null && int.TryParse(luBranchName.SelectedValue.ToString(), out int branchId))
            {
                luDepartmentName.DataSource = departments.Where(x => x.BranchId == branchId).ToList();
            }
            else
            {
                luDepartmentName.DataSource = departments;
            }

            luDepartmentName.DisplayMember = "DepartmentName";
            luDepartmentName.ValueMember = "DepartmentId";

            if (selectedDepartment > 0)
            {
                luDepartmentName.SelectedValue = selectedDepartment;
            }
        }
        public async Task LoadBranches(int selectedBranch = 0)
        {
            var branches = await _branchApiService.GetAllAsync();
            luBranchName.DataSource = branches;
            luBranchName.DisplayMember = "BranchName";
            luBranchName.ValueMember = "BranchId";

            if (selectedBranch > 0)
            {
                luBranchName.SelectedValue = selectedBranch;
            }
        }

        private async void luBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            var departments = await _departmentApiService.GetAllAsync();

            if (luBranchName.SelectedValue != null && int.TryParse(luBranchName.SelectedValue.ToString(), out int branchId))
            {
                luDepartmentName.DataSource = departments.Where(x => x.BranchId == branchId).ToList();
                luDepartmentName.DisplayMember = "DepartmentName";
                luDepartmentName.ValueMember = "DepartmentId";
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


        private async void button1_Click(object sender, EventArgs e)
        {
            Position position = new Position
            {
                PositionId = Convert.ToInt32(_positionId),
                PositionName = tbPositionName.Text.Trim(),
                DepartmentId = Convert.ToInt32(luDepartmentName.SelectedValue),
            };

            #region kurallar kontrolu
            PositionValidator validator = new PositionValidator();
            ValidationResult results = validator.Validate(position);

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
            #endregion

            try
            {
                if (_positionId > 0)
                {
                    var x = await _positionApiService.UpdateAsync(position);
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
                    var x = await _positionApiService.AddAsync(position);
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
