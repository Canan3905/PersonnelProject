using Business.Abstract;
using Business.Constants;
using Business.Rules.BusinessRules;
using Business.ValidationRules.FluentValidation;
using Core.Aspects.Autofac.Validation;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete;
using FluentValidation;
using System;
using System.Collections.Generic;

namespace Business.Concrete
{
    public class BranchManager : IBranchService
    {
        private readonly IBranchDal _branchDal;
        private readonly BranchBusinessRules _branchBusinessRules;

        public BranchManager(IBranchDal branchDal)
        {
            _branchDal = branchDal;
            _branchBusinessRules = new BranchBusinessRules(branchDal);
        }


        [ValidationAspect(typeof(BranchValidator))]
        public IResult Add(Branch branch)
        {
            var result = BranchBusinessRules.Run(_branchBusinessRules.CheckIfBranchNameExists(branch));

            if (result != null)
                return result;

            _branchDal.Add(branch);
            return new SuccessResult(Messages.BranchAdded);
        }

        [ValidationAspect(typeof(BranchValidator))]
        public IResult Update(Branch branch)
        {
            var result = BranchBusinessRules.Run(_branchBusinessRules.CheckIfBranchNameExists(branch));
            var x = BranchBusinessRules.Run(_branchBusinessRules.CheckIfBranchChanged(branch));

            if (result != null)
                return result;
            if (x != null)
                return x;

            _branchDal.Update(branch);
            return new SuccessResult(Messages.BranchUpdated);
        }

        public IResult DeleteById(int branchId)
        {

            _branchDal.DeleteById(branchId);
            return new SuccessResult("Şube başarıyla silindi.");
        }

        public IDataResult<List<Branch>> GetDetailByName(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
                return new ErrorDataResult<List<Branch>>("Şehir bilgisi boş olamaz.");

            var result = _branchDal.GetBranchDetail(b =>
                b.City != null &&
                b.City.Trim().ToLower().Contains(city.Trim().ToLower()));

            if (result == null || result.Count == 0)
            {
                return new ErrorDataResult<List<Branch>>("Şube bulunamadı.");
            }

            return new SuccessDataResult<List<Branch>>(result);
        }


        public IDataResult<List<Branch>> GetAll()
        {
            if (DateTime.Now.Hour == 1)
            {
                return new ErrorDataResult<List<Branch>>(Messages.MaintenanceTime);
            }

            return new SuccessDataResult<List<Branch>>(_branchDal.GetAll(), Messages.BranchListed);
        }

        public IDataResult<Branch> GetById(int branchId)
        {
            return new SuccessDataResult<Branch>(_branchDal.Get(p => p.BranchId == branchId));
        }


    }
}
