namespace MormorDagnysBageri.DTOs;

public class IngredientDto
{
    public int IngredientID { get; set; }
    public int? SupplierIngredientID { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? SupplierID { get; set; }
    public string? SupplierName { get; set; }
    public string ArticleNumber { get; set; } = string.Empty;
    public decimal PricePerKg { get; set; }
}
