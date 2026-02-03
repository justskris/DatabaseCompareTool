using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DatabaseCompare.Core.Models;

namespace DatabaseCompare.UI.ViewModels;

public partial class MainViewModel : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<ConnectionInfo> _connections = new();
    
    [ObservableProperty]
    private ConnectionInfo? _selectedConnection;
    
    [ObservableProperty]
    private ConnectionInfo? _sourceConnection;
    
    [ObservableProperty]
    private ConnectionInfo? _targetConnection;
    
    [ObservableProperty]
    private string _statusMessage = "Ready";
    
    [ObservableProperty]
    private bool _isBusy;
    
    public IAsyncRelayCommand CompareCommand { get; }
    public IRelayCommand AddConnectionCommand { get; }
    
    public MainViewModel()
    {
        CompareCommand = new AsyncRelayCommand(CompareSchemasAsync,
            () => SourceConnection != null && TargetConnection != null && !IsBusy);
        
        AddConnectionCommand = new RelayCommand(AddConnection);
        
        LoadSampleData();
    }
    
    private void LoadSampleData()
    {
        Connections.Add(new ConnectionInfo
        {
            Name = "Local SQL Server",
            DatabaseType = DatabaseType.SqlServer,
            Server = "localhost",
            Database = "master",
            UseWindowsAuth = true
        });
        
        Connections.Add(new ConnectionInfo
        {
            Name = "Local MySQL",
            DatabaseType = DatabaseType.MySql,
            Server = "localhost",
            Database = "test",
            Username = "root",
            Port = 3306
        });
    }
    
    private void AddConnection()
    {
        Connections.Add(new ConnectionInfo
        {
            Name = "New Connection",
            DatabaseType = DatabaseType.SqlServer
        });
    }
    
    private async Task CompareSchemasAsync()
    {
        IsBusy = true;
        StatusMessage = "Comparing schemas...";
        
        try
        {
            await Task.Delay(2000); // Simulate work
            StatusMessage = "Comparison complete!";
        }
        finally
        {
            IsBusy = false;
        }
    }
}