using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using Entities.Concrete;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfDepartmentDal : EfEntityRepositoryBase<Department, PersonnelTrackingSystemContext>, IDepartmentDal
    {
        public List<DepartmentDetailDto> GetDepartmentDetail()
        {
            using (PersonnelTrackingSystemContext context = new PersonnelTrackingSystemContext())
            {
                var result = from d in context.Departments
                             join b in context.Branches
                             on d.BranchId equals b.BranchId
                             select new DepartmentDetailDto
                             {
                                 DepartmentId = d.DepartmentId,
                                 DepartmentName = d.DepartmentName,
                                 BranchName = b.BranchName,
                                 BranchId = b.BranchId,
                                 City = b.City

                             };
                return result.ToList();
            }
        }

        public List<DepartmentDetailDto> GetDepartmentDetail(Expression<Func<Department, bool>> filter = null)
        {
            using (PersonnelTrackingSystemContext context = new PersonnelTrackingSystemContext())
            {
                var departments = filter == null
                    ? context.Departments
                    : context.Departments.Where(filter);

                var result = from d in departments
                             join b in context.Branches
                             on d.BranchId equals b.BranchId
                             select new DepartmentDetailDto
                             {
                                 DepartmentId = d.DepartmentId,
                                 DepartmentName = d.DepartmentName,
                                 BranchName = b.BranchName,
                                 BranchId = b.BranchId, 
                                 City = b.City
                             };
                return result.ToList();
            }
        }


        public void DeleteById(int id)
        {
            using (var context = new PersonnelTrackingSystemContext())
            {
                var department = context.Departments.Find(id);
                if (department != null)
                {
                    context.Departments.Remove(department);
                    context.SaveChanges();
                }
            }
        }
    }
}
