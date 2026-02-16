using System;
using System.Drawing;
using System.Windows.Forms;
using TrueSoft.Models;

public partial class ProductEditForm : BaseForm
{
    private TextBox _nameTextBox = null;
    private TextBox _descriptionTextBox = null;
    private NumericUpDown _priceNumeric = null;
    private NumericUpDown _stockNumeric = null;
    private Button _saveButton = null;
    private Button _cancelButton = null;

    public Product Product { get; private set; }

    public ProductEditForm(Product product)
    {
        Product = product;
        InitializeComponent();
        LoadProduct();
    }

    private void InitializeComponent()
    {
        SuspendLayout();

        Text = Product == null ? "Add Product" : "Edit Product";
        Size = new Size(500, 400);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var y = 20;
        var labelWidth = 100;
        var controlWidth = 350;
        var spacing = 60;

        // Name
        var nameLabel = CreateLabel("Name:", 10F);
        nameLabel.Location = new Point(20, y);
        nameLabel.Width = labelWidth;

        _nameTextBox = CreateTextBox(controlWidth);
        _nameTextBox.Location = new Point(130, y);

        y += spacing;

        // Description
        var descLabel = CreateLabel("Description:", 10F);
        descLabel.Location = new Point(20, y);
        descLabel.Width = labelWidth;

        _descriptionTextBox = new TextBox
        {
            Location = new Point(130, y),
            Width = controlWidth,
            Height = 80,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Segoe UI", 10F),
            BorderStyle = BorderStyle.FixedSingle
        };

        y += 100;

        // Price
        var priceLabel = CreateLabel("Price:", 10F);
        priceLabel.Location = new Point(20, y);
        priceLabel.Width = labelWidth;

        _priceNumeric = new NumericUpDown
        {
            Location = new Point(130, y),
            Width = 150,
            DecimalPlaces = 2,
            Maximum = 999999,
            Minimum = 0,
            Font = new Font("Segoe UI", 10F)
        };

        y += spacing;

        // Stock
        var stockLabel = CreateLabel("Stock:", 10F);
        stockLabel.Location = new Point(20, y);
        stockLabel.Width = labelWidth;

        _stockNumeric = new NumericUpDown
        {
            Location = new Point(130, y),
            Width = 150,
            Maximum = 999999,
            Minimum = 0,
            Font = new Font("Segoe UI", 10F)
        };

        y += spacing + 20;

        // Buttons using BaseForm helper methods
        _saveButton = CreateSuccessButton("Save", 100, 35);
        _saveButton.Location = new Point(280, y);
        _saveButton.DialogResult = DialogResult.OK;
        _saveButton.Click += SaveButton_Click;

        _cancelButton = CreateStyledButton("Cancel", Color.FromArgb(150, 150, 150), 90, 35);
        _cancelButton.Location = new Point(390, y);
        _cancelButton.DialogResult = DialogResult.Cancel;

        Controls.AddRange(new Control[]
        {
            nameLabel, _nameTextBox,
            descLabel, _descriptionTextBox,
            priceLabel, _priceNumeric,
            stockLabel, _stockNumeric,
            _saveButton, _cancelButton
        });

        AcceptButton = _saveButton;
        CancelButton = _cancelButton;

        ResumeLayout(false);
    }

    private void LoadProduct()
    {
        if (Product == null)
            return;

        _nameTextBox.Text = Product.Name;
        _descriptionTextBox.Text = Product.Description;
        _priceNumeric.Value = Product.Price;
        _stockNumeric.Value = Product.Stock;
    }

    private void SaveButton_Click(object sender, EventArgs e)
    {
        // Use BaseForm validation helper
        if (!ValidateAndShowError(() =>
        {
            if (string.IsNullOrWhiteSpace(_nameTextBox.Text))
                return "Please enter a product name.";
            
            if (_priceNumeric.Value <= 0)
                return "Price must be greater than zero.";
            
            return null;
        }))
        {
            DialogResult = DialogResult.None;
            return;
        }

        if (Product == null)
        {
            Product = new Product();
        }

        Product.Name = _nameTextBox.Text.Trim();
        Product.Description = _descriptionTextBox.Text.Trim();
        Product.Price = _priceNumeric.Value;
        Product.Stock = (int)_stockNumeric.Value;
    }
}
