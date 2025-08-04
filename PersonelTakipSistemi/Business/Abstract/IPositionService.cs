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
    public interface IPositionService
    {
        IDataResult<List<PositionDetailDto>> GetAllDetail();
        IDataResult<List<Position>> GetAll();
        IDataResult<Position> GetById(int positionId);
        IDataResult<List<PositionDetailDto>> GetDetailByName(string positionName);
        IDataResult<List<PositionDetailDto>> GetFilteredPosition(string selectedFilter, string filterValue);
        IResult Add(Position position);
        IResult Update(Position position);
        IResult DeleteById(int positionId);
    }
}
