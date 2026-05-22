using CodeFirstt.Data;
using CodeFirstt.DTO;
using CodeFirstt.Entities;
using CodeFirstt.Exception;
using CodeFirstt.Service;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstt.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ComputersController : ControllerBase
{
    private readonly IDbService _dbService;
    public ComputersController(IDbService dbService)
    {
        _dbService = dbService;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAllPcs()
    {
        var res = await _dbService.GetAllPcsAsync();
        return Ok(res);
    }
    
    [Route("{id}/details")]
    [HttpGet]
    public async Task<IActionResult> GetPcById(int id)
    {
        try
        {
            var res = await _dbService.GetPcWithDetailsByIdAsync(id);
            return Ok(res);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    
    [HttpPost]
    public async Task<IActionResult> AddPc(PcRequestDTO dto)
    {
        await _dbService.AddPcAsync(dto);
        return Created();   
    }
    
    [Route("{id}")]
    [HttpPut]
    public async Task<IActionResult> UpdatePc(int id, PcResponseDTO dto)
    {
        try
        {
            await _dbService.UpdatePcAsync(id, dto);
            return NoContent();   
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        } 
    }

    [Route("{id}")]
    [HttpDelete]
    public async Task<IActionResult> RemovePc(int id)
    {
        try
        {
            await _dbService.RemovePcByIdAsync(id);
            return NoContent();   
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
}