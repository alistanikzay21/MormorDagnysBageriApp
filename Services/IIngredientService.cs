using System.Collections.Generic;
using System.Threading.Tasks;
using MormorDagnysBageri.DTOs;

namespace MormorDagnysBageri.Services;

public interface IIngredientService
{
    Task<List<IngredientDto>> GetAllAsync();
    Task AddAsync(IngredientDto ingredient);
    Task UpdatePriceAsync(int supplierIngredientId, decimal newPrice);
    Task UpdateSupplierAsync(int supplierIngredientId, int newSupplierId);
}