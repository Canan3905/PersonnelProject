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
    public interface IDepartmentService
    {

        IDataResult<List<DepartmentDetailDto>> GetAllDetail();
        IDataResult<Department> GetById(int departmentId);
        IDataResult<List<DepartmentDetailDto>> GetDetail(int personnelId);
        IDataResult<List<DepartmentDetailDto>> GetDetailByName(string departmentName);
        IDataResult<List<DepartmentDetailDto>> GetFilteredDepartment(string selectedFilter, string filterValue);
        IResult Update(Department department);
        IResult Add(Department department);
        IResult DeleteById(int departmentId);

    }
}
