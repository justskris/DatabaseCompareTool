# Database Compare Tool (.NET 10.0)

A cross-platform desktop application for comparing and synchronizing database schemas.

## Features
- Compare schemas between SQL Server, MySQL, PostgreSQL
- Generate synchronization scripts (CREATE/ALTER/DROP)
- Data comparison between tables
- Cross-platform (Windows, macOS, Linux)
- Visual comparison with color coding

## Prerequisites
- .NET 10.0 SDK
- Visual Studio 2022+ or VS Code

## Quick Start
```bash
# Clone repository
git clone https://github.com/YOUR_USERNAME/DatabaseCompareTool.git
cd DatabaseCompareTool

# Restore packages
dotnet restore

# Build solution
dotnet build

# Run application
cd src/DatabaseCompare.UI
dotnet run