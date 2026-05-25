using apbd8.Data;
using apbd8.DTOs;
using apbd8.Entities;
using apbd8.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace apbd8.Services;

public class DbService : IDbService
{
    private readonly AppDbContext _dbContext;

    public DbService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<PcDto>> GetAllPcsAsync()
    {
        var res = await _dbContext.PCs
            .Select(pc => new PcDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock
            })
            .ToListAsync();

        return res;
    }

    public async Task<PcWithComponentsDto> GetPcWithComponentsByIdAsync(int id)
    {
        var res = await _dbContext.PCs
            .Where(pc => pc.Id == id)
            .Select(pc => new PcWithComponentsDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock,
                Components = pc.PCComponents.Select(pcc => new PcComponentDto
                {
                    Amount = pcc.Amount,
                    Component = new ComponentDto
                    {
                        Code = pcc.Component.Code,
                        Name = pcc.Component.Name,
                        Description = pcc.Component.Description,
                        Manufacturer = new ManufacturerDto
                        {
                            Id = pcc.Component.Manufacturer.Id,
                            Abbreviation = pcc.Component.Manufacturer.Abbreviation,
                            FullName = pcc.Component.Manufacturer.FullName,
                            FoundationDate = pcc.Component.Manufacturer.FoundationDate
                        },
                        Type = new TypeDto
                        {
                            Id = pcc.Component.Type.Id,
                            Abbreviation = pcc.Component.Type.Abbreviation,
                            Name = pcc.Component.Type.Name
                        }
                    }
                })
            })
            .FirstOrDefaultAsync();

        if (res == null)
        {
            throw new NotFoundException($"PC with id {id} was not found.");
        }

        return res;
    }

    public async Task<PcDto> AddPcAsync(AddPcDto pcDto)
    {
        var pc = new PC
        {
            Name = pcDto.Name,
            Weight = pcDto.Weight,
            Warranty = pcDto.Warranty,
            CreatedAt = pcDto.CreatedAt,
            Stock = pcDto.Stock
        };
        await _dbContext.PCs.AddAsync(pc);
        await _dbContext.SaveChangesAsync();

        return new PcDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task UpdatePcAsync(int id, UpdatePcDto pcDto)
    {
        var pc = await _dbContext.PCs.FirstOrDefaultAsync(e => e.Id == id);
        if (pc == null)
        {
            throw new NotFoundException($"PC with id {id} was not found.");
        }

        pc.Name = pcDto.Name;
        pc.Weight = pcDto.Weight;
        pc.Warranty = pcDto.Warranty;
        pc.CreatedAt = pcDto.CreatedAt;
        pc.Stock = pcDto.Stock;
        await _dbContext.SaveChangesAsync();
    }

    public async Task RemovePcByIdAsync(int id)
    {
        var pc = await _dbContext.PCs
            .Include(p => p.PCComponents)
            .FirstOrDefaultAsync(e => e.Id == id);
        if (pc == null)
        {
            throw new NotFoundException($"PC with id {id} was not found.");
        }

        _dbContext.PCs.Remove(pc);
        await _dbContext.SaveChangesAsync();
    }
}
