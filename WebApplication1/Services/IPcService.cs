using WebApplication1.DTOs;

namespace WebApplication1.Services;

public interface IPcService
{
    Task<List<PcDto>> GetAllAsync();

    Task<PcWithComponentsDto?> GetByIdWithComponentsAsync(int id);

    Task<PcDto> CreateAsync(CreatePcDto dto);

    Task<PcDto?> UpdateAsync(int id, UpdatePcDto dto);

    Task<bool> DeleteAsync(int id);
}