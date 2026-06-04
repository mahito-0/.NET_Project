# 🛠️ ShobKaaj (সবকাজ) - Local Services & Freelancing Marketplace

**ShobKaaj** is a robust, multi-layered .NET 10.0 Web Application built using ASP.NET Core MVC. It serves as a local services and freelancing marketplace matching **Clients** looking to get work done with skilled **Workers** offering services. The platform is designed with role-based features, including a comprehensive admin analytics suite, interactive charts, notification delivery, simulated transaction checkouts, and custom security attributes.

---

## 🏗️ Project Architecture

The application is structured following the **Separation of Concerns (SoC)** principle, divided into three main layers:

```mermaid
graph TD
    subgraph AppLayer [1. Presentation Layer - AppLayer]
        A[Controllers] --> B[Razor Views]
        C[SessionAuthFilter] --> A
    end

    subgraph BLL [2. Business Logic Layer - BLL]
        D[Services] --> E[AutoMapper DTO Mappings]
    end

    subgraph DAL [3. Data Access Layer - DAL]
        F[Repositories] --> G[Entity Framework Core DbContext]
        H[Database Entities] --> G
    end

    AppLayer -->|Injects Services| BLL
    BLL -->|Injects Repositories| DAL
    DAL -->|Queries & Updates| DB[(SQL Server / LocalDB)]
```

### 1. **Presentation Layer (`AppLayer`)**
* Contains Controllers, Razor Views, and Static Web Assets (`wwwroot`).
* Implements a custom Session-Based Authentication Filter (`SessionAuthFilter`).
* Utilizes Bootstrap's dark mode (`data-bs-theme="dark"`) for modern, sleek visuals.

### 2. **Business Logic Layer (`BLL`)**
* Contains Core Business Services managing logic validation, status workflow rules, mapping entities to DTOs, and calculating metrics.
* Uses **AutoMapper** to handle structural mappings, decoupling the API layer from the database schema.

### 3. **Data Access Layer (`DAL`)**
* Employs the **Repository Pattern** and **Entity Framework Core (EF Core 10)**.
* Hosts database entities, Repository interfaces, and SQL Server DbContext configurations.

---

## 🛠️ Tech Stack & Packages

The system leverages modern, high-performance Microsoft technology:

| Technology/Package | Version | Purpose |
| :--- | :--- | :--- |
| **.NET Framework** | `10.0` (Preview/Current) | Core target framework for maximum performance and security |
| **ASP.NET Core MVC** | `10.0` | Presentation framework using the MVC pattern |
| **Entity Framework Core** | `10.0.7` | Object-Relational Mapper (ORM) |
| **EF Core SQL Server Driver** | `10.0.7` | SQL Server DB communication |
| **AutoMapper** | `14.0.0` | Object-to-object mapping between entity tables and DTOs |
| **Chart.js** | `v4` (via CDN) | Admin dashboard chart visualization |
| **Bootstrap** | `v5` (local dist) | Layout styling, responsive grids, and dark theme support |
| **Razor Runtime Compilation** | `8.0.0` | Support for runtime view changes during development |

---

## 📁 Project Structure

Below is the directory mapping of the main workspace elements. Click any of the file links to view them directly in your editor:

* **[Final_Project.slnx](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/Final_Project.slnx)**: Visual Studio XML solution file grouping the three projects.
* 📂 **[AppLayer](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/AppLayer)**: Presentation project.
  * 📂 **[Controllers](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/AppLayer/Controllers)**: Handles HTTP requests.
    * 📄 **[HomeController.cs](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/AppLayer/Controllers/HomeController.cs)**: Home landing page.
    * 📄 **[UserController.cs](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/AppLayer/Controllers/UserController.cs)**: Signup, login, profiles, and dashboards.
    * 📄 **[JobController.cs](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/AppLayer/Controllers/JobController.cs)**: Job creation, bidding/application, deletion, and details.
    * 📄 **[PaymentController.cs](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/AppLayer/Controllers/PaymentController.cs)**: Simulated client payment checkouts.
    * 📄 **[ReviewController.cs](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/AppLayer/Controllers/ReviewController.cs)**: Client-to-worker rating reviews.
    * 📄 **[NotificationController.cs](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/AppLayer/Controllers/NotificationController.cs)**: User system alerts.
  * 📂 **[Filters](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/AppLayer/Filters)**: Custom filters.
    * 📄 **[SessionAuthFilter.cs](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/AppLayer/Filters/SessionAuthFilter.cs)**: Custom action filter enforcing session role checks.
  * 📂 **[Views](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/AppLayer/Views)**: MVC CSHTML View files.
    * 📂 **[User/Dashboard.cshtml](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/AppLayer/Views/User/Dashboard.cshtml)**: Custom dashboard panel supporting three roles.
  * 📄 **[Program.cs](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/AppLayer/Program.cs)**: Application entry, DI registration, and middleware pipeline.
  * 📄 **[appsettings.json](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/AppLayer/appsettings.json)**: Configurations and connection string to SQL Server database.
* 📂 **[BLL](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/BLL)**: Business Logic Layer.
  * 📂 **[Services](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/BLL/Services)**: Core services including:
    * 📄 **[AdminService.cs](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/BLL/Services/AdminService.cs)**: Aggregates metrics & charts analytics for admins.
    * 📄 **[UserService.cs](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/BLL/Services/UserService.cs)**: Handles profile data & password calculations.
    * 📄 **[ApplicationService.cs](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/BLL/Services/ApplicationService.cs)**: Controls applications, notifications, and auto-rejections.
    * 📄 **[PaymentService.cs](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/BLL/Services/PaymentService.cs)**: Processes payments and creates transactions.
  * 📂 **[DTOs](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/BLL/DTOs)**: Data Transfer Objects used to transfer clean states between layers.
  * 📄 **[MapperConfig.cs](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/BLL/MapperConfig.cs)**: AutoMapper configurations.
