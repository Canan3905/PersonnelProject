using Core.Utilities.Results;
using Entities.Concrete;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IPersonnelService
    {
        IDataResult<List<Personnel>> GetAll();
        IDataResult<List<PersonnelDetailDto>> GetAllDetail();
        IDataResult<Personnel> GetById(int personnelId);
        IDataResult<List<PersonnelDetailDto>> GetDetail(int? branchId, int? departmentId, int? positionId);
        IDataResult<List<PersonnelDetailDto>> GetFilteredPersonnel(string selectedFilter, string filterValue, bool? isActive);
        IResult NewAdd(Personnel personnel);
        IResult Add(Personnel personnel);
        IResult Update(Personnel personnel);

     
    }
}
