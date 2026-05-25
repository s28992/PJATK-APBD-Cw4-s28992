using Microsoft.EntityFrameworkCore;
using WebApplication1.DTOs;
using WebApplication1.Infrastructure;
using WebApplication1.Models;

namespace WebApplication1.Services;

public class PcService : IPcService
{
    private readonly AppDbContext _context;

    public PcService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PcDto>> GetAllAsync()
    {
        return await _context.Pcs
            .AsNoTracking()
            .Select(e => new PcDto
            {
                Id = e.Id,
                Name = e.Name,
                Weight = e.Weight,
                Warranty = e.Warranty,
                CreatedAt = e.CreatedAt,
                Stock = e.Stock
            })
            .ToListAsync();
    }

    public async Task<PcWithComponentsDto?> GetByIdWithComponentsAsync(int id)
    {
        var pc = await _context.Pcs
            .AsNoTracking()
            .Include(e => e.PcComponents)
                .ThenInclude(e => e.Component)
                    .ThenInclude(e => e.ComponentManufacturer)
            .Include(e => e.PcComponents)
                .ThenInclude(e => e.Component)
                    .ThenInclude(e => e.ComponentType)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (pc is null)
        {
            return null;
        }

        return new PcWithComponentsDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Components = pc.PcComponents.Select(e => new PcComponentDto
            {
                Amount = e.Amount,
                Component = new ComponentDto
                {
                    Code = e.Component.Code,
                    Name = e.Component.Name,
                    Description = e.Component.Description,
                    Manufacturer = new ComponentManufacturerDto
                    {
                        Id = e.Component.ComponentManufacturer.Id,
                        Abbreviation = e.Component.ComponentManufacturer.Abbreviation,
                        FullName = e.Component.ComponentManufacturer.FullName,
                        FoundationDate = e.Component.ComponentManufacturer.FoundationDate
                    },
                    Type = new ComponentTypeDto
                    {
                        Id = e.Component.ComponentType.Id,
                        Abbreviation = e.Component.ComponentType.Abbreviation,
                        Name = e.Component.ComponentType.Name
                    }
                }
            }).ToList()
        };
    }

    public async Task<PcDto> CreateAsync(CreatePcDto dto)
    {
        var pc = new Pc
        {
            Name = dto.Name!,
            Weight = (double)dto.Weight!,
            Warranty = (int)dto.Warranty!,
            CreatedAt = (DateTime)dto.CreatedAt!,
            Stock = (int)dto.Stock!
        };

        _context.Pcs.Add(pc);

        await _context.SaveChangesAsync();

        return MapToDto(pc);
    }

    public async Task<PcDto?> UpdateAsync(int id, UpdatePcDto dto)
    {
        var pc = await _context.Pcs.FirstOrDefaultAsync(e => e.Id == id);

        if (pc is null)
        {
            return null;
        }

        pc.Name = dto.Name!;
        pc.Weight = (double)dto.Weight!;
        pc.Warranty = (int)dto.Warranty!;
        pc.CreatedAt = (DateTime)dto.CreatedAt!;
        pc.Stock = (int)dto.Stock!;

        await _context.SaveChangesAsync();

        return MapToDto(pc);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var pc = await _context.Pcs
            .Include(e => e.PcComponents)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (pc is null)
        {
            return false;
        }

        _context.Pcs.Remove(pc);

        await _context.SaveChangesAsync();

        return true;
    }

    private static PcDto MapToDto(Pc pc)
    {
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
}