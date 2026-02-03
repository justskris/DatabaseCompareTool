using System.ComponentModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace DatabaseCompare.UI.ViewModels;

public abstract class ViewModelBase : ObservableObject, INotifyPropertyChanged
{
    private bool _isBusy;
    private string? _statusMessage;
    
    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }
    
    public string? StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }
    
    protected async Task ExecuteAsync(Func<Task> action, string? busyMessage = null)
    {
        try
        {
            IsBusy = true;
            StatusMessage = busyMessage ?? "Processing...";
            
            await action();
        }
        catch (Exception ex)
        {
            StatusMessage = $"Error: {ex.Message}";
            Console.WriteLine($"Error in ExecuteAsync: {ex}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}