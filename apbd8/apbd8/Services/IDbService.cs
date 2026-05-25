using apbd8.DTOs;

namespace apbd8.Services;

public interface IDbService
{
    Task<IEnumerable<PcDto>> GetAllPcsAsync();
    Task<PcWithComponentsDto> GetPcWithComponentsByIdAsync(int id);
    Task<PcDto> AddPcAsync(AddPcDto pcDto);
    Task UpdatePcAsync(int id, UpdatePcDto pcDto);
    Task RemovePcByIdAsync(int id);
}
