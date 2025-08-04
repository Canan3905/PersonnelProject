using Business.Abstract;
using Business.Concrete;
using DataAccess.Abstract;
using DataAccess.Concrete.EntityFramework;
using Entities.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPII.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonnelsController : ControllerBase
    {
        IPersonnelService _personnelService;

        public PersonnelsController(IPersonnelService personnelService)
        {
            _personnelService = personnelService;
        }


        [HttpGet("getall")]
        public IActionResult Get()
        {
            var result = _personnelService.GetAllDetail();
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);

        }

        [HttpPost("add")]

        public IActionResult PostAdd(Personnel personnel)
        {
            var result = _personnelService.Add(personnel);

            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }
        [HttpPost("newadd")]

        public IActionResult PostNewAdd(Personnel personnel)
        {
            var result = _personnelService.NewAdd(personnel);

            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpPut("update")]

        public IActionResult PostUpdate(Personnel personnel)
        {
            var result = _personnelService.Update(personnel);

            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet("getbyid/{id}")]
        public IActionResult GetById(int id)
        {
            var result = _personnelService.GetById(id);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet("getfiltered")]
        public IActionResult GetFiltered(int? branchId, int? positionId, int? departmentId)
        {
            var result = _personnelService.GetDetail(branchId, positionId, departmentId);
            if (result.Success)
            {
                return Ok(result);
            }
            return BadRequest(result);
        }

        [HttpGet("getbydynamicfilter")]
        public IActionResult GetFiltered(string selectedFilter, string filterValue, bool? isActive)
        {
            var result = _personnelService.GetFilteredPersonnel(selectedFilter, filterValue, isActive);
            if (result.Success)
            {
                return Ok(result.Data);
            }
            return BadRequest(result.Message);
        }





    }
}
