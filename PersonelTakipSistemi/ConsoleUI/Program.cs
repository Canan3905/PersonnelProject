using Business.Concrete;
using DataAccess.Concrete.EntityFramework;
using System;

namespace ConsoleUI1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //BranchTest();
            //PositionTest();
            //DepartmentTest();

            PersonnelManager personnelManager = new PersonnelManager(new EfPersonnelDal());

            var personnels = personnelManager.GetAllDetail();

            if (personnels.Success)
            {
                foreach (var personnel in personnels.Data)
                {
                    Console.WriteLine(personnel.PersonnelName + " " + personnel.DepartmentName);
                }
            }
            else
            {
                Console.WriteLine(personnels.Message);
            }

        }

        private static void DepartmentTest()
        {
            DepartmentManager departmentManager = new DepartmentManager(new EfDepartmentDal());

            var departments = departmentManager.GetAll();

            foreach (var department in departments)
            {
                Console.WriteLine(department.DepartmentName);
            }
        }

        private static void PositionTest()
        {
            PositionManager positionManager = new PositionManager(new EfPositionDal());

            var positions = positionManager.GetAll();

            foreach (var position in positions)
            {
                Console.WriteLine(position.PositionName);
            }
        }

        private static void BranchTest()
        {
            BranchManager branchManager = new BranchManager(new EfBranchDal());

            var branches = branchManager.GetAll();

            foreach (var branch in branches)
            {
                Console.WriteLine(branch.BranchName +" "+ branch.City);
            }
        }
    }
}