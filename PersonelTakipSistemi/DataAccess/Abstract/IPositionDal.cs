using Core.DataAccess;
using Entities.Concrete;
using Entities.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Abstract
{
    public interface IPositionDal : IEntityRepository<Position>
    {
        List<PositionDetailDto> GetPositionDetail();
        List<PositionDetailDto> GetPositionDetail(Expression<Func<Position, bool>> filter = null);
        void DeleteById(int id);
    }
}
