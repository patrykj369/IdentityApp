# IdentityApp (.NET 8, ASP.NET Core, Razor Pages)

## Funkcjonalności
- Rejestracja użytkownika
- Logowanie/wylogowanie
- Lista zarejestrowanych użytkowników (tylko dla zalogowanych)

## Uruchomienie lokalne
1. Skonfiguruj connection string w `appsettings.json` (sekcja `ConnectionStrings:DefaultConnection`).
2. Przygotuj bazę danych SQL Server (np. lokalnie lub w Azure SQL).
3. W terminalu:
   ```powershell
   dotnet restore
   dotnet tool install --global dotnet-ef # jeśli nie masz zainstalowanego
   dotnet ef migrations add InitialIdentity
   dotnet ef database update
   dotnet run
   ```
4. Otwórz przeglądarkę: [https://localhost:5001](https://localhost:5001)

## Wdrożenie na Azure Web App Linux
1. Wykonaj publikację:
   ```powershell
   dotnet publish -c Release -o ./publish
   ```
2. Wgraj zawartość folderu `./publish` do App Service (np. przez FTP, GitHub Actions, Azure CLI).
3. W Azure Portal, w konfiguracji App Service, dodaj ustawienie aplikacji:
   - Nazwa: `ConnectionStrings__DefaultConnection`
   - Wartość: Twój connection string do Azure SQL

Aplikacja automatycznie pobierze connection string z Application Settings na Azure, a lokalnie z `appsettings.json`.

## Pakiety
- Microsoft.AspNetCore.Identity.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.SqlServer
- Microsoft.EntityFrameworkCore.Tools

## Struktura kluczowych plików
- Program.cs
- appsettings.json
- Data/ApplicationDbContext.cs
- Models/ApplicationUser.cs
- Pages/Account/Register.cshtml (+ .cs)
- Pages/Account/Login.cshtml (+ .cs)
- Pages/Account/Logout.cshtml (+ .cs)
- Pages/Users.cshtml (+ .cs)
- Pages/Shared/_Layout.cshtml

## Uwagi
- Hasła są przechowywane wyłącznie przez Identity (hashowane, bezpieczne).
- Obsługa błędów rejestracji/logowania z czytelnymi komunikatami.
- Brak zależności od Windows – działa na Linux (Azure App Service Linux).
