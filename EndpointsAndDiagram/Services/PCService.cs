using Microsoft.EntityFrameworkCore;
using EndpointsAndDiagram.Data;
using EndpointsAndDiagram.DTOs;
using EndpointsAndDiagram.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EndpointsAndDiagram.Services
{
    public class PCService : IPCService
    {
        private readonly AppDbContext _context;

        public PCService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PCDto>> GetAllPCsAsync()
        {
            return await _context.PCs
                .Select(p => new PCDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Weight = p.Weight,
                    Warranty = p.Warranty,
                    CreatedAt = p.CreatedAt,
                    Stock = p.Stock
                })
                .ToListAsync();
        }

        public async Task<PCWithComponentsDto?> GetPCWithComponentsAsync(int id)
        {
            var pc = await _context.PCs
                .Include(p => p.PCComponents)
                    .ThenInclude(pc => pc.Component)
                        .ThenInclude(c => c.Manufacturer)
                .Include(p => p.PCComponents)
                    .ThenInclude(pc => pc.Component)
                        .ThenInclude(c => c.Type)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pc == null) return null;

            return new PCWithComponentsDto
            {
                Id = pc.Id,
                Name = pc.Name,
                Weight = pc.Weight,
                Warranty = pc.Warranty,
                CreatedAt = pc.CreatedAt,
                Stock = pc.Stock,
                Components = pc.PCComponents.Select(c => new PCComponentItemDto
                {
                    Amount = c.Amount,
                    Component = new ComponentDetailDto
                    {
                        Code = c.Component.Code,
                        Name = c.Component.Name,
                        Description = c.Component.Description,
                        Manufacturer = new ManufacturerDto
                        {
                            Id = c.Component.Manufacturer.Id,
                            Abbreviation = c.Component.Manufacturer.Abbreviation,
                            FullName = c.Component.Manufacturer.FullName,
                            FoundationDate = c.Component.Manufacturer.FoundationDate.ToString("yyyy-MM-dd")
                        },
                        Type = new ComponentTypeDto
                        {
                            Id = c.Component.Type.Id,
                            Abbreviation = c.Component.Type.Abbreviation,
                            Name = c.Component.Type.Name
                        }
                    }
                }).ToList()
            };
        }

        public async Task<PCDto> CreatePCAsync(PCRequestDto request)
        {
            var newPc = new PC
            {
                Name = request.Name,
                Weight = request.Weight,
                Warranty = request.Warranty,
                CreatedAt = request.CreatedAt,
                Stock = request.Stock
            };

            _context.PCs.Add(newPc);
            await _context.SaveChangesAsync();

            return new PCDto
            {
                Id = newPc.Id,
                Name = newPc.Name,
                Weight = newPc.Weight,
                Warranty = newPc.Warranty,
                CreatedAt = newPc.CreatedAt,
                Stock = newPc.Stock
            };
        }

        public async Task<bool> UpdatePCAsync(int id, PCRequestDto request)
        {
            var pc = await _context.PCs.FindAsync(id);
            if (pc == null) return false;

            pc.Name = request.Name;
            pc.Weight = request.Weight;
            pc.Warranty = request.Warranty;
            pc.CreatedAt = request.CreatedAt;
            pc.Stock = request.Stock;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeletePCAsync(int id)
        {
            var pc = await _context.PCs.FindAsync(id);
            if (pc == null) return false;

            _context.PCs.Remove(pc); 
            await _context.SaveChangesAsync();
            return true;
        }
    }
}