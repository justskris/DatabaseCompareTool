#!/bin/bash
echo "Building Database Compare Tool (.NET 10.0)..."
dotnet restore
dotnet build --verbosity minimal

if [ $? -eq 0 ]; then
    echo "✅ Build successful!"
    echo ""
    echo "To run: cd src/DatabaseCompare.UI && dotnet run"
else
    echo "❌ Build failed!"
    exit 1
fi