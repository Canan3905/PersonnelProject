using Business.Abstract;
using Business.Constants;
using Business.Rules.BusinessRules;
using Business.ValidationRules.FluentValidation;
using Core.Aspects.Autofac.Validation;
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

namespace Business.Concrete
{
    public class DepartmentManager : IDepartmentService
    {
        private readonly IDepartmentDal _departmentDal;
        private readonly DepartmentBusinessRules _departmentBusinessRules;


        public DepartmentManager(IDepartmentDal departmentDal)
        {
            _departmentDal = departmentDal;
            _departmentBusinessRules = new DepartmentBusinessRules(departmentDal);
        }

        [ValidationAspect(typeof(DepartmentValidator))]
        public IResult Add(Department department)
        {
            var result = DepartmentBusinessRules.Run(_departmentBusinessRules.CheckIfDepartmentNameExistsInSameBranch(department.DepartmentName, department.BranchId));

            if (result != null)
                return result;


            _departmentDal.Add(department);
            return new SuccessResult(Messages.DepartmentAdded);
        }

        [ValidationAspect(typeof(DepartmentValidator))]
        public IResult Update(Department department)
        {
            var result = DepartmentBusinessRules.Run(_departmentBusinessRules.CheckIfDepartmentNameExistsInSameBranch(department.DepartmentName, department.BranchId));
            var x = _departmentBusinessRules.CheckIfDepartmentChanged(department);
            if (!x.Success)
                return x;
            if (result != null)
                return result;

            _departmentDal.Update(department);
            return new SuccessResult(Messages.BranchUpdated);
        }

        public IResult DeleteById(int departmentId)
        {
            _departmentDal.DeleteById(departmentId);
            return new SuccessResult("Görev başarıyla silindi.");
        }

        public IDataResult<List<DepartmentDetailDto>> GetAllDetail()
        {
            if (DateTime.Now.Hour == 1)
            {
                return new ErrorDataResult<List<DepartmentDetailDto>>(Messages.MaintenanceTime);
            }
            return new SuccessDataResult<List<DepartmentDetailDto>>(_departmentDal.GetDepartmentDetail(), Messages.DepartmentListed);
        }

        public IDataResult<Department> GetById(int departmentId)
        {
            return new SuccessDataResult<Department>(_departmentDal.Get(d => d.DepartmentId == departmentId));
        }

        public IDataResult<List<DepartmentDetailDto>> GetDetail(int departmentId)
        {
            var result = _departmentDal.GetDepartmentDetail(d => d.DepartmentId == departmentId).ToList();

            if (result == null)
            {
                return new ErrorDataResult<List<DepartmentDetailDto>>("Personel bulunamadı.");
            }

            return new SuccessDataResult<List<DepartmentDetailDto>>(result);
        }



        public IDataResult<List<DepartmentDetailDto>> GetDetailByName(string departmentName)
        {
            var result = _departmentDal.GetDepartmentDetail(d => d.DepartmentName.Contains(departmentName));

            if (result == null || result.Count == 0)
            {
                return new ErrorDataResult<List<DepartmentDetailDto>>("Departman bulunamadı.");
            }
            var data = new SuccessDataResult<List<DepartmentDetailDto>>(result.ToList());
            return data;
        }

        public IDataResult<List<DepartmentDetailDto>> GetFilteredDepartment(string selectedFilter, string filterValue)
        {
            var data = _departmentDal.GetDepartmentDetail();

            // Filtreleme bellekte yapılacak
            if (!string.IsNullOrWhiteSpace(filterValue) && !string.IsNullOrWhiteSpace(selectedFilter))
            {
                filterValue = filterValue.Trim().ToLower();

                switch (selectedFilter)
                {
                    case "Departman Adı":
                        data = data.Where(x => x.DepartmentName.ToLower().Contains(filterValue)).ToList();
                        break;
                    case "Şube Adı":
                        data = data.Where(x => x.BranchName.ToLower().Contains(filterValue)).ToList();
                        break;
                    case "Şehir":
                        data = data.Where(x => x.City.ToLower().Contains(filterValue)).ToList();
                        break;
                }
            }

            return new SuccessDataResult<List<DepartmentDetailDto>>(data);
        }
    }
}

