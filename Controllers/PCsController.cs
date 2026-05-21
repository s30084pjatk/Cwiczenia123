using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Cwiczenia5.Data;
using Cwiczenia5.Models;
using Cwiczenia5.DTOs;

namespace Cwiczenia5.Controllers;

[Route("api/pcs")]
[ApiController]
public class PCsController : ControllerBase
{
    private readonly AppDbContext _context;
    
    public PCsController(AppDbContext context)
    {
        _context = context;
    }
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PCResponseDto>>> GetPCs()
    {
        var pcs = await _context.PCs
            .Select(p => new PCResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock
            })
            .ToListAsync();
            
        return Ok(pcs);
    }
    
    [HttpGet("{id}/components")]
    public async Task<ActionResult<PCWithComponentsDto>> GetPCComponents(int id)
    {
        var pc = await _context.PCs
            .Include(p => p.PCComponents)
                .ThenInclude(pc => pc.Component)
                    .ThenInclude(c => c.Manufacturer)
            .Include(p => p.PCComponents)
                .ThenInclude(pc => pc.Component)
                    .ThenInclude(c => c.Type)
            .FirstOrDefaultAsync(p => p.Id == id);
            
        if (pc == null)
        {
            return NotFound();
        }
        
        var result = new PCWithComponentsDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Components = pc.PCComponents.Select(pcComponent => new PCComponentDto
            {
                Amount = pcComponent.Amount,
                Component = new ComponentDetailsDto
                {
                    Code = pcComponent.Component.Code,
                    Name = pcComponent.Component.Name,
                    Description = pcComponent.Component.Description,
                    Manufacturer = new ComponentManufacturerDto
                    {
                        Id = pcComponent.Component.Manufacturer.Id,
                        Abbreviation = pcComponent.Component.Manufacturer.Abbreviation,
                        FullName = pcComponent.Component.Manufacturer.FullName,
                        FoundationDate = pcComponent.Component.Manufacturer.FoundationDate
                    },
                    Type = new ComponentTypeDto
                    {
                        Id = pcComponent.Component.Type.Id,
                        Abbreviation = pcComponent.Component.Type.Abbreviation,
                        Name = pcComponent.Component.Type.Name
                    }
                }
            }).ToList()
        };
        
        return Ok(result);
    }
    
    [HttpPost]
    public async Task<ActionResult<PCResponseDto>> CreatePC(PCCreateUpdateDto createDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        
        var pc = new PC
        {
            Name = createDto.Name,
            Weight = createDto.Weight,
            Warranty = createDto.Warranty,
            CreatedAt = createDto.CreatedAt,
            Stock = createDto.Stock
        };
        
        _context.PCs.Add(pc);
        await _context.SaveChangesAsync();
        
        var response = new PCResponseDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
        
        return CreatedAtAction(nameof(GetPCComponents), new { id = pc.Id }, response);
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePC(int id, PCCreateUpdateDto updateDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        
        var pc = await _context.PCs.FindAsync(id);
        
        if (pc == null)
        {
            return NotFound();
        }
        
        pc.Name = updateDto.Name;
        pc.Weight = updateDto.Weight;
        pc.Warranty = updateDto.Warranty;
        pc.CreatedAt = updateDto.CreatedAt;
        pc.Stock = updateDto.Stock;
        
        await _context.SaveChangesAsync();
        
        return Ok(updateDto);
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePC(int id)
    {
        var pc = await _context.PCs.FindAsync(id);
        
        if (pc == null)
        {
            return NotFound();
        }
        
        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();
        
        return NoContent();
    }
}
