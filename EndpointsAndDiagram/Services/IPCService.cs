using EndpointsAndDiagram.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EndpointsAndDiagram.Services
{
    public interface IPCService
    {
        Task<IEnumerable<PCDto>> GetAllPCsAsync();
        Task<PCWithComponentsDto?> GetPCWithComponentsAsync(int id);
        Task<PCDto> CreatePCAsync(PCRequestDto request);
        Task<bool> UpdatePCAsync(int id, PCRequestDto request);
        Task<bool> DeletePCAsync(int id);
    }
}