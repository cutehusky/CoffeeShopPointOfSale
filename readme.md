# Migrations

```powershell
dotnet ef migrations add InitialCreate --verbose --runtime win-x64
```

```powershell
dotnet ef database update --verbose --runtime win-x64
```

# Drop
```powershell
dotnet ef migrations remove --verbose --runtime win-x64
```

```powershell
dotnet ef database drop --verbose --runtime win-x64
```