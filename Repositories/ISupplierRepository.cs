using System.Collections.Generic;
using System.Threading.Tasks;
using MormorDagnysBageri.Models;

namespace MormorDagnysBageri.Repositories;

public interface ISupplierRepository
{
    Task<List<Supplier>> GetAllAsync();
    Task AddAsync(Supplier supplier);
    Task DeleteAsync(int supplierId);
}