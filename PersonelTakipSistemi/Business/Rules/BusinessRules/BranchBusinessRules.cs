using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Rules.BusinessRules
{
    public class BranchBusinessRules
    {
        private readonly IBranchDal _branchDal;

        public BranchBusinessRules(IBranchDal branchDal)
        {
            _branchDal = branchDal;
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

        // Aynı isimde şube var mı kontrolü
        public IResult CheckIfBranchNameExists(Branch branch)
        {
            var branches = _branchDal.Get(x => x.BranchName.ToLower() == branch.BranchName.ToLower() && x.BranchId != branch.BranchId);
            if (branches != null)
                return new ErrorResult("Bu isimde bir şube zaten mevcut.");
            return new SuccessResult();
        }

        public IResult CheckIfBranchChanged(Branch updatedBranch)
        {
            var existingBranch = _branchDal.Get(x => x.BranchId == updatedBranch.BranchId);

            if (existingBranch == null)
                return new ErrorResult("Güncellenecek şube bulunamadı.");

            // Hiçbir alan değişmemişse:
            if (existingBranch.BranchName.ToLower() == updatedBranch.BranchName.ToLower()
                && existingBranch.City.ToLower() == updatedBranch.City.ToLower()) // diğer alanlar varsa onları da ekle
            {
                return new ErrorResult("Hiçbir değişiklik yapılmadı.");
            }

            return new SuccessResult();
        }

    }
}
