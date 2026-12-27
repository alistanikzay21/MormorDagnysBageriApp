using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using MormorDagnysBageri.Repositories;
using MormorDagnysBageri.Services;
using MormorDagnysBageri.ViewModels;
using MormorDagnysBageri.Views;

namespace MormorDagnysBageri;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var supplierRepository = new SupplierRepository();
            var ingredientRepository = new IngredientRepository();

            var supplierService = new SupplierService(supplierRepository);
            var ingredientService = new IngredientService(ingredientRepository);

            desktop.MainWindow = new MainWindow
            {
                DataContext = new MainViewModel(
                    supplierService,
                    ingredientService)
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}