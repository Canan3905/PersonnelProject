using Business.Abstract;
using Business.Constants;
using Business.Rules.BusinessRules;
using Business.ValidationRules.BusinessRules;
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
    public class PositionManager : IPositionService
    {
        private readonly IPositionDal _positionDal;
        private readonly PositionBusinessRules _positionBusinessRules;

        public PositionManager(IPositionDal positionDal)
        {
            _positionDal = positionDal;
            _positionBusinessRules = new PositionBusinessRules(positionDal);
        }

        [ValidationAspect(typeof(PositionValidator))]
        public IResult Add(Position position)
        {
            var result = PositionBusinessRules.Run(_positionBusinessRules.CheckIfPositionNameExistsInSameDepartment(position.PositionName,position.DepartmentId));

            if (result != null)
                return result;

            _positionDal.Add(position);
            return new SuccessResult(Messages.PositionAdded);
        }

        [ValidationAspect(typeof(PositionValidator))]
        public IResult Update(Position position)
        {
            var result = PositionBusinessRules.Run(_positionBusinessRules.CheckIfPositionNameExistsInSameDepartment(position.PositionName, position.DepartmentId));
            var x = _positionBusinessRules.CheckIfPositionChanged(position);
            if (!x.Success)
                return x;
            if (result != null)
                return result;

            _positionDal.Update(position);
            return new SuccessResult(Messages.PositionUpdated);
        }

        public IResult DeleteById(int positionId)
        {
            _positionDal.DeleteById(positionId);
            return new SuccessResult("Görev başarıyla silindi.");
        }

        public IDataResult<List<Position>> GetAll()
        {
            if (DateTime.Now.Hour == 1)
            {
                return new ErrorDataResult<List<Position>>(Messages.MaintenanceTime);
            }
            return new SuccessDataResult<List<Position>>(_positionDal.GetAll(), Messages.PositionListed);
        }

        public IDataResult<List<PositionDetailDto>> GetAllDetail()
        {
            if (DateTime.Now.Hour == 1)
            {
                return new ErrorDataResult<List<PositionDetailDto>>(Messages.MaintenanceTime);
            }
            return new SuccessDataResult<List<PositionDetailDto>>(_positionDal.GetPositionDetail(), Messages.PositionListed);
        }

        public IDataResult<Position> GetById(int positionId)
        {
            return new SuccessDataResult<Position>(_positionDal.Get(p => p.PositionId == positionId));
        }

        public IDataResult<List<PositionDetailDto>> GetDetailByName(string positionName)
        {
            var result = _positionDal.GetPositionDetail(po => po.PositionName.Contains(positionName));

            if (result == null || result.Count == 0)
            {
                return new ErrorDataResult<List<PositionDetailDto>>("Pozisyon bulunamadı.");
            }

            return new SuccessDataResult<List<PositionDetailDto>>(result);
        }

        public IDataResult<List<PositionDetailDto>> GetFilteredPosition(string selectedFilter, string filterValue)
        {
            var data = _positionDal.GetPositionDetail();

            // Filtreleme bellekte yapılacak
            if (!string.IsNullOrWhiteSpace(filterValue) && !string.IsNullOrWhiteSpace(selectedFilter))
            {
                filterValue = filterValue.Trim().ToLower();

                switch (selectedFilter)
                {
                    case "Pozisyon Adı":
                        data = data.Where(x => x.PositionName.ToLower().Contains(filterValue)).ToList();
                        break;
                    case "Departman Adı":
                        data = data.Where(x => x.DepartmentName.ToLower().Contains(filterValue)).ToList();
                        break;
                    case "Şube Adı":
                        data = data.Where(x => x.BranchName.ToLower().Contains(filterValue)).ToList();
                        break;
                    
                }
            }

            return new SuccessDataResult<List<PositionDetailDto>>(data);
        }
    }
}