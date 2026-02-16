using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using TrueSoft.Models;

public partial class ProductListForm : BaseForm, IProductListView
{
    private SearchBox _searchBox = null;
    private FlowLayoutPanel _productsPanel = null;
    private Button _addButton = null;
    private Button _refreshButton = null;

    public event EventHandler LoadRequested;
    public event EventHandler<string> SearchRequested;
    public event EventHandler AddRequested;
    public event EventHandler<Product> EditRequested;
    public event EventHandler<Product> DeleteRequested;
    public event EventHandler RefreshRequested;

    public ProductListForm()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        SuspendLayout();

        Text = "Product Management System";
        Size = new Size(900, 700);
        BackColor = BackgroundColor;

        // Top Panel with controls
        var topPanel = CreatePanel(DockStyle.Top);
        topPanel.Height = 80;

        // Title Label
        var titleLabel = CreateLabel("Product Management", 16F, FontStyle.Bold);
        titleLabel.ForeColor = PrimaryColor;
        titleLabel.Location = new Point(10, 10);

        // Search Box
        _searchBox = new SearchBox
        {
            Location = new Point(10, 45),
            Width = 400
        };
        _searchBox.SearchRequested += (s, term) => SearchRequested?.Invoke(this, term);
        _searchBox.ClearRequested += (s, e) => SearchRequested?.Invoke(this, string.Empty);

        // Add Button
        _addButton = CreateSuccessButton("+ Add Product", 120, 30);
        _addButton.Location = new Point(420, 45);
        _addButton.Click += (s, e) => AddRequested?.Invoke(this, EventArgs.Empty);

        // Refresh Button
        _refreshButton = CreatePrimaryButton("🔄 Refresh", 100, 30);
        _refreshButton.Location = new Point(550, 45);
        _refreshButton.Click += (s, e) => RefreshRequested?.Invoke(this, EventArgs.Empty);

        topPanel.Controls.AddRange(new Control[] 
        { 
            titleLabel, 
            _searchBox, 
            _addButton, 
            _refreshButton 
        });

        // Products Panel
        _productsPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            Padding = new Padding(10),
            BackColor = BackgroundColor
        };

        Controls.Add(_productsPanel);
        Controls.Add(topPanel);

        // Add status bar from base class
        var statusBar = Controls.Find("StatusBar", false).FirstOrDefault();
        if (statusBar != null)
        {
            Controls.Add(statusBar);
        }

        // Finalize base components (adds loading panel)
        FinalizeBaseComponents();

        Load += (s, e) => LoadRequested?.Invoke(this, EventArgs.Empty);

        ResumeLayout(false);
    }

    public void DisplayProducts(IEnumerable<Product> products)
    {
        if (InvokeRequired)
        {
            Invoke(new Action(() => DisplayProducts(products)));
            return;
        }

        _productsPanel.Controls.Clear();

        var productList = products.ToList();
        SetStatus($"Displaying {productList.Count} product(s)");

        foreach (var product in productList)
        {
            var card = new ProductCard
            {
                Product = product,
                Width = _productsPanel.ClientSize.Width - 30,
                Margin = new Padding(5)
            };

            card.EditRequested += (s, e) => EditRequested?.Invoke(this, product);
            card.DeleteRequested += (s, e) => DeleteRequested?.Invoke(this, product);

            _productsPanel.Controls.Add(card);
        }

        if (productList.Count == 0)
        {
            var emptyLabel = new Label
            {
                Text = "No products found. Click 'Add Product' to create one.",
                Font = new Font("Segoe UI", 12F),
                ForeColor = Color.Gray,
                AutoSize = true,
                Margin = new Padding(20)
            };
            _productsPanel.Controls.Add(emptyLabel);
        }
    }

    public Product ShowProductDialog(Product product)
    {
        using (var dialog = new ProductEditForm(product))
        {
            return dialog.ShowDialog() == DialogResult.OK ? dialog.Product : null;
        }
    }
}
