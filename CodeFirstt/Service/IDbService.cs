using CodeFirstt.DTO;

namespace CodeFirstt.Service;

public interface IDbService
{
    Task<List<PcResponseDTO>> GetAllPcsAsync();
    Task<PcDetailResponseDTO> GetPcWithDetailsByIdAsync(int id);
    Task AddPcAsync(PcRequestDTO dto);
    Task UpdatePcAsync(int id, PcResponseDTO dto);
    Task RemovePcByIdAsync(int id);
}

