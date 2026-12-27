using MormorDagnysBageri.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;
using MormorDagnysBageri.Models;

namespace MormorDagnysBageri.Repositories;

public interface IIngredientRepository
{
    Task<List<IngredientDto>> GetAllAsync();
    Task AddAsync(Ingredient ingredient, SupplierIngredient supplierIngredient);
    Task UpdatePriceAsync(int supplierIngredientId, decimal newPrice);
    Task UpdateSupplierAsync(int supplierIngredientId, int newSupplierId);
}
