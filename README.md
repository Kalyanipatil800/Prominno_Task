# ProminnoTask - ASP.NET Core 8 Web API

Technical assessment implementation based on the supplied assessment PDF.

## Technology
- .NET 8 / ASP.NET Core 8 Web API
- Entity Framework Core 8
- SQL Server
- JWT Bearer Authentication
- Swagger/OpenAPI
- BCrypt password hashing
- QuestPDF

## Features
- Admin login with JWT and Admin role
- Admin creates sellers with multiple skills
- Paginated seller listing
- Seller login with JWT and Seller role
- Seller creates products with multiple brands and images
- Seller-only product listing with pagination
- Product PDF generation
- Seller-owned product deletion
- Global exception middleware
- Swagger JWT authorization

## Run
1. Ensure .NET 8 SDK and SQL Server/LocalDB are installed.
2. Check `appsettings.json` connection string.
3. Run:

```bash
dotnet restore
dotnet ef database update
dotnet run
```

The application automatically runs migrations on startup as well.

## Admin credentials
Email: `admin@example.com`
Password: `Admin@123`

Change these for any real deployment.

## Swagger
Open the URL printed by `dotnet run`, then `/swagger`.

After login, click **Authorize** and enter `Bearer {token}`.

## APIs
- POST `/api/auth/admin/login`
- POST `/api/auth/seller/login`
- POST `/api/admin/sellers`
- GET `/api/admin/sellers?pageNumber=1&pageSize=10`
- POST `/api/seller/products` (multipart/form-data)
- GET `/api/seller/products?pageNumber=1&pageSize=10`
- GET `/api/seller/products/{id}/pdf`
- DELETE `/api/seller/products/{id}`

## Product upload
The product create endpoint accepts repeated form fields:
- productName
- productDescription
- brandName
- detail
- price
- image

The brand fields are matched by index.

## Assessment assumptions
- Seller skills use a normalized many-to-many relationship.
- Brand images are stored under `wwwroot/uploads/brands` and their relative paths are stored in SQL Server.
- Product ownership is always derived from the authenticated JWT seller ID.
- PDF generation uses QuestPDF.
