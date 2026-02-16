using System;
using System.Collections.Generic;
using TrueSoft.Models;


public interface IProductListView
{
    event EventHandler LoadRequested;
    event EventHandler<string> SearchRequested;
    event EventHandler AddRequested;
    event EventHandler<Product> EditRequested;
    event EventHandler<Product> DeleteRequested;
    event EventHandler RefreshRequested;

    void DisplayProducts(IEnumerable<Product> products);
    void ShowLoading(bool isLoading);
    void ShowError(string message);
    void ShowSuccess(string message);
    bool ConfirmDelete(string message);
    Product ShowProductDialog(Product product);
}
