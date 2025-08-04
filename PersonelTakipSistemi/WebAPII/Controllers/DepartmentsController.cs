using Business.Abstract;
using Entities.Concrete;
using Entities.Constants;
using Entities.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebAPII.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentsController : ControllerBase
    {
        IDepartmentService _departmentService;

        public DepartmentsController(IDepartmentService departmentService)
        {
            _departmentService = departmentService;
        }

        [HttpGet("getall")]
        public IActionResult Get()
        {
            var result = _departmentService.GetAllDetail();

            if (result.Success)
            {
                return Ok(result.Data);
            }

            // Burada düz mesaj dönmek yerine boş liste dönüyoruz
            return Ok(new List<DepartmentDetailDto>()); // ✅
        }


        [HttpGet("getbyid/{id}")]

        public IActionResult Get(int id)
        {
            var result = _departmentService.GetById(id);
            return Ok(result);
        }

        [HttpGet("getdetailbyname/{name}")]
        public IActionResult Get(string name)
        {
            var result = _departmentService.GetDetailByName(name);
            return Ok(result);
        }


        [HttpPost("add")]

        public IActionResult Post(Department department)
        {
            var result = _departmentService.Add(department);
            return Ok(result);
        }

        [HttpPut("update")]
        public IActionResult PostUpdate(Department department)
        {
            var result = _departmentService.Update(department);
            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var result = _departmentService.DeleteById(id);
                return Ok(new ResponseDto<Department>  // 🔧 JSON döner artık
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
                    Message = "Bu departman silinemez çünkü ona bağlı pozisyonlar bulunmaktadır.",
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
            var result = _departmentService.GetFilteredDepartment(selectedFilter, filterValue);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }


    }
}
