using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using Entities.Concrete;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace DataAccess.Concrete.EntityFramework
{
    public class EfPersonnelDal : EfEntityRepositoryBase<Personnel, PersonnelTrackingSystemContext>, IPersonnelDal
    {
        // Filtreli versiyon: filtre varsa uygula, yoksa tüm listeyi getir
        public List<PersonnelDetailDto> GetPersonnelDetail(Expression<Func<PersonnelDetailDto, bool>> filter = null)
        {
            using (var context = new PersonnelTrackingSystemContext())
            {
                var query = from p in context.Personnels
                            join d in context.Departments on p.DepartmentId equals d.DepartmentId
                            join po in context.Positions on p.PositionId equals po.PositionId
                            join b in context.Branches on p.BranchId equals b.BranchId
                            select new PersonnelDetailDto
                            {
                                PersonnelId = p.PersonnelId,
                                PersonnelName = p.PersonnelName,
                                PersonnelSurname = p.PersonnelSurname,
                                DepartmentName = d.DepartmentName,
                                PositionName = po.PositionName,
                                IdentityNumber = p.IdentityNumber,
                                BirthDate = p.BirthDate,
                                BirthPlace = p.BirthPlace,
                                Address = p.Address,
                                PhoneNumber = p.PhoneNumber,
                                Education = p.Education,
                                HireDate = p.HireDate,
                                TerminationDate = p.TerminationDate,
                                BranchName = b.BranchName,
                                BranchId = p.BranchId,
                                DepartmentId = p.DepartmentId,
                                PositionId = p.PositionId
                            };

                if (filter != null)
                {
                    query = query.Where(filter);
                }

                return query.ToList();
            }
        }

        // Parametresiz versiyon: filtre olmadan tüm detayları getir
        public List<PersonnelDetailDto> GetPersonnelDetail()
        {
            return GetPersonnelDetail(null);
        }
    }
}
