using System;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;


/// <summary>
/// Abstract base form providing common functionality for all forms
/// </summary>
public abstract class BaseForm : Form
{
    private Panel _loadingPanel;
    private Label _statusLabel;
    protected readonly Color PrimaryColor = Color.FromArgb(0, 120, 215);
    protected readonly Color SuccessColor = Color.FromArgb(0, 150, 0);
    protected readonly Color DangerColor = Color.FromArgb(200, 0, 0);
    protected readonly Color WarningColor = Color.FromArgb(255, 140, 0);
    protected readonly Color BackgroundColor = Color.FromArgb(240, 240, 240);

    protected BaseForm()
    {
        InitializeBaseComponents();
        ApplyDefaultStyling();
    }

    /// <summary>
    /// Initializes base components like loading panel
    /// </summary>
    private void InitializeBaseComponents()
    {
        // Status bar at the bottom
        var statusBar = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 30,
            BackColor = Color.FromArgb(230, 230, 230),
            Name = "StatusBar"
        };

        _statusLabel = new Label
        {
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(10, 0, 0, 0),
            Text = "Ready",
            Name = "StatusLabel"
        };

        statusBar.Controls.Add(_statusLabel);

        // Loading panel overlay
        _loadingPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(200, 255, 255, 255),
            Visible = false,
            Name = "LoadingPanel"
        };

        var loadingLabel = new Label
        {
            Text = "Loading...",
            Font = new Font("Segoe UI", 14F),
            AutoSize = true,
            ForeColor = PrimaryColor,
            Name = "LoadingLabel"
        };

        _loadingPanel.Resize += (s, e) =>
        {
            if (loadingLabel != null)
            {
                loadingLabel.Location = new Point(
                    (_loadingPanel.Width - loadingLabel.Width) / 2,
                    (_loadingPanel.Height - loadingLabel.Height) / 2
                );
            }
        };

        _loadingPanel.Controls.Add(loadingLabel);
    }

    /// <summary>
    /// Applies default styling to the form
    /// </summary>
    protected virtual void ApplyDefaultStyling()
    {
        BackColor = Color.White;
        Font = new Font("Segoe UI", 9F);
        StartPosition = FormStartPosition.CenterScreen;
    }

    /// <summary>
    /// Must be called after all controls are added to properly set up loading overlay
    /// </summary>
    protected void FinalizeBaseComponents()
    {
        var statusBar = Controls.Find("StatusBar", true).FirstOrDefault();
        if (statusBar != null && _loadingPanel != null)
        {
            Controls.Add(_loadingPanel);
            _loadingPanel.BringToFront();
        }
    }

    /// <summary>
    /// Shows or hides the loading overlay
    /// </summary>
    public virtual void ShowLoading(bool isLoading)
    {
        if (InvokeRequired)
        {
            Invoke(new Action(() => ShowLoading(isLoading)));
            return;
        }

        if (_loadingPanel != null)
        {
            _loadingPanel.Visible = isLoading;
            if (isLoading)
                _loadingPanel.BringToFront();
        }
    }

    /// <summary>
    /// Updates the status bar text
    /// </summary>
    public virtual void SetStatus(string message)
    {
        if (InvokeRequired)
        {
            Invoke(new Action(() => SetStatus(message)));
            return;
        }

        if (_statusLabel != null)
            _statusLabel.Text = message;
    }

    /// <summary>
    /// Shows an error message
    /// </summary>
    public virtual void ShowError(string message)
    {
        MessageBox.Show(this, message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        SetStatus($"Error: {message}");
    }

    /// <summary>
    /// Shows a success message
    /// </summary>
    public virtual void ShowSuccess(string message)
    {
        SetStatus(message);
        
        // Auto-clear status after 3 seconds
        Task.Delay(3000).ContinueWith(_ =>
        {
            if (!IsDisposed)
                Invoke(new Action(() => SetStatus("Ready")));
        });
    }

    /// <summary>
    /// Shows a warning message
    /// </summary>
    public virtual void ShowWarning(string message)
    {
        MessageBox.Show(this, message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        SetStatus($"Warning: {message}");
    }

    /// <summary>
    /// Shows an info message
    /// </summary>
    public virtual void ShowInfo(string message)
    {
        MessageBox.Show(this, message, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    /// <summary>
    /// Asks user for confirmation
    /// </summary>
    public virtual bool ConfirmDelete(string message)
    {
        return MessageBox.Show(this, message, "Confirm Delete",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }

    /// <summary>
    /// Asks user for yes/no confirmation
    /// </summary>
    public virtual bool Confirm(string message, string title = "Confirm")
    {
        return MessageBox.Show(this, message, title,
            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }

    /// <summary>
    /// Creates a styled button
    /// </summary>
    protected Button CreateStyledButton(string text, Color backColor, int width = 100, int height = 35)
    {
        var button = new Button
        {
            Text = text,
            Width = width,
            Height = height,
            FlatStyle = FlatStyle.Flat,
            BackColor = backColor,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        
        // Add hover effect
        button.MouseEnter += (s, e) => button.BackColor = ControlPaint.Light(backColor, 0.1f);
        button.MouseLeave += (s, e) => button.BackColor = backColor;
        
        return button;
    }

    /// <summary>
    /// Creates a primary button
    /// </summary>
    protected Button CreatePrimaryButton(string text, int width = 100, int height = 35)
    {
        return CreateStyledButton(text, PrimaryColor, width, height);
    }

    /// <summary>
    /// Creates a success button
    /// </summary>
    protected Button CreateSuccessButton(string text, int width = 100, int height = 35)
    {
        return CreateStyledButton(text, SuccessColor, width, height);
    }

    /// <summary>
    /// Creates a danger button
    /// </summary>
    protected Button CreateDangerButton(string text, int width = 100, int height = 35)
    {
        return CreateStyledButton(text, DangerColor, width, height);
    }

    /// <summary>
    /// Creates a styled label
    /// </summary>
    protected Label CreateLabel(string text, float fontSize = 10F, FontStyle style = FontStyle.Regular)
    {
        return new Label
        {
            Text = text,
            Font = new Font("Segoe UI", fontSize, style),
            AutoSize = true
        };
    }

    /// <summary>
    /// Creates a styled text box
    /// </summary>
    protected TextBox CreateTextBox(int width = 300)
    {
        return new TextBox
        {
            Width = width,
            Font = new Font("Segoe UI", 10F),
            BorderStyle = BorderStyle.FixedSingle
        };
    }

    /// <summary>
    /// Creates a styled panel
    /// </summary>
    protected Panel CreatePanel(DockStyle dock = DockStyle.None, int padding = 10)
    {
        return new Panel
        {
            Dock = dock,
            Padding = new Padding(padding),
            BackColor = Color.White
        };
    }

    /// <summary>
    /// Executes an action safely with error handling
    /// </summary>
    protected async Task ExecuteSafeAsync(Func<Task> action, string operationName = null)
    {
        try
        {
            ShowLoading(true);
            await action();
        }
        catch (Exception ex)
        {
            ShowError($"Error during {operationName ?? "operation"}: {ex.Message}");
        }
        finally
        {
            ShowLoading(false);
        }
    }

    /// <summary>
    /// Validates form and shows error if invalid
    /// </summary>
    protected bool ValidateAndShowError(Func<string> validator)
    {
        var errorMessage = validator();
        if (!string.IsNullOrEmpty(errorMessage))
        {
            ShowError(errorMessage);
            return false;
        }
        return true;
    }

    /// <summary>
    /// Called when form is being initialized - override in derived classes
    /// </summary>
    protected virtual void OnFormInitialize()
    {
        // Override in derived classes
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        OnFormInitialize();
    }
}
