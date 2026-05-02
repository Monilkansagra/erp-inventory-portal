<div align="center">
  <h1>🚀 Elite Retail ERP (Frontend Portal)</h1>
  <p>A modern ASP.NET Core MVC Frontend designed to seamlessly consume RESTful APIs for end-to-end Inventory & Retail Management.</p>
</div>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 8" />
  <img src="https://img.shields.io/badge/ASP.NET_MVC-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt="ASP.NET MVC" />
  <img src="https://img.shields.io/badge/Entity_Framework_Core-0078D4?style=for-the-badge&logo=.net&logoColor=white" alt="EF Core" />
  <img src="https://img.shields.io/badge/JWT_Auth-000000?style=for-the-badge&logo=JSON%20web%20tokens&logoColor=white" alt="JWT" />
  <img src="https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white" alt="SQL Server" />
</p>

## 📖 Project Overview

This project serves as the **Web Portal / Frontend** for the Elite Retail ERP system. Built on **ASP.NET Core 8 MVC**, it acts primarily as an **API Consumer**. It leverages `HttpClient` to communicate with a distinct RESTful backend API while adopting a hybrid data access strategy to power rich, real-time analytics dashboards.

## ✨ Key Features

- **🛡️ Secure JWT Authentication**: Uses robust session-based storage combined with JWT bearer token injection for secure module access and API calls.
- **👥 Role-Based Access Control (RBAC)**: Seamless routing separates standard Customers into an isolated `CustomerArea`, while Admins get access to full system controls.
- **📦 Comprehensive Product Management**: Full CRUD operations with `IFormFile` multi-part form data uploads for seamless product image management.
- **📈 Real-Time Admin Dashboard**: Connects directly to the SQL DB via EF Core for blazing-fast analytics, displaying total sales, new user growth, and 6-month aggregate charts.
- **🛒 Order & Stock Processing**: End-to-end flow from `PurchaseOrder` and `Supplier` management to `SalesOrder` processing and `StockTransaction` tracking.

## 🏗️ Architecture & Flow

This application uses a localized hybrid-MVC approach:
1. **API Integration (90%)**: Transactions, products, and users are managed by issuing HTTP requests to the centralized backend API (`localhost:5047`).
2. **Direct Data Access (10%)**: The `DashboardController` utilizes `InventoryManagementContext` (EF Core) for immediate, low-latency aggregations required for admin analytics without altering API signatures.

## 📂 Project Structure

```text
📦 API_CONSUME
 ┣ 📂 Areas/Customer       # Isolated interface and controllers specific to non-admin customers
 ┣ 📂 Controllers          # Core MVC Controllers handling API integrations
 ┣ 📂 Models               # Data Transfer Objects (DTOs) and Entity Framework Context
 ┣ 📂 Views                # Razor pages defining the UI layout and components
 ┣ 📜 Program.cs           # Application entry point, DI container, and middleware pipeline
 ┗ 📜 appsettings.json     # Configuration file for Database Strings & Logging
```

## 🚀 Getting Started

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- SQL Server (for local Dashboard analytics capabilities)
- Active instance of the **Elite Retail Backend API** running on port `5047`.

### Installation & Setup

1. **Clone the repository** (or download the source).
2. **Configure Database Connection**:
   Update `appsettings.json` with your local SQL Server connection string for the `Inventory_Management` database.
   ```json
   "ConnectionStrings": {
       "ConnectionString": "server=YOUR_SERVER_NAME\\SQLEXPRESS;database=Inventory_Management;trusted_connection=true; TrustServerCertificate=True;"
   }
   ```
3. **Start the Application**:
   Ensure the backend API is running first, then launch this MVC portal via Visual Studio or the .NET CLI:
   ```bash
   dotnet run
   ```
4. **Log In**: 
   The application will boot to the login screen. Use your registered credentials (routing will automatically handle your User vs. Admin state depending on API response).

## 🔮 Future Roadmap (Development Recommendations)
- [ ] Centralize `HttpClient` Base URL configuration inside `appsettings.json` and inject via `Program.cs`.
- [ ] Implement a `DelegatingHandler` to auto-inject JWT tokens into outward API calls to remove boilerplate.
- [ ] Migrate Dashboard EF Core calls to the centralized API for full Microservice decoupling.
- [ ] Remove unused `AuthService.cs` code.

---
*Built with modern .NET standards, designed for retail excellence.*
