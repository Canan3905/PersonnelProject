using Core.Utilities.Results;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.ValidationRules.BusinessRules
{
    public class PositionBusinessRules
    {
        private readonly IPositionDal _positionDal;

        public PositionBusinessRules(IPositionDal positionDal)
        {
            _positionDal = positionDal;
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


        public IResult CheckIfPositionNameExistsInSameDepartment(string positionName, int departmentId, int? updatingId = null)
        {
            var positions = _positionDal.GetAll();

            var exists = positions.Any(po =>
                po.PositionName.ToLower() == positionName.ToLower() &&
                po.DepartmentId == departmentId &&
                (!updatingId.HasValue || po.PositionId != updatingId));

            if (exists)
                return new ErrorResult("Bu bölüm içinde bu isimde bir pozisyon zaten mevcut.");

            return new SuccessResult();
        }

        public IResult CheckIfPositionChanged(Position updatedPosition)
        {
            var existingPosition = _positionDal.Get(x => x.PositionId == updatedPosition.PositionId);

            if (existingPosition == null)
                return new ErrorResult("Güncellenecek pozisyon bulunamadı.");

            // Hiçbir alan değişmemişse:
            if (existingPosition.PositionName.ToLower() == updatedPosition.PositionName.ToLower()
                && existingPosition.DepartmentId == updatedPosition.DepartmentId) 
            {
                return new ErrorResult("Hiçbir değişiklik yapılmadı.");
            }

            return new SuccessResult();
        }

    }
}