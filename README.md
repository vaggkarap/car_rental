## Backend (ASP.NET Core + PostgreSQL)

1. Εγκατάσταση: .NET SDK, Docker Desktop.
2. Βάση: `copy .env.example .env`, ορισμός κωδικού στο `.env`, και `docker compose up -d`.
3. Connection string (μία φορά): στο `backend/CarRental.Api` τρέξε
   `dotnet user-secrets init` και
   `dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=carrental;Username=carrental;Password=<ο κωδικός του .env>"`
4. Εκτέλεση: `dotnet run --project backend/CarRental.Api --launch-profile http`, και άνοιγμα του `http://localhost:5080/swagger`.
