
using System;
using System.Drawing;
using System.Windows.Forms;

public class SearchBox : UserControl
{
    private TextBox _textBox = null;
    private Button _searchButton = null;
    private Button _clearButton = null;

    public event EventHandler<string> SearchRequested;
    public event EventHandler ClearRequested;

    public string SearchText
    {
        get => _textBox?.Text ?? string.Empty;
        set
        {
            if (_textBox != null)
                _textBox.Text = value;
        }
    }

    public SearchBox()
    {
        InitializeComponent();
    }

    private void InitializeComponent()
    {
        SuspendLayout();

        // TextBox
        _textBox = new TextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 10F),
        };
        
        _textBox.KeyDown += TextBox_KeyDown;

        // Search Button
        _searchButton = new Button
        {
            Text = "🔍",
            Dock = DockStyle.Right,
            Width = 40,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(0, 120, 215),
            ForeColor = Color.White
        };
        _searchButton.FlatAppearance.BorderSize = 0;
        _searchButton.Click += SearchButton_Click;

        // Clear Button
        _clearButton = new Button
        {
            Text = "✕",
            Dock = DockStyle.Right,
            Width = 40,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(100, 100, 100),
            ForeColor = Color.White
        };
        _clearButton.FlatAppearance.BorderSize = 0;
        _clearButton.Click += ClearButton_Click;

        Controls.Add(_textBox);
        Controls.Add(_clearButton);
        Controls.Add(_searchButton);

        Height = 30;
        BorderStyle = BorderStyle.FixedSingle;

        ResumeLayout(false);
    }

    private void TextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            PerformSearch();
        }
    }

    private void SearchButton_Click(object sender, EventArgs e)
    {
        PerformSearch();
    }

    private void ClearButton_Click(object sender, EventArgs e)
    {
        _textBox.Clear();
        ClearRequested?.Invoke(this, EventArgs.Empty);
    }

    private void PerformSearch()
    {
        SearchRequested?.Invoke(this, _textBox.Text);
    }
}
