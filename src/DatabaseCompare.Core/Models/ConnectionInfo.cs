using System.Text.Json.Serialization;

namespace DatabaseCompare.Core.Models;

public enum DatabaseType
{
    SqlServer,
    MySql,
    PostgreSQL,
    Oracle,
    SQLite
}

public class ConnectionInfo
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public DatabaseType DatabaseType { get; set; }
    public string Server { get; set; } = string.Empty;
    public string Database { get; set; } = string.Empty;
    public int Port { get; set; }
    public string Username { get; set; } = string.Empty;
    
    [JsonIgnore]
    public string Password { get; set; } = string.Empty;
    
    public bool UseWindowsAuth { get; set; }
    public string ConnectionString { get; set; } = string.Empty;
    public DateTime LastUsed { get; set; }
    
    public override string ToString() => $"{Name} ({DatabaseType})";
}