namespace MormorDagnysBageri.Models;

public class SupplierIngredient
{
    public int SupplierIngredientID { get; set; }
    public int? SupplierID { get; set; }
    public int IngredientID { get; set; }
    public string ArticleNumber { get; set; } = string.Empty;
    public decimal PricePerKg { get; set; }
}
