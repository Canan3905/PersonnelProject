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
    public interface IBranchService
    {
        IDataResult<List<Branch>> GetAll();
        IDataResult<List<Branch>> GetDetailByName(string branchName);
        IDataResult<Branch> GetById(int branchid);
        IResult Add(Branch branch);
        IResult Update(Branch branch);
        IResult DeleteById (int branchid);
    }
}