* 📂 **[DAL](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/DAL)**: Data Access Layer.
  * 📂 **[EF](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/DAL/EF)**: DB context.
    * 📄 **[ShobkaajDbContext.cs](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/DAL/EF/ShobkaajDbContext.cs)**: Configures Entity constraints, indexes, and FK relationships.
    * 📂 **[Tables](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/DAL/EF/Tables)**: EF entity models mapping to SQL Tables (`User`, `Job`, `Application`, `Payment`, `Review`, `Notification`, etc.)
  * 📂 **[Interfaces](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/DAL/Interfaces)**: Abstractions for repositories.
  * 📂 **[Repository](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/DAL/Repository)**: Implementations querying the database.

---

## 👥 Roles & Features

ShobKaaj supports three distinct user personas, each accessing a tailormade view on the main Dashboard:

### 1. **Client**
* **Post Jobs**: Define a Job Category, Title, Description, Budget, and Deadline.
* **Review Applications**: Manage a list of bids submitted by Workers.
* **Checkout (Complete & Pay)**: Accept a Worker's application, triggering a transaction checkout page. Upon paying the worker, the job transitions to `Completed`, notifications are sent to the worker, and competing applications are auto-rejected.
* **Review Worker**: Submit ratings (1–5) and review comments for the worker.

### 2. **Worker**
* **Worker Profile**: Define category specialties, bio details, experience levels, skills list, and hourly rates.
* **Find Jobs**: Browse and search all open jobs by keyword or category.
* **Apply/Bid**: Submit a cover letter and custom bid amount for specific jobs.
* **My Applications**: Track real-time states of submitted applications (Pending, Completed/Accepted, Rejected).
* **Track Earnings**: View cumulative earnings summary generated from completed checkouts.

### 3. **Admin**
* **Unified Metrics**: View overview statistics:
  * Total jobs listed
  * Active vs Completed jobs count
  * Registered users (Workers vs Clients)
  * Pending vs Accepted applications
  * Total earnings processed
* **Visual Trends**: Powered by **Chart.js** integration:
  * *Earnings Overview*: Bar chart showing 30-day cumulative earnings trends.
  * *User Roles*: Doughnut chart detailing distribution percentages across Admin, Client, and Worker roles.

### 🔒 Cross-Role Features
* **Notification Feed**: Real-time contextual warnings (e.g. notifications to clients when a new worker applies; notifications to workers when payment is received). Includes marking individual notifications as read.
* **Account Settings**: Password updates and profile modifications.
* **OTP Password Reset**: Forgotten password flows support a secure verification simulation. Generates a random 4-digit OTP stored in the session, prompting verification before updating passwords.

---

## 🗄️ Database Schema Details

The SQL database relationships map as follows:

1. **UserType (`1` to `Many`) User**: Categorizes user permissions (Admin, Client, Worker).
2. **User (`1` to `0..1`) WorkerProfile**: Workers map to a unique profile highlighting their hourly rate, biography, skills, and categories.
3. **User (`1` to `Many`) Job**: Clients post multiple jobs.
4. **Job (`1` to `Many`) Application**: Workers submit bids to jobs.
5. **Job (`1` to `Many`) Payment**: Log of transactions finalized for jobs.
6. **User (Worker/Client) (`1` to `Many`) Review**: Reviews log ratings/feedback from clients to workers.
7. **User (`1` to `Many`) Notification**: Individual notification logs.

---

## 🚀 Setting Up and Running the Application

### Prerequisites
* **.NET 10.0 SDK** or later
* **SQL Server** (LocalDB, Express instance, or full SQLEXPRESS)
* **Visual Studio 2022** (supporting `.slnx` files) or **VS Code** with C# Dev Kit.

### Step 1: Clone and Configure Database Connection
Update the Connection String in **[appsettings.json](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/AppLayer/appsettings.json)** to point to your local SQL Server instance:

```json
"ConnectionStrings": {
    "DbConn": "Data Source=YOUR_SERVER_NAME;Initial Catalog=Shobkaaj_DB;Integrated Security=True;TrustServerCertificate=True;"
}
```

> [!NOTE]
> Ensure your SQL Server instance is running and you have sufficient permissions to create the database schema.

### Step 2: Database Creation
The database mapping in [ShobkaajDbContext.cs](file:///c:/Users/mahmu/Documents/GitHub/.NET_Project/Final_Project/DAL/EF/ShobkaajDbContext.cs) was generated DB-First. If starting from scratch, run your SQL Database creation script or apply EF Core updates:

```bash
# Verify connection first
dotnet ef database update --project DAL --startup-project AppLayer
```

### Step 3: Run the Application
Open a terminal in the root directory and build/run the application:

```bash
# Build the project solution
dotnet build

# Run the MVC Web Application
dotnet run --project AppLayer
```

Once running, navigate to `https://localhost:7147` (or the HTTP port specified in the console output) to access the ShobKaaj platform!

### 🔑 Default Credentials (Development)
For quick testing and review, you can log in using these default credentials:
* **Admin Role**:
  * Username: `admin`
  * Password: `Admin123`
* **Clients / Workers**: Register a new user via the `/User/Register` route and select your preferred role to test workflow features immediately.

---
*Created and maintained as part of the .NET Final Project.*
