# myapinet

ERP solution based on .NET 10 architecture, developer to the management of inventory, invoice.

## Structure

```
myapinet/
├── src/
│   ├── core/
│   │   ├── Core.Application              # Shared application layer (Swagger, middleware, base services)
│   │   ├── Core.Domain                   # Shared domain layer (base entities, repositories, constants)
│   │   └── Core.Infrastructure           # Shared infrastructure (Authorization, UserContext, Policies)
│   ├── context/
│   │   └── DataContext                   # EF Core DbContext with authentication entities
│   ├── services/
│   │   └── authentication/               # Authentication microservice
│   │       ├── Authentication.Api            # ASP.NET Core Web API
│   │       ├── Authentication.Application    # Application services, DTOs, AutoMapper
│   │       ├── Authentication.Domain         # Domain entities, interfaces, enums
│   │       └── Authentication.Infrastructure # EF Core repos, Identity, DI
│   └── tests/
│       └── authentication/
│           ├── Authentication.UnitTests        # Unit tests (120 tests)
│           └── Authentication.IntegrationTests # Integration tests (18 tests)
├── myapinet.slnx
└── README.md

```

## Projects (11 total)

| Project | Type | Target Framework |
|---------|------|------------------|
| Core.Application | Library | net10.0 |
| Core.Domain | Library | net10.0 |
| Core.Infrastructure | Library | net10.0 |
| DataContext | Library | net10.0 |
| Authentication.Api | Web API | net10.0 |
| Authentication.Application | Library | net10.0 |
| Authentication.Domain | Library | net10.0 |
| Authentication.Infrastructure | Library | net10.0 |
| Authentication.UnitTests | Test | net10.0 |
| Authentication.IntegrationTests | Test | net10.0 |

## Features

- **Authentication & Authorization**: JWT-based auth with role/claim-based policies
- **Dual Identity**: Separate Identity for BackOffice (UserBO) and Mobile (UserApp) users
- **Permission System**: Hierarchical permissions (Rule â†’ Action â†’ Role) with dynamic policies
- **Resource Ownership**: App users can only access their own resources
- **Audit Trail**: Automatic CreatedAt/CreatedBy/UpdatedAt/UpdatedBy on entities
- **Clean Architecture**: Separation of concerns across layers

## Getting Started

### Prerequisites
- .NET 10 SDK
- SQL Server (local or Azure)

### Configuration

1. Update `src/services/authentication/Authentication.Api/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "SQLServer": "Server=YOUR_SERVER;Database=myapinet-db;User Id=sa;Password=YOUR_PASSWORD;Encrypt=false"
     },
     "Tokens_Key": "your-secret-key",
     "Tokens_Issuer": "http://www.yourdomain.com",
     "Tokens_Audience": "YourApp Inc"
   }
   ```

2. Run migrations:
   ```bash
   cd src/context/DataContext
   dotnet ef database update
   ```

### Build & Run

```bash
# Build solution
dotnet build myapinet.slnx

# Run tests
dotnet test myapinet.slnx

# Run API
dotnet run --project src/services/authentication/Authentication.Api/Authentication.Api.csproj
```

### API Endpoints (Swagger)
- `https://localhost:4200/swagger` - Swagger UI

## Authentication Flow

1. **BackOffice Login**: `POST /api/session/login` â†’ Returns JWT with `user_type: BO` claim
2. **Mobile Login**: `POST /api/session/applogin` â†’ Returns JWT with `user_type: APP` claim
3. **Permissions**: Included in JWT as `Permission` claims (`RuleCode.ActionCode` format)

## Authorization Policies

- `BackOfficeOnly` - Requires `user_type: BO`
- `AppUserOnly` - Requires `user_type: APP`
- `HasPermission` - Dynamic policy based on `RuleCode.ActionCode` claims
- `AppUserResourceOwner` - App users can only access their own resources

## Database Entities (Authentication Only)

- Person, UserBO, UserApp, Role, UserRole
- UserClaim (BO & App)
- Rule, Action, RuleAction, Setting

## License

Internal use only.
