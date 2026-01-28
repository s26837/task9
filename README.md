s
## 0. Requirements

- .NET 9 SDK
- Docker (for SQL Server)
- `sqlcmd` (for database setup)
```bash
  brew install microsoft/mssql-release/mssql-tools
```
```
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.EntityFrameworkCore.Design
```

## 1. Setup

SQL Server container running with these exact settings:
```bash
docker run -e "ACCEPT_EULA=Y" \
  -e "MSSQL_SA_PASSWORD=VeryStrong!Passw0rd" \
  -p 1433:1433 \
  --name dev-sqlserver \
  -d mcr.microsoft.com/mssql/server:2022-latest
```

**Important:** The API expects:
- Port: `1433`
- User: `sa`
- Password: `VeryStrong!Passw0rd`

### 2. Setup Database

Run the setup script to create the database and tables:
```bash
chmod +x setup-db.sh
./setup-db.sh
```

### 3. Run the API
```bash
dotnet run
```

api test enpoints:

Should succeed
```
curl http://localhost:5000/api/trips
```
Should succeed
```
curl "http://localhost:5000/api/trips?page=1&pageSize=2"
```
Should succeed
```
curl "http://localhost:5000/api/trips?page=2&pageSize=2"

```
Should fail
```
curl -X DELETE http://localhost:5000/api/clients/1
```
Should succeed
```
curl -X POST http://localhost:5000/api/trips/1/clients \
  -H "Content-Type: application/json" \
  -d '{
    "FirstName": "Test",
    "LastName": "User",
    "Email": "test@example.com",
    "Telephone": "111222333",
    "Pesel": "11111111111",
    "IdTrip": 1,
    "TripName": "Warsaw Adventure",
    "PaymentDate": null
  }'
```
Should fail
```
curl -X DELETE http://localhost:5000/api/clients/999
```
Should succeed
```
curl -X POST http://localhost:5000/api/trips/1/clients \
  -H "Content-Type: application/json" \
  -d '{
    "FirstName": "Alice",
    "LastName": "Johnson",
    "Email": "alice@example.com",
    "Telephone": "555666777",
    "Pesel": "55566677788",
    "IdTrip": 1,
    "TripName": "Warsaw Adventure",
    "PaymentDate": "2026-02-20"
  }'

```
Should fail

```
curl -X POST http://localhost:5000/api/trips/2/clients \
-H "Content-Type: application/json" \
-d '{
"FirstName": "John",
"LastName": "Smith",
"Email": "different@example.com",
"Telephone": "999888777",
"Pesel": "12345678901",
"IdTrip": 2,
"TripName": "Berlin History",
"PaymentDate": null
}'
```
Should fail
```
curl -X POST http://localhost:5000/api/trips/999/clients \
  -H "Content-Type: application/json" \
  -d '{
    "FirstName": "Bob",
    "LastName": "Williams",
    "Email": "bob@example.com",
    "Telephone": "444333222",
    "Pesel": "44433322211",
    "IdTrip": 999,
    "TripName": "Nonexistent",
    "PaymentDate": null
  }'
```

`

