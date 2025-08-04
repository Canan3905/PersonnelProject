using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using Entities.Concrete;
using Entities.DTOs;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfPositionDal : EfEntityRepositoryBase<Position, PersonnelTrackingSystemContext>, IPositionDal
    {
        public List<PositionDetailDto> GetPositionDetail()
        {
            using (PersonnelTrackingSystemContext context = new PersonnelTrackingSystemContext())
            {
                var result = from p in context.Positions
                             join d in context.Departments
                             on p.DepartmentId equals d.DepartmentId
                             join b in context.Branches
                             on d.BranchId equals b.BranchId
                             select new PositionDetailDto
                             {
                                 PositionId = p.PositionId,
                                 DepartmentId = d.DepartmentId,
                                 PositionName = p.PositionName,
                                 DepartmentName = d.DepartmentName,
                                 BranchName = b.BranchName,
                                 

                             };
                return result.ToList();
            }
        }



        public void DeleteById(int id)
        {
            using (var context = new PersonnelTrackingSystemContext())
            {
                var position = context.Positions.Find(id);
                if (position != null)
                {
                    context.Positions.Remove(position);
                    context.SaveChanges();
                }
            }
        }

        public List<PositionDetailDto> GetPositionDetail(Expression<Func<Position, bool>> filter = null)
        {
            using (PersonnelTrackingSystemContext context = new PersonnelTrackingSystemContext())
            {
                var positions = filter == null
                    ? context.Positions
                    : context.Positions.Where(filter);

                var result = from p in positions
                             join d in context.Departments on p.DepartmentId equals d.DepartmentId
                             join b in context.Branches on d.BranchId equals b.BranchId
                             select new PositionDetailDto
                             {
                                 PositionId = p.PositionId,
                                 DepartmentId= d.DepartmentId,
                                 PositionName = p.PositionName,
                                 DepartmentName = d.DepartmentName,
                                 BranchName = b.BranchName,
                             };

                return result.ToList();
            }
        }
    }
}
