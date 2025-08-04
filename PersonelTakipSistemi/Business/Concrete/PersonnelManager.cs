using Business.Abstract;
using Business.Constants;
using Business.Rules.BusinessRules;
using Business.ValidationRules.FluentValidation;
using Core.Aspects.Autofac.Validation;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Business.Concrete
{
    public class PersonnelManager : IPersonnelService
    {
        private readonly IPersonnelDal _personnelDal;
        private readonly PersonnelBusinessRules _personnelBusinessRules;

        public PersonnelManager(IPersonnelDal personnelDal)
        {
            _personnelDal = personnelDal;
            _personnelBusinessRules = new PersonnelBusinessRules(personnelDal);
        }

        [ValidationAspect(typeof(PersonnelValidator))]
        public IResult Add(Personnel personnel)
        {
            var businessRuleResult = RunBusinessRules(personnel);
            if (businessRuleResult != null)
                return businessRuleResult;

            _personnelDal.Add(personnel);
            return new SuccessResult(Messages.PersonnelAdded);
        }
        [ValidationAspect(typeof(PersonnelValidator))]
        public IResult NewAdd(Personnel personnel)
        {
            var rehireCheck = _personnelBusinessRules.CheckIfRehireDateAfterTerminationDate(personnel);
            if (!rehireCheck.Result.Success)
                return rehireCheck.Result;

            _personnelDal.NewAdd(personnel);
            return new SuccessResult(Messages.PersonnelAdded);
        }

        [ValidationAspect(typeof(PersonnelValidator))]
        public IResult Update(Personnel personnel)
        {
            var businessRuleResult = RunBusinessRules(personnel);
            if (businessRuleResult != null)
                return businessRuleResult;

            _personnelDal.Update(personnel);
            return new SuccessResult(Messages.PersonnelUpdated);
        }

        public IDataResult<List<Personnel>> GetAll()
        {
            if (DateTime.Now.Hour == 1)
                return new ErrorDataResult<List<Personnel>>(Messages.MaintenanceTime);

            return new SuccessDataResult<List<Personnel>>(_personnelDal.GetAll(), Messages.PersonnelListed);
        }

        public IDataResult<List<PersonnelDetailDto>> GetAllDetail()
        {
            if (DateTime.Now.Hour == 1)
                return new ErrorDataResult<List<PersonnelDetailDto>>(Messages.MaintenanceTime);

            return new SuccessDataResult<List<PersonnelDetailDto>>(_personnelDal.GetPersonnelDetail(), Messages.PersonnelListed);
        }

        public IDataResult<Personnel> GetById(int personnelId)
        {
            var personnel = _personnelDal.Get(p => p.PersonnelId == personnelId);
            return new SuccessDataResult<Personnel>(personnel);
        }

        public IDataResult<List<PersonnelDetailDto>> GetDetail(int? branchId, int? departmentId, int? positionId)
        {
            Expression<Func<PersonnelDetailDto, bool>> filter = p =>
                (!branchId.HasValue || p.BranchId == branchId.Value) &&
                (!departmentId.HasValue || p.DepartmentId == departmentId.Value) &&
                (!positionId.HasValue || p.PositionId == positionId.Value);

            var data = _personnelDal.GetPersonnelDetail(filter);

            if (data == null || data.Count == 0)
                return new ErrorDataResult<List<PersonnelDetailDto>>(Messages.NoDataFound);

            return new SuccessDataResult<List<PersonnelDetailDto>>(data, Messages.PersonnelListed);
        }

        private IResult? RunBusinessRules(Personnel personnel)
        {
            var identityCheck = _personnelBusinessRules.CheckIfIdentityNumberExists(personnel);
            if (!identityCheck.Result.Success)
                return identityCheck.Result;

            var hireDateCheck = _personnelBusinessRules.CheckIfHireDateIsValid(personnel.HireDate);
            if (!hireDateCheck.Success)
                return hireDateCheck;

            var birthDateCheck = _personnelBusinessRules.CheckIfBirthDateIsValid(personnel.BirthDate);
            if (!birthDateCheck.Success)
                return birthDateCheck;

            var terminationDateCheck = _personnelBusinessRules.CheckIfTerminationDateIsValid(
                personnel.HireDate, personnel.TerminationDate);
            if (!terminationDateCheck.Success)
                return terminationDateCheck;

            return null;
        }

        public IDataResult<List<PersonnelDetailDto>> GetFilteredPersonnel(string selectedFilter, string filterValue, bool? isActive)
        {
            var data = _personnelDal.GetPersonnelDetail();

            if (!string.IsNullOrWhiteSpace(filterValue) && !string.IsNullOrWhiteSpace(selectedFilter))
            {
                filterValue = filterValue.Trim().ToLower();

                switch (selectedFilter)
                {
                    case "Personel Adı":
                        data = data.Where(x => x.PersonnelName.ToLower().Contains(filterValue)).ToList();
                        break;
                    case "Personel Soyadı":
                        data = data.Where(x => x.PersonnelSurname.ToLower().Contains(filterValue)).ToList();
                        break;
                    case "T.C Kimlik No":
                        data = data.Where(x => x.IdentityNumber.Contains(filterValue)).ToList();
                        break;
                    case "Departman Adı":
                        data = data.Where(x => x.DepartmentName.ToLower().Contains(filterValue)).ToList();
                        break;
                    case "Pozisyon Adı":
                        data = data.Where(x => x.PositionName.ToLower().Contains(filterValue)).ToList();
                        break;
                    case "Şube Adı":
                        data = data.Where(x => x.BranchName.ToLower().Contains(filterValue)).ToList();
                        break;
                }
            }

            if (isActive.HasValue)
            {
                data = data.Where(x => x.IsActive == isActive).ToList();
            }

            return new SuccessDataResult<List<PersonnelDetailDto>>(data);
        }
        //public IDataResult<List<PersonnelDetailDto>> GetFilteredPersonnel(PersonnelRequestDto requestDto)
        //{
        //    Expression<Func<Personnel, bool>>? filter = x => x.PersonnelId != null;
        //    if (requestDto.BranchId > 0)
        //    {
        //        var param = Expression.Parameter(typeof(Personnel), "x");
        //        var body = Expression.AndAlso(Expression.Invoke(filter, param), Expression.Invoke(requestDto.BranchId, param));
        //        filter = Expression.Lambda<Func<Personnel, bool>>(body, param);
        //    }


        //    var data = _personnelDal.GetPersonnelDetail(filter);

        //    //if (!string.IsNullOrWhiteSpace(filterValue) && !string.IsNullOrWhiteSpace(selectedFilter))
        //    //{
        //    //    filterValue = filterValue.Trim().ToLower();

        //    //    switch (selectedFilter)
        //    //    {
        //    //        case "Personel Adı":
        //    //            data = data.Where(x => x.PersonnelName.ToLower().Contains(filterValue)).ToList();
        //    //            break;
        //    //        case "Personel Soyadı":
        //    //            data = data.Where(x => x.PersonnelSurname.ToLower().Contains(filterValue)).ToList();
        //    //            break;
        //    //        case "T.C Kimlik No":
        //    //            data = data.Where(x => x.IdentityNumber.Contains(filterValue)).ToList();
        //    //            break;
        //    //        case "Departman Adı":
        //    //            data = data.Where(x => x.DepartmentName.ToLower().Contains(filterValue)).ToList();
        //    //            break;
        //    //        case "Pozisyon Adı":
        //    //            data = data.Where(x => x.PositionName.ToLower().Contains(filterValue)).ToList();
        //    //            break;
        //    //        case "Şube Adı":
        //    //            data = data.Where(x => x.BranchName.ToLower().Contains(filterValue)).ToList();
        //    //            break;
        //    //    }
        //    //}

        //    //if (isActive.HasValue)
        //    //{
        //    //    data = data.Where(x => x.IsActive == isActive).ToList();
        //    //}

        //    return new SuccessDataResult<List<PersonnelDetailDto>>(data);
        //}

    }
    //public class PersonnelRequestDto
    //{
    //    public int? BranchId { get; set; }
    //    public int? PositionId { get; set; }
    //}
}
