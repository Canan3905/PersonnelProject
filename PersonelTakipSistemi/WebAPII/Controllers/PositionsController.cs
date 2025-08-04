using Business.Abstract;
using Entities.Concrete;
using Entities.Constants;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebAPII.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PositionsController : ControllerBase
    {
        IPositionService _positionService;

        public PositionsController(IPositionService positionService)
        {
            _positionService = positionService;
        }

        [HttpGet("getall")]
        public IActionResult Get()
        {
            var result = _positionService.GetAllDetail();
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

        [HttpGet("getbyid/{id}")]

        public IActionResult Get(int id)
        {
            var result = _positionService.GetById(id);
            return Ok(result);
        }


        [HttpGet("getdetailbyname/{name}")]
        public IActionResult Get(string name)
        {
            var result = _positionService.GetDetailByName(name);
            return Ok(result);
        }

        [HttpPost("add")]

        public IActionResult PostAdd(Position position)
        {
            var result = _positionService.Add(position);
            return Ok(result);
        }

        [HttpPut("update")]

        public IActionResult PostUpdate(Position position)
        {
            var result = _positionService.Update(position);
            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var result = _positionService.DeleteById(id);
                return Ok(new ResponseDto<Position>  // 🔧 JSON döner artık
                {
                    Success = result.Success,
                    Message = result.Message,
                    Data = null
                });
            }
            catch (DbUpdateException)
            {
                return BadRequest(new ResponseDto<Department>
                {
                    Success = false,
                    Message = "Bu pozisyon silinemez çünkü ona bağlı personeller bulunmaktadır.",
                    Data = null
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ResponseDto<Department>
                {
                    Success = false,
                    Message = $"Beklenmeyen bir hata oluştu: {ex.Message}",
                    Data = null
                });
            }
            
        }
        [HttpGet("getbydynamicfilter")]
        public IActionResult GetFiltered(string selectedFilter, string filterValue)
        {
            var result = _positionService.GetFilteredPosition(selectedFilter, filterValue);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }

    }
}
