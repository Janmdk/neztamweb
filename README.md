# Neztam Web Application

A full-featured ASP.NET Core MVC web application with SQL Server integration, user authentication, and database views presentation.

## Features

- **User Authentication**: Login/Logout/Registration with ASP.NET Identity
- **SQL Server Integration**: User credentials and data stored securely in SQL Server
- **Database Views**: Display data from SQL database views
- **IIS Deployment Ready**: Configured for deployment on Windows IIS
- **Responsive UI**: Bootstrap-based responsive design
- **Dashboard**: Real-time analytics and reporting

## Technology Stack

- ASP.NET Core MVC (Latest)
- Entity Framework Core
- ASP.NET Identity
- SQL Server
- Bootstrap 4
- Razor Views

## Prerequisites

- .NET 6.0 SDK or later
- SQL Server 2019 or later
- Visual Studio 2022 or Visual Studio Code
- IIS (for production deployment)

## Installation

### 1. Clone the Repository

```bash
git clone https://github.com/Janmdk/neztamweb.git
cd neztamweb
```

### 2. Configure Database Connection

Edit `appsettings.json` and update the SQL Server connection string:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=NeztamDb;User Id=sa;Password=YOUR_PASSWORD;"
}
```

### 3. Create Database and Run Migrations

```bash
dotnet ef database update
```

This will:
- Create the database
- Create ASP.NET Identity tables (Users, Roles, Claims)
- Create sample data tables
- Create database views

### 4. Run the Application

```bash
dotnet run
```

The application will start at `https://localhost:5001`

## Usage

### User Registration and Login

1. Navigate to `/Identity/Account/Register` to create a new account
2. Enter username, email, and password
3. Login with your credentials at `/Identity/Account/Login`

### Viewing Database Data

- Navigate to `/Dashboard` to see data from database views
- The dashboard displays real-time data from multiple SQL views
- Includes product sales, order summaries, and customer analytics

## Project Structure

```
├── Controllers/
│   ├── HomeController.cs
│   └── DashboardController.cs
├── Models/
│   ├── ApplicationUser.cs
│   ├── Product.cs
│   ├── Order.cs
│   └── OrderDetail.cs
├── Views/
│   ├── Shared/
│   │   ├── _Layout.cshtml
│   │   ├── _LoginPartial.cshtml
│   │   └── Error.cshtml
│   ├── Home/
│   │   ├── Index.cshtml
│   │   └── Privacy.cshtml
│   └── Dashboard/
│       └── Index.cshtml
├── Data/
│   ├── ApplicationDbContext.cs
│   └── SeedData.cs
├── wwwroot/
│   ├── css/
│   ├── js/
│   └── lib/
├── SQL/
│   ├── CreateDatabase.sql
│   └── SampleData.sql
├── appsettings.json
├── web.config
└── Program.cs
```

## Database Schema

### Tables
- `AspNetUsers` - User accounts (ASP.NET Identity)
- `AspNetRoles` - User roles
- `Products` - Product catalog
- `Orders` - Order records
- `OrderDetails` - Order line items

### Views
- `vw_ProductSales` - Sales summary by product
- `vw_OrderSummary` - Order information with totals
- `vw_CustomerOrders` - Customer order history

## Deployment to IIS

See [DEPLOYMENT.md](DEPLOYMENT.md) for comprehensive IIS deployment guide including:
- Prerequisites and installation
- IIS configuration steps
- SQL Server setup
- HTTPS/SSL configuration
- Troubleshooting guide
- Security hardening

### Quick Deployment

1. **Publish the Application**
   ```bash
   dotnet publish -c Release -o ./publish
   ```

2. **Copy files to IIS**
   - Copy the publish folder to `C:\inetpub\wwwroot\neztamweb`

3. **Create IIS Application Pool**
   - Name: "NeztamPool"
   - .NET CLR version: "No Managed Code"

4. **Create Website in IIS**
   - Physical path to publish folder
   - Assign to NeztamPool
   - Configure HTTPS binding

5. **Update Connection String**
   - Edit appsettings.json for production SQL Server

6. **Set Permissions**
   - Grant IIS AppPool read/write to website folder

## Security Considerations

- Passwords are hashed using ASP.NET Identity's bcrypt implementation
- Connection strings should be stored in secure configuration (Azure Key Vault, etc.)
- Enable HTTPS for production deployment
- Implement role-based access control (RBAC)
- Use parameterized queries to prevent SQL injection
- Regular security updates for Windows, IIS, .NET, and SQL Server

## API Endpoints

### Authentication
- `POST /api/auth/login` - User login
- `POST /api/auth/register` - User registration
- `POST /api/auth/logout` - User logout

### Data Views
- `GET /Dashboard/api/products` - Get products from view
- `GET /Dashboard/api/orders` - Get orders from view
- `GET /Dashboard/api/sales-summary` - Get sales summary

## Troubleshooting

### Database Connection Issues
- Verify connection string in `appsettings.json`
- Check SQL Server is running and accessible
- Verify SQL Server authentication is enabled
- Check firewall allows connection to SQL Server port (default 1433)

### IIS Deployment Issues
- Verify .NET Hosting Bundle is installed
- Check Application Pool Identity has database access
- Review Event Viewer for detailed error messages
- Ensure web.config is present in the publish directory

### Authentication Issues
- Clear browser cookies
- Check ASP.NET Identity tables are created
- Verify user credentials in database

## Development

### Running in Development Mode
```bash
dotnet run
```

### Building for Release
```bash
dotnet build -c Release
```

### Running Tests
```bash
dotnet test
```

## Default Credentials

After seeding:
- Username: `admin`
- Email: `admin@example.com`
- Password: `Admin@123`

**Change these credentials in production!**

## Contributing

Fork the repository and submit a pull request with your changes.

## License

MIT License - see LICENSE file for details

## Support

For issues or questions, please open a GitHub issue.
