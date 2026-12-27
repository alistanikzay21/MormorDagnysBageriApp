using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MormorDagnysBageri.DTOs;
using MormorDagnysBageri.Services;

namespace MormorDagnysBageri.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly ISupplierService _supplierService;
    private readonly IIngredientService _ingredientService;

    public ObservableCollection<SupplierDto> Suppliers { get; } = new();
    public ObservableCollection<IngredientDto> Ingredients { get; } = new();

    [ObservableProperty]
    public partial string Greeting { get; set; } = "Mormor Dagnys Bageri";

    [ObservableProperty]
    public partial string StatusMessage { get; set; } = "Klicka på Hämta data.";

    [ObservableProperty]
    public partial string SupplierName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string SupplierAddress { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string SupplierContactPerson { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string SupplierPhone { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string SupplierEmail { get; set; } = string.Empty;

    [ObservableProperty]
    public partial SupplierDto? SelectedSupplier { get; set; }

    [ObservableProperty]
    public partial string IngredientName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string IngredientArticleNumber { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string IngredientPrice { get; set; } = string.Empty;

    [ObservableProperty]
    public partial SupplierDto? SelectedIngredientSupplier { get; set; }

    [ObservableProperty]
    public partial IngredientDto? SelectedIngredient { get; set; }

    [ObservableProperty]
    public partial string NewIngredientPrice { get; set; } = string.Empty;

    [ObservableProperty]
    public partial SupplierDto? SelectedNewSupplier { get; set; }

    public MainViewModel(
        ISupplierService supplierService,
        IIngredientService ingredientService)
    {
        _supplierService = supplierService;
        _ingredientService = ingredientService;
    }

    [RelayCommand]
    private async Task LoadDataAsync()
    {
        try
        {
            StatusMessage = "Hämtar data...";

            Suppliers.Clear();
            Ingredients.Clear();

            var suppliers = await _supplierService.GetAllAsync();
            var ingredients = await _ingredientService.GetAllAsync();

            foreach (var supplier in suppliers)
            {
                Suppliers.Add(supplier);
            }

            foreach (var ingredient in ingredients)
            {
                Ingredients.Add(ingredient);
            }

            StatusMessage = $"Hämtat {Suppliers.Count} leverantörer och {Ingredients.Count} råvaror.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Fel vid hämtning: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task AddSupplierAsync()
    {
        if (string.IsNullOrWhiteSpace(SupplierName) ||
            string.IsNullOrWhiteSpace(SupplierAddress) ||
            string.IsNullOrWhiteSpace(SupplierContactPerson) ||
            string.IsNullOrWhiteSpace(SupplierPhone) ||
            string.IsNullOrWhiteSpace(SupplierEmail))
        {
            StatusMessage = "Fyll i alla fält för leverantören.";
            return;
        }

        try
        {
            var supplier = new SupplierDto
            {
                Name = SupplierName,
                Address = SupplierAddress,
                ContactPerson = SupplierContactPerson,
                Phone = SupplierPhone,
                Email = SupplierEmail
            };

            await _supplierService.AddAsync(supplier);

            SupplierName = string.Empty;
            SupplierAddress = string.Empty;
            SupplierContactPerson = string.Empty;
            SupplierPhone = string.Empty;
            SupplierEmail = string.Empty;

            await LoadDataAsync();

            StatusMessage = "Leverantören har lagts till!";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Fel vid tillägg: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task DeleteSupplierAsync()
    {
        if (SelectedSupplier == null)
        {
            StatusMessage = "Markera en leverantör först.";
            return;
        }

        try
        {
            int supplierId = SelectedSupplier.SupplierID;

            await _supplierService.DeleteAsync(supplierId);

            SelectedSupplier = null;

            await LoadDataAsync();

            StatusMessage = "Leverantören har tagits bort!";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Fel vid borttagning: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task AddIngredientAsync()
    {
        if (string.IsNullOrWhiteSpace(IngredientName) ||
            string.IsNullOrWhiteSpace(IngredientArticleNumber) ||
            string.IsNullOrWhiteSpace(IngredientPrice))
        {
            StatusMessage = "Fyll i alla fält för råvaran.";
            return;
        }

        if (SelectedIngredientSupplier == null)
        {
            StatusMessage = "Välj en leverantör för råvaran.";
            return;
        }

        if (!decimal.TryParse(
                IngredientPrice,
                System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.CurrentCulture,
                out decimal price) || price <= 0)
        {
            StatusMessage = "Ange ett giltigt pris som är större än 0.";
            return;
        }

        try
        {
            var ingredient = new IngredientDto
            {
                Name = IngredientName,
                SupplierID = SelectedIngredientSupplier.SupplierID,
                ArticleNumber = IngredientArticleNumber,
                PricePerKg = price
            };

            await _ingredientService.AddAsync(ingredient);

            IngredientName = string.Empty;
            IngredientArticleNumber = string.Empty;
            IngredientPrice = string.Empty;
            SelectedIngredientSupplier = null;

            await LoadDataAsync();

            StatusMessage = "Råvaran har lagts till!";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Fel vid tillägg av råvara: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task UpdateIngredientPriceAsync()
    {
        if (SelectedIngredient == null)
        {
            StatusMessage = "Markera en råvara först.";
            return;
        }

        if (SelectedIngredient.SupplierIngredientID == null)
        {
            StatusMessage = "Råvaran saknar en leverantörskoppling.";
            return;
        }

        if (!decimal.TryParse(
                NewIngredientPrice,
                System.Globalization.NumberStyles.Number,
                System.Globalization.CultureInfo.CurrentCulture,
                out decimal price) || price <= 0)
        {
            StatusMessage = "Ange ett giltigt pris som är större än 0.";
            return;
        }

        try
        {
            await _ingredientService.UpdatePriceAsync(
                SelectedIngredient.SupplierIngredientID.Value,
                price);

            NewIngredientPrice = string.Empty;

            await LoadDataAsync();

            StatusMessage = "Råvarans pris har uppdaterats!";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Fel vid prisändring: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task UpdateIngredientSupplierAsync()
    {
        if (SelectedIngredient == null)
        {
            StatusMessage = "Markera en råvara först.";
            return;
        }

        if (SelectedIngredient.SupplierIngredientID == null)
        {
            StatusMessage = "Råvaran saknar en leverantörskoppling.";
            return;
        }

        if (SelectedNewSupplier == null)
        {
            StatusMessage = "Välj en ny leverantör.";
            return;
        }

        try
        {
            await _ingredientService.UpdateSupplierAsync(
                SelectedIngredient.SupplierIngredientID.Value,
                SelectedNewSupplier.SupplierID);

            SelectedNewSupplier = null;

            await LoadDataAsync();

            StatusMessage = "Råvarans leverantör har uppdaterats!";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Fel vid byte av leverantör: {ex.Message}";
        }
    }
}