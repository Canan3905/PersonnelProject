using Core.Utilities.Results;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;
using Entities.Concrete;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Rules.BusinessRules
{
    public class DepartmentBusinessRules
    {
        private readonly IDepartmentDal _departmentDal;

        public DepartmentBusinessRules(IDepartmentDal departmentDal)
        {
            _departmentDal = departmentDal;
        }

        public static IResult Run(params IResult[] rules)
        {
            foreach (var rule in rules)
            {
                if (!rule.Success)
                    return rule;
            }
            return null;
        }

        public IResult CheckIfDepartmentNameExistsInSameBranch(string departmentName, int branchId, int? updatingId = null)
        {
            var departments = _departmentDal.GetAll();

            var exists = departments.Any(d =>
                d.DepartmentName.ToLower() == departmentName.ToLower() &&
                d.BranchId == branchId &&
                (!updatingId.HasValue || d.DepartmentId != updatingId));

            if (exists)
                return new ErrorResult("Bu şube içinde bu isimde bir departman zaten mevcut.");

            return new SuccessResult();
        }

        public IResult CheckIfDepartmentChanged(Department updatedDepartment)
        {
            var existingDepartment = _departmentDal.Get(x => x.DepartmentId == updatedDepartment.DepartmentId);

            if (existingDepartment == null)
                return new ErrorResult("Güncellenecek departman bulunamadı.");

            // Hiçbir alan değişmemişse:
            if (existingDepartment.DepartmentName.ToLower() == updatedDepartment.DepartmentName.ToLower()
                && existingDepartment.BranchId == updatedDepartment.BranchId) // diğer alanlar varsa onları da ekle
            {
                return new ErrorResult("Hiçbir değişiklik yapılmadı.");
            }

            return new SuccessResult();
        }

    }
}
