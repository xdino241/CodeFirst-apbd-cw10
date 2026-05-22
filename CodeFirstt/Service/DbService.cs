using CodeFirstt.Data;
using CodeFirstt.DTO;
using CodeFirstt.Entities;
using CodeFirstt.Exception;
using Microsoft.EntityFrameworkCore;

namespace CodeFirstt.Service;

public class DbService : IDbService
{
    private readonly AppDbContext _dbContext;

    public DbService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<List<PcResponseDTO>> GetAllPcsAsync()
    {
        return await _dbContext.PCs
            .Select(p => new PcResponseDTO
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock
            }).ToListAsync();
    }

    public async Task<PcDetailResponseDTO> GetPcWithDetailsByIdAsync(int id)
    {
        var res = await _dbContext.PCs
            .Where(p => p.Id == id)
            .Select(p => new PcDetailResponseDTO
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock,
                Components = p.PCComponents.Select(pc => new PcComponentResponseDto
                {
                    Amount = pc.Amount,
                    Component = new ComponentResponseDTO
                    {
                        Code = pc.Component.Code,
                        Name = pc.Component.Name,
                        Description = pc.Component.Description,
                        Manufacturer = new ManufacturerResponseDTO
                        {
                            Id = pc.Component.ComponentManufacture.Id,
                            Abbreviation = pc.Component.ComponentManufacture.Abbreviation,
                            FullName = pc.Component.ComponentManufacture.FullName,
                            FoundationDate = pc.Component.ComponentManufacture.FoundationDate
                        },
                        Type = new ComponentTypeResponseDTO
                        {
                            Id = pc.Component.ComponentType.Id,
                            Abbreviation = pc.Component.ComponentType.Abbreviation,
                            Name = pc.Component.ComponentType.Name
                        }
                    }
                }).ToList()
            }).FirstOrDefaultAsync();
        
        if (res == null)
        {
            throw new NotFoundException($"PC z ID {id} nie został znaleziony.");
        }
        
        return res;
    }

    public async Task AddPcAsync(PcRequestDTO dto)
    {
        var pc = new PC()
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };
        
        await _dbContext.AddAsync(pc);
        await _dbContext.SaveChangesAsync();
    }

    public async Task UpdatePcAsync(int id, PcResponseDTO dto)
    {
        var pc = await _dbContext.PCs.FirstOrDefaultAsync(e => e.Id == id);
        if (pc == null)
        {
            throw new NotFoundException($"PC z ID {id} nie został znaleziony.");
        }
        
        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;
        
        await _dbContext.SaveChangesAsync();
    }

    public async Task RemovePcByIdAsync(int id)
    {
        var pc = await _dbContext.PCs.FirstOrDefaultAsync(e => e.Id == id);
        if (pc == null)
        {
            throw new NotFoundException($"PC z ID {id} nie został znaleziony.");
        }
        
        _dbContext.PCs.Remove(pc);
        await _dbContext.SaveChangesAsync();
    }
}