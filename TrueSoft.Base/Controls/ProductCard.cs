using System;
using System.Drawing;
using System.Windows.Forms;
using TrueSoft.Models;

public class ProductCard : Panel
{
    private Label _nameLabel = null;
    private Label _priceLabel = null;
    private Label _stockLabel = null;
    private Label _descriptionLabel = null;
    private Product _product;

    public event EventHandler EditRequested;
    public event EventHandler DeleteRequested;

    public Product Product
    {
        get => _product;
        set
        {
            _product = value;
            UpdateDisplay();
        }
    }

    public ProductCard()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        SuspendLayout();

        // Card styling
        BorderStyle = BorderStyle.FixedSingle;
        BackColor = Color.White;
        Padding = new Padding(10);
        Height = 140;

        // Name Label
        _nameLabel = new Label
        {
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = Color.FromArgb(0, 120, 215),
            AutoSize = true,
            Location = new Point(10, 10)
        };

        // Price Label
        _priceLabel = new Label
        {
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(0, 150, 0),
            AutoSize = true,
            Location = new Point(10, 35)
        };

        // Stock Label
        _stockLabel = new Label
        {
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.DarkGray,
            AutoSize = true,
            Location = new Point(10, 60)
        };

        // Description Label
        _descriptionLabel = new Label
        {
            Font = new Font("Segoe UI", 9F),
            ForeColor = Color.Black,
            Location = new Point(10, 80),
            Width = 250,
            Height = 40,
            AutoEllipsis = true
        };

        // Edit Button
        var editButton = new Button
        {
            Text = "Edit",
            Width = 60,
            Height = 25,
            Location = new Point(270, 10),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(0, 120, 215),
            ForeColor = Color.White
        };
        editButton.FlatAppearance.BorderSize = 0;
        editButton.Click += (s, e) => EditRequested?.Invoke(this, EventArgs.Empty);

        // Delete Button
        var deleteButton = new Button
        {
            Text = "Delete",
            Width = 60,
            Height = 25,
            Location = new Point(270, 40),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(200, 0, 0),
            ForeColor = Color.White
        };
        deleteButton.FlatAppearance.BorderSize = 0;
        deleteButton.Click += (s, e) => DeleteRequested?.Invoke(this, EventArgs.Empty);

        Controls.AddRange(new Control[] 
        { 
            _nameLabel, 
            _priceLabel, 
            _stockLabel, 
            _descriptionLabel,
            editButton,
            deleteButton
        });

        ResumeLayout(false);
    }

    private void UpdateDisplay()
    {
        if (_product == null)
            return;

        _nameLabel.Text = _product.Name;
        _priceLabel.Text = $"${_product.Price:F2}";
        _stockLabel.Text = $"Stock: {_product.Stock} units";
        _descriptionLabel.Text = _product.Description;

        // Update stock label color based on availability
        _stockLabel.ForeColor = _product.Stock > 10 
            ? Color.FromArgb(0, 150, 0) 
            : _product.Stock > 0 
                ? Color.Orange 
                : Color.Red;
    }
}
