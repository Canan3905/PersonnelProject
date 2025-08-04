using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Rules.BusinessRules
{
    public class PersonnelBusinessRules
    {
        private readonly IPersonnelDal _personnelDal;

        public PersonnelBusinessRules(IPersonnelDal personnelDal)
        {
            _personnelDal = personnelDal;
        }

        public async Task<IResult> CheckIfIdentityNumberExists(Personnel personnel)
        {
            var exists = _personnelDal.Get(p => p.IdentityNumber == personnel.IdentityNumber && p.PersonnelId != personnel.PersonnelId && p.TerminationDate == null);

            if (exists != null)
            {
                return new ErrorResult("Bu TC Kimlik numarasıyla kayıtlı bir personel zaten mevcut.");
            }
            return new SuccessResult();
        }

        public async Task<IResult> CheckIfPersonnelExistsById(int id)
        {
            var personnel = _personnelDal.Get(p => p.PersonnelId == id);
            if (personnel == null)
            {
                return new ErrorResult("Personel bulunamadı.");
            }
            return new SuccessResult();
        }

        
        public IResult CheckIfBirthDateIsValid(DateTime birthDate)
        {
            if (birthDate >= DateTime.Now)
            {
                return new ErrorResult("Doğum tarihi bugünden ileri olamaz.");
            }
            return new SuccessResult();
        }

        public IResult CheckIfHireDateIsValid(DateTime hireDate)
        {
            if (hireDate > DateTime.Now)
            {
                return new ErrorResult("İşe giriş tarihi bugünden ileri olamaz.");
            }
            return new SuccessResult();
        }

        public IResult CheckIfTerminationDateIsValid(DateTime hireDate, DateTime? terminationDate)
        {
            if (terminationDate.HasValue && terminationDate.Value < hireDate)
            {
                return new ErrorResult("İşten çıkış tarihi, işe giriş tarihinden önce olamaz.");
            }
            return new SuccessResult();
        }

        public async Task<IResult> CheckIfRehireDateAfterTerminationDate(Personnel newPersonnel)
        {
            var existingPersonnel = _personnelDal.Get(p =>
                p.IdentityNumber == newPersonnel.IdentityNumber &&
                p.PersonnelId != newPersonnel.PersonnelId);

            if (existingPersonnel != null && existingPersonnel.TerminationDate.HasValue)
            {
                if (newPersonnel.HireDate < existingPersonnel.TerminationDate.Value)
                {
                    return new ErrorResult("Yeni işe giriş tarihi, önceki çıkış tarihinden önce olamaz.");
                }
            }

            return new SuccessResult();
        }



    }
}
