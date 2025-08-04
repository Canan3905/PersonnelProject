using Core.DataAccess.EntityFramework;
using Core.Entities;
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
    public class EfBranchDal : EfEntityRepositoryBase<Branch, PersonnelTrackingSystemContext>, IBranchDal
    {
        public void DeleteById(int id)
        {
            using (var context = new PersonnelTrackingSystemContext())
            {
                var branch = context.Branches.Find(id);
                if (branch != null)
                {
                    context.Branches.Remove(branch);
                    context.SaveChanges();
                }
            }
        }


        public List<Branch> GetBranchDetail(Expression<Func<Branch, bool>> filter = null)
        {
            using (var context = new PersonnelTrackingSystemContext())
            {
                return filter == null
                    ? context.Branches.ToList()
                    : context.Branches.Where(filter).ToList();
            }
        }
    }

}
