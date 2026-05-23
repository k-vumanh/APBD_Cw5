namespace APBD_Cw5.Services;
using APBD_Cw5.DTOs;

public interface IPcService
{
    Task<IEnumerable<PcDto>> GetAllAsync();
    Task<PcWithComponentsDto?> GetByIdWithComponentsAsync(int id);
    Task<PcDto> CreateAsync(PcCreateUpdateDto dto);
    Task<bool> UpdateAsync(int id, PcCreateUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}