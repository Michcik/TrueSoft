using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;


/// <summary>
/// Abstract base controller providing common functionality for all controllers
/// </summary>
public abstract class BaseController : IDisposable
{
    private bool _disposed;
    protected readonly List<IDisposable> _disposables = new List<IDisposable>();

    /// <summary>
    /// Executes an async action with automatic error handling and logging
    /// </summary>
    protected async Task ExecuteAsync(Func<Task> action, string operationName = null)
    {
        try
        {
            LogOperation($"Starting: {operationName ?? "Operation"}");
            var stopwatch = Stopwatch.StartNew();
            
            await action();
            
            stopwatch.Stop();
            LogOperation($"Completed: {operationName ?? "Operation"} in {stopwatch.ElapsedMilliseconds}ms");
        }
        catch (Exception ex)
        {
            LogError($"Error in {operationName ?? "Operation"}", ex);
            HandleException(ex, operationName);
        }
    }

    /// <summary>
    /// Executes an async action with return value, with automatic error handling
    /// </summary>
    protected async Task<T> ExecuteAsync<T>(Func<Task<T>> action, string operationName = null)
    {
        try
        {
            LogOperation($"Starting: {operationName ?? "Operation"}");
            var stopwatch = Stopwatch.StartNew();
            
            var result = await action();
            
            stopwatch.Stop();
            LogOperation($"Completed: {operationName ?? "Operation"} in {stopwatch.ElapsedMilliseconds}ms");
            
            return result;
        }
        catch (Exception ex)
        {
            LogError($"Error in {operationName ?? "Operation"}", ex);
            HandleException(ex, operationName);
            return default;
        }
    }

    /// <summary>
    /// Shows error message to user - can be overridden for custom behavior
    /// </summary>
    protected virtual void ShowError(string message)
    {
        MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    /// <summary>
    /// Shows success message to user - can be overridden for custom behavior
    /// </summary>
    protected virtual void ShowSuccess(string message)
    {
        MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    /// <summary>
    /// Shows warning message to user - can be overridden for custom behavior
    /// </summary>
    protected virtual void ShowWarning(string message)
    {
        MessageBox.Show(message, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    /// <summary>
    /// Asks user for confirmation
    /// </summary>
    protected virtual bool Confirm(string message, string title = "Confirm")
    {
        return MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) 
            == DialogResult.Yes;
    }

    /// <summary>
    /// Logs operation - can be extended to write to file or logging service
    /// </summary>
    protected virtual void LogOperation(string message)
    {
        Debug.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [INFO] {GetType().Name}: {message}");
    }

    /// <summary>
    /// Logs error - can be extended to write to file or logging service
    /// </summary>
    protected virtual void LogError(string message, Exception exception = null)
    {
        Debug.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [ERROR] {GetType().Name}: {message}");
        if (exception != null)
        {
            Debug.WriteLine($"Exception: {exception}");
        }
    }

    /// <summary>
    /// Logs warning - can be extended to write to file or logging service
    /// </summary>
    protected virtual void LogWarning(string message)
    {
        Debug.WriteLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [WARN] {GetType().Name}: {message}");
    }

    /// <summary>
    /// Handles exceptions - can be overridden for custom error handling
    /// </summary>
    protected virtual void HandleException(Exception ex, string context = null)
    {
        var message = context != null 
            ? $"An error occurred during {context}: {ex.Message}"
            : $"An error occurred: {ex.Message}";

        ShowError(message);
    }

    /// <summary>
    /// Validates an object and shows error if validation fails
    /// </summary>
    protected bool ValidateAndShowError<T>(T obj, Func<T, (bool isValid, string errorMessage)> validator)
    {
        var (isValid, errorMessage) = validator(obj);
        if (!isValid)
        {
            ShowError(errorMessage);
        }
        return isValid;
    }

    /// <summary>
    /// Registers a disposable object to be disposed when controller is disposed
    /// </summary>
    protected void RegisterDisposable(IDisposable disposable)
    {
        _disposables.Add(disposable);
    }

    /// <summary>
    /// Initializes the controller - override in derived classes
    /// </summary>
    public virtual Task InitializeAsync()
    {
        LogOperation("Controller initialized");
        return Task.CompletedTask;
    }

    /// <summary>
    /// Performs cleanup - override in derived classes for custom cleanup
    /// </summary>
    protected virtual void Cleanup()
    {
        // Override in derived classes if needed
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
            return;

        if (disposing)
        {
            Cleanup();
            
            foreach (var disposable in _disposables)
            {
                try
                {
                    disposable?.Dispose();
                }
                catch (Exception ex)
                {
                    LogError("Error disposing resource", ex);
                }
            }
            
            _disposables.Clear();
        }

        _disposed = true;
    }
}
