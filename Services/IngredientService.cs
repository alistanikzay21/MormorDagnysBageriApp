using System.Collections.Generic;
using System.Threading.Tasks;
using MormorDagnysBageri.DTOs;
using MormorDagnysBageri.Models;
using MormorDagnysBageri.Repositories;

namespace MormorDagnysBageri.Services;

public class IngredientService : IIngredientService
{
    private readonly IIngredientRepository _ingredientRepository;

    public IngredientService(IIngredientRepository ingredientRepository)
    {
        _ingredientRepository = ingredientRepository;
    }

    public async Task<List<IngredientDto>> GetAllAsync()
    {
        return await _ingredientRepository.GetAllAsync();
    }

    public async Task AddAsync(IngredientDto ingredient)
    {
        var newIngredient = new Ingredient
        {
            Name = ingredient.Name
        };

        var supplierIngredient = new SupplierIngredient
        {
            SupplierID = ingredient.SupplierID,
            ArticleNumber = ingredient.ArticleNumber,
            PricePerKg = ingredient.PricePerKg
        };

        await _ingredientRepository.AddAsync(newIngredient, supplierIngredient);
    }

    public async Task UpdatePriceAsync(int supplierIngredientId, decimal newPrice)
    {
        await _ingredientRepository.UpdatePriceAsync(
            supplierIngredientId, newPrice);
    }

    public async Task UpdateSupplierAsync(
        int supplierIngredientId, int newSupplierId)
    {
        await _ingredientRepository.UpdateSupplierAsync(
            supplierIngredientId, newSupplierId);
    }
}