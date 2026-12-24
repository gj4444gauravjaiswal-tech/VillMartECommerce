using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.Country.Dtos;
using MyApp.Application.Features.Country.Interfaces;

namespace MyAPP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CountryController : ControllerBase
    {
        private readonly ICountryService _service;

        public CountryController(ICountryService service)
        {
            _service = service;
        }

        [HttpPost("Create-Country")]
        public async Task<IActionResult> Create(CreateCountryDto dto)
        {
            try
            {
                var result = await _service.CreateAsync(dto);
                return Ok(ApiResponse<CountryResponseDto>.Ok(result,"Country created successfully"));
            }
            catch(Exception ex)
            {
                throw;
            }
        }

        [HttpGet("Get-All-Country")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _service.GetAllAsync();
                if (result == null || result.Count == 0)
                    return NotFound(ApiResponse<object>.Fail(404,"Country Not Found"));

                return Ok(ApiResponse<List<CountryResponseDto>>.Ok(result,"Countries fetched successfully"));
            }
            catch(Exception ex)
            {
                throw;
            }
        }

        [HttpGet("Get-CountryBy-Id")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);

                if (result == null)
                    return NotFound(ApiResponse<object>.Fail(404, "Country not found."));

                return Ok(ApiResponse<CountryResponseDto>.Ok(result, "Country fetched successfully"));
            }
            catch(Exception ex)
            {
                throw;
            }
        }

        [HttpPut("Update-Country")]
        public async Task<IActionResult> Update(int id,UpdateCountryDto dto)
        {
            try
            {
                var result = await _service.UpdateAsync(id, dto);

                if (result == null)
                   return NotFound(ApiResponse<object>.Fail(400, "Country Not Found."));

                return Ok(ApiResponse<CountryResponseDto>.Ok(result,"Country Updated Successfully"));
            }
            catch(Exception ex)
            {
                throw;
            }
        }

        [HttpDelete("Delete-Country")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _service.DeleteAsync(id);

                if (!result)
                    return NotFound(ApiResponse<object>.Fail(404, "Country not found."));

                return Ok(ApiResponse<object>.Ok(404,"Country Deleted Successfully"));
            }
            catch(Exception ex)
            {
                throw;
            }
        }
    }
}
