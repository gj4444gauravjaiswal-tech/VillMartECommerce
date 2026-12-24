using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using MyApp.Application.Common.Models;
using MyApp.Application.Features.State.Dtos;
using MyApp.Application.Features.State.Interfaces;

namespace MyAPP.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class StateController : ControllerBase
    {
        private readonly IStateService _service;

        public StateController(IStateService service)
        {
            _service = service;
        }

        [HttpPost("Create-State")]
        public async Task<IActionResult> Create(StateDto dto)
        {
            try
            {
                var result = await _service.CreateAsync(dto);

                return Ok(ApiResponse<object>.Ok(200, "State Added Successfully"));
            }
            catch(Exception ex)
            {
                throw;
            }
        }

        [HttpGet("Get-All-State")]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _service.GetAllAsync();

                if (result == null || result.Count == 0)
                    return NotFound(ApiResponse<object>.Fail(404, "State Not Found"));

                return Ok(ApiResponse<List<StateResponseDto>>.Ok(result, "State Fetched Successfully"));
            }
            catch(Exception ex)
            {
                throw;
            }
        }

        [HttpGet("Get-StateBy-Id")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);

                if (result == null)
                    return NotFound(ApiResponse<object>.Fail(400, "State not found."));

                return Ok(ApiResponse<StateResponseDto>.Ok(result, "Data Fetched Successfully"));
            }
            catch(Exception ex)
            {
                throw;
            }
        }

        [HttpPut("Update-State")]
        public async Task<IActionResult> Update(int id,StateDto dto)
        {
            try
            {
                var result = await _service.UpdateAsync(id, dto);

                if (result == null)
                    return NotFound(ApiResponse<object>.Fail(404, "State not found."));

                return Ok(ApiResponse<object>.Ok(200, "State Updated Successfully"));
            }
            catch(Exception ex)
            {
                throw;
            }
        }

        [HttpDelete("Delete-State")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _service.DeleteAsync(id);

                if (!result)
                    return NotFound(ApiResponse<object>.Fail(404, "State not found."));

                return Ok(ApiResponse<object>.Ok(200, "State deleted successfully."));
            }
            catch(Exception ex)
            {
                throw;
            }
        }
    }
}