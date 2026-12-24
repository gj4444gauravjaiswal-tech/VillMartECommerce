using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.City.Dtos;
using MyApp.Application.Features.City.Interfaces;

namespace MyAPP.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class CityController : ControllerBase
    {
        private readonly ICityService _service;
        public CityController(ICityService service)
        {
            _service = service;
        }

        [HttpPost("Create-City")]
        public async Task<IActionResult> CreateCity(CreateCityDto dto)
        {
            try
            {
                var result = await _service.CreateAsync(dto);
                if (result)
                {
                    return Ok(ApiResponse<object>.Ok(200, "City created successfully."));
                }
                else
                {
                    return BadRequest(ApiResponse<object>.Fail(400, "Failed to create city."));
                }
            }
            catch(Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, ex.Message));
            }
        }

        [HttpPut("Update-City")]
        public async Task<IActionResult> UpdateCity(int id, UpdateCityDto dto)
        {
            try
            {
                var result = await _service.UpdateAsync(id, dto);
                if (result)
                {
                    return Ok(ApiResponse<object>.Ok(200, "City updated successfully."));
                }
                else
                {
                    return NotFound(ApiResponse<object>.Fail(404, "City not Updated."));
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(500, $"An error occurred: {ex.Message}"));
            }
        }

        [HttpGet("GetAllCity")]
        public async Task<IActionResult> GetAllCities()
        {
            try
            {
                var result = await _service.GetAllAsync();
                if (result == null || !result.Any())
                {
                    return NotFound(ApiResponse<object>.Fail(404, "No cities found."));
                }
                return Ok(ApiResponse<List<CityResponseDto>>.Ok(result, "Cities retrieved successfully."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(500, $"An error occurred: {ex.Message}"));
            }
        }

        [HttpGet("GetCityById")]
        public async Task<IActionResult> GetCityById(int id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);
                if (result == null)
                {
                    return NotFound(ApiResponse<object>.Fail(404, "City not found."));
                }
                return Ok(ApiResponse<CityResponseDto>.Ok(result, "City retrieved successfully."));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(500, $"An error occurred: {ex.Message}"));
            }
        }

        [HttpDelete("Delete-City")]
        public async Task<IActionResult> DeleteCity([FromBody] DeleteCityRequest request)
        {
            try
            {
                var result = await _service.DeleteAsync(request);
                if (result)
                    return Ok(ApiResponse<object>.Ok(200, "City deleted successfully."));

                return NotFound(ApiResponse<object>.Fail(404, "City not found."));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponse<object>.Fail(400, ex.Message));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<object>.Fail(500, $"An error occurred: {ex.Message}"));
            }
        }
    }
}
