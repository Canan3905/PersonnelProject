using ApiServices;
using Business.Constants;
using Business.ValidationRules.FluentValidation;
using Entities.Concrete;
using FluentValidation.Results;
using PersonnelTracking.ApiServices;
using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Personnel_Tracking_System
{
    public partial class SaveBranch : Form
    {
        private readonly BranchApiService _branchApiService = new BranchApiService();
        private int? _branchId;
        private bool _isUpdateMode = false;

        public SaveBranch()
        {
            InitializeComponent();
        }

        public SaveBranch(int id, string branchName, string city)
        {
            InitializeComponent();
            _isUpdateMode = true;
            _branchId = id;
            tbBranchName.Text = branchName;
            tbCity.Text = city;
        }
        private void SaveBranch_Load(object sender, EventArgs e)
        {
            CenterPanel();
        }
        private void SaveBranch_Resize_1(object sender, EventArgs e)
        {
            CenterPanel();
        }

        private void CenterPanel()
        {
            int x = (this.ClientSize.Width - panel1.Width) / 2;
            int y = (this.ClientSize.Height - panel1.Height) / 2;
            panel1.Location = new Point(Math.Max(0, x), Math.Max(0, y));
        }
        

        private async void btnSave_Click(object sender, EventArgs e)
        {
            Branch branch = new Branch
            {
                BranchName = tbBranchName.Text.Trim(),
                City = tbCity.Text.Trim(),
                BranchId = _branchId ?? 0
            };

            BranchValidator validator = new BranchValidator();
            ValidationResult results = validator.Validate(branch);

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

            string result;

            if (_isUpdateMode)
            {
                result = await _branchApiService.UpdateAsync(branch);

                if (result == Messages.BranchUpdated)
                {
                    MessageBox.Show(result);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(result);
                }
            }
            else
            {
                result = await _branchApiService.AddAsync(branch);
                if (result.Contains("eklendi", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(result);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(result);
                }
            }
        }

        
    }
}
