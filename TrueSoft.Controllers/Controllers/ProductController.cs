using System;
using System.Threading.Tasks;
using TrueSoft.Models;

public class ProductController : BaseController
{
    private readonly IProductService _productService;
    private readonly IProductListView _view;

    public ProductController(IProductService productService, IProductListView view)
    {
        _productService = productService;
        _view = view;

        // Wire up view events
        _view.LoadRequested += OnLoadRequested;
        _view.SearchRequested += OnSearchRequested;
        _view.AddRequested += OnAddRequested;
        _view.EditRequested += OnEditRequested;
        _view.DeleteRequested += OnDeleteRequested;
        _view.RefreshRequested += OnRefreshRequested;
    }

    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();
        await LoadProductsAsync();
        await Task.CompletedTask;
    }

    protected override void Cleanup()
    {
        // Unsubscribe from events to prevent memory leaks
        _view.LoadRequested -= OnLoadRequested;
        _view.SearchRequested -= OnSearchRequested;
        _view.AddRequested -= OnAddRequested;
        _view.EditRequested -= OnEditRequested;
        _view.DeleteRequested -= OnDeleteRequested;
        _view.RefreshRequested -= OnRefreshRequested;
        
        base.Cleanup();
    }

    private async void OnLoadRequested(object sender, EventArgs e)
    {
        await ExecuteAsync(() => LoadProductsAsync(), "Load Products");
    }

    private async void OnSearchRequested(object sender, string searchTerm)
    {
        await ExecuteAsync(async () =>
        {
            var products = await _productService.SearchProductsAsync(searchTerm);
            _view.DisplayProducts(products);
        }, "Search Products");
    }

    private async void OnAddRequested(object sender, EventArgs e)
    {
        await ExecuteAsync(async () =>
        {
            var product = _view.ShowProductDialog(null);
            if (product == null)
                return;

            if (!await _productService.ValidateProductAsync(product, out var errorMessage))
            {
                ShowError(errorMessage);
                return;
            }

            await _productService.CreateProductAsync(product);
            ShowSuccess("Product created successfully!");
            await LoadProductsAsync();
        }, "Add Product");
    }

    private async void OnEditRequested(object sender, Product product)
    {
        await ExecuteAsync(async () =>
        {
            var updatedProduct = _view.ShowProductDialog(product);
            if (updatedProduct == null)
                return;

            if (!await _productService.ValidateProductAsync(updatedProduct, out var errorMessage))
            {
                ShowError(errorMessage);
                return;
            }

            await _productService.UpdateProductAsync(updatedProduct);
            ShowSuccess("Product updated successfully!");
            await LoadProductsAsync();
        }, "Edit Product");
    }

    private async void OnDeleteRequested(object sender, Product product)
    {
        await ExecuteAsync(async () =>
        {
            if (!Confirm($"Are you sure you want to delete '{product.Name}'?", "Confirm Delete"))
                return;

            await _productService.DeleteProductAsync(product.Id);
            ShowSuccess("Product deleted successfully!");
            await LoadProductsAsync();
        }, "Delete Product");
    }

    private async void OnRefreshRequested(object sender, EventArgs e)
    {
        await ExecuteAsync(() => LoadProductsAsync(), "Refresh Products");
    }

    private async Task LoadProductsAsync()
    {
        _view.ShowLoading(true);
        try
        {
            var products = await _productService.GetAllProductsAsync();
            _view.DisplayProducts(products);
        }
        finally
        {
            _view.ShowLoading(false);
        }
    }

    // Override base class methods for custom behavior
    protected override void ShowSuccess(string message)
    {
        _view.ShowSuccess(message);
    }

    protected override void ShowError(string message)
    {
        _view.ShowError(message);
    }
}
