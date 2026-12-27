using System.Collections.Generic;
using System.Threading.Tasks;
using MormorDagnysBageri.DTOs;

namespace MormorDagnysBageri.Services;

public interface ISupplierService
{
    Task<List<SupplierDto>> GetAllAsync();
    Task AddAsync(SupplierDto supplier);
    Task DeleteAsync(int supplierId);
}
