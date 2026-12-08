<div align="center">

# ⚙️ GearRent

### Rent Smarter. Manage Better. Build Efficiently.

**A full-stack equipment rental management platform** with a customer storefront, an admin back office, and date-aware inventory availability.

<br/>

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET_10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core_MVC-5C2D91?style=for-the-badge&logo=dotnet&logoColor=white)
![MongoDB](https://img.shields.io/badge/MongoDB-47A248?style=for-the-badge&logo=mongodb&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)

[Screenshots](#-screenshots) · [Features](#-feature-showcase) · [Architecture](#-architecture) · [Rental Logic](#-rental-availability-logic) · [Getting Started](#-installation--setup) · [Roadmap](#-roadmap)

</div>

---

## 📑 Table of Contents

- [Screenshots](#-screenshots)
- [About the Project](#-about-the-project)
- [Feature Showcase](#-feature-showcase)
- [Technology Stack](#-technology-stack)
- [Architecture](#-architecture)
- [Rental Availability Logic](#-rental-availability-logic)
- [Authentication & Security](#-authentication--security)
- [Installation & Setup](#-installation--setup)
- [Roadmap](#-roadmap)

---

## 📸 Screenshots

### Account Transactions
<table>
  <tr>
    <b>Account-Register</b><br/>
    <img width="1920" height="1421" alt="Account-Register" src="https://github.com/user-attachments/assets/4fe48e84-53c3-420e-b872-5bab9a389eac" />
    <br/>
    <hr/>
    <br/>
    <b>Account-Login</b><br/>
    <img width="1920" height="1072" alt="Account-Login" src="https://github.com/user-attachments/assets/6b0b785d-e1b6-4ba8-a7f5-cf204f26a0b6" />
    <br/>
    <hr/>
    <br/>
    <b>Account-Register-Confirmation</b><br/>
    <img width="1920" height="993" alt="Account-Register-Confirmation" src="https://github.com/user-attachments/assets/18467849-4196-428a-a150-316556be9e94" />
    <br/>
    <hr/>
    <br/>
    <b>Account-Email-Confirmation</b><br/>
    <img width="1600" height="1280" alt="Account-Email-Confirmation" src="https://github.com/user-attachments/assets/fa3da2e5-4942-4847-bf58-90f3efad3a7d" />
    <br/>
    <hr/>
    <br/>
    <b>Account-Settings</b><br/>
    <img width="1448" height="1600" alt="Account-Settings" src="https://github.com/user-attachments/assets/b29a3849-3638-4eeb-b5ab-a3038acf38e8" />
    <br/>
    <hr/>
    <br/>
    <b>Account-AccessDenied</b><br/>
    <img width="1920" height="956" alt="Account-AccessDenied" src="https://github.com/user-attachments/assets/33b1346b-d888-422c-86bb-f7a58cdfdf04" />
  </tr>
</table>

### Customer Experience

<table>
  <tr>
    <b>Home-Index</b><br/>
    <img width="1920" height="5110" alt="Home-Index" src="https://github.com/user-attachments/assets/e0d012eb-6291-4885-b6f9-81b80620d4f1" />
    <br/>
    <hr/>
    <br/>
    <b>Home-Equipments</b><br/>
    <img width="1920" height="2110" alt="Home-Equipments" src="https://github.com/user-attachments/assets/3d7588ee-186b-4bac-bc79-f605174381df" />
    <br/>
    <hr/>
    <br/>
    <b>Home-Equipments-Detail</b><br/>
    <img width="1920" height="2631" alt="Home-Equipments-Detail" src="https://github.com/user-attachments/assets/7cb1b86e-a69b-433a-ab65-9f080f1898b9" />
    <br/>
    <hr/>
    <br/>
    <b>Rental-MyRentals</b><br/>
    <img width="1920" height="3963" alt="Rental-MyRentals" src="https://github.com/user-attachments/assets/c32bcb38-89ee-4098-b96d-903b33fbca23" />
    <br/>
    <hr/>
    <br/>
    <b>Home-Categories</b><br/>
    <img width="1920" height="3905" alt="Home-Categories" src="https://github.com/user-attachments/assets/a873a31b-fc3c-4053-8f1d-2c11c62f4687" />
    <br/>
    <hr/>
    <br/>
    <b>Home-About</b><br/>
    <img width="1920" height="3450" alt="Home-About" src="https://github.com/user-attachments/assets/c521fb54-903d-420f-ad52-4f4fb4119bcf" />
    <br/>
    <hr/>
    <br/>
    <b>Home-Contact</b><br/>
    <img width="1920" height="3195" alt="Home-Contact" src="https://github.com/user-attachments/assets/c2d99c72-f7e4-4305-b1fa-f842e304047c" />
  </tr>
</table>

### Admin Panel

<table>
  <tr>
    <b>Admin-Dashboard</b><br/>
    <img width="1919" height="944" alt="Admin-Dashboard-1" src="https://github.com/user-attachments/assets/f4ccd02a-3f14-4118-89d6-7b2cb6d0a070" />
    <img width="1919" height="946" alt="Admin-Dashboard-2" src="https://github.com/user-attachments/assets/484b220f-e967-4414-b97c-7143c01917ff" />
    <img width="1919" height="946" alt="Admin-Dashboard-3" src="https://github.com/user-attachments/assets/269d531b-19d0-4de5-8a64-2f59ef1c0519" />
    <img width="1919" height="945" alt="Admin-Dashboard-4" src="https://github.com/user-attachments/assets/d25849e1-d092-4314-bd54-50fb24728b52" />
    <br/>
    <hr/>
    <br/>
    <b>Admin-Rental</b><br/>
    <img width="1919" height="942" alt="Admin-Rental-Index" src="https://github.com/user-attachments/assets/a17daf0a-6b2b-46d4-b860-07197d6218d3" />
    <img width="1919" height="945" alt="Admin-Rental-Detail" src="https://github.com/user-attachments/assets/5b5fddef-d3c5-414c-acb3-dcb2f9823224" />
    <br/>
    <hr/>
    <br/>
    <b>Admin-Category</b><br/>
    <img width="1919" height="944" alt="Admin-Category-Index" src="https://github.com/user-attachments/assets/8123791f-a126-4738-bcc1-8e0ac5ac1c69" />
    <img width="1920" height="1319" alt="Admin-Category-Detail" src="https://github.com/user-attachments/assets/6a68d960-2f25-4cb3-ae8a-8e6b79aff888" />
    <img width="1919" height="944" alt="Admin-Category-Create" src="https://github.com/user-attachments/assets/58c5458d-1277-4e6a-94bf-3a76cc194dcf" />
    <img width="1919" height="946" alt="Admin-Category-Edit" src="https://github.com/user-attachments/assets/e687e134-05ba-4434-a47c-12f8c4377203" />
    <br/>
    <hr/>
    <br/>
    <b>Admin-Equipment</b><br/>
    <img width="1919" height="946" alt="Admin-Equipment-Index" src="https://github.com/user-attachments/assets/d24d78a6-51cd-429f-8bac-c50ab1af2323" />
    <img width="1918" height="945" alt="Admin-Equipment-Detail-1" src="https://github.com/user-attachments/assets/7ffeb11d-fdb8-42ea-84b2-be4472a0233e" />
    <img width="1918" height="947" alt="Admin-Equipment-Detail-2" src="https://github.com/user-attachments/assets/839c621c-0edb-4acb-8d6f-b14e594ac417" />
    <img width="1919" height="942" alt="Admin-Equipment-Create" src="https://github.com/user-attachments/assets/6c718b1d-ee46-4778-9ad3-90becf1e0b5e" />
    <img width="1920" height="1960" alt="Admin-Equipment-Edit" src="https://github.com/user-attachments/assets/a3485a0e-b8a4-48d4-a4b0-7c0503c10a86" />
    <br/>
    <hr/>
    <br/>
    <b>Admin-Review</b><br/>
    <img width="1919" height="944" alt="Admin-Review-Index" src="https://github.com/user-attachments/assets/d2389cd1-7c4b-4246-a9a9-349e1a40667d" />
    <img width="1919" height="944" alt="Admin-Review-Detail" src="https://github.com/user-attachments/assets/3e406d09-de57-458b-929a-f406f62e0a68" />
    <br/>
    <hr/>
    <br/>
    <b>Admin-User</b><br/>
    <img width="1919" height="944" alt="Admin-User-Index" src="https://github.com/user-attachments/assets/f997a21a-f7b0-44fd-bd89-77137d7d51d9" />
    <img width="1920" height="2609" alt="Admin-User-Detail" src="https://github.com/user-attachments/assets/279497a0-1d67-48b2-afb1-59a85c740cbf" />
  </tr>
</table>

---

## 🎯 About the Project

**GearRent** is an equipment rental platform built with **ASP.NET Core MVC** and **MongoDB**. It gives rental businesses one place to publish their equipment catalog, accept date-based rental requests, and control approvals, users, and inventory from a dedicated admin area.

**The problem it solves:** rental shops often track availability in spreadsheets or chat threads, which leads to double bookings and slow responses. GearRent models rentals as date ranges and quantities, and checks them against approved rentals so customers only request what is actually available.

**Who it is for**

| Audience | How they use GearRent |
|---|---|
| 🧑‍💻 **Customers** | Browse and filter the catalog, check availability for their dates, submit rental requests, track history, and leave reviews. |
| 🛠️ **Administrators** | Manage equipment and categories, approve or reject requests, manage users and roles, moderate reviews, and monitor activity. |

**The rental process at a glance**

1. A customer finds equipment and picks a date range and quantity.
2. The system checks availability for that period.
3. The customer submits a rental request, which starts as *pending*.
4. An administrator approves or rejects it.
5. Approved rentals reduce the available quantity for their dates.

---

## ✨ Feature Showcase

<table>
  <tr>
    <th width="50%">🧑‍💻 Customer Features</th>
    <th width="50%">🛠️ Admin Features</th>
  </tr>
  <tr>
    <td valign="top">

- Registration and login
- Email confirmation
- Google authentication
- Equipment catalog
- Category filtering
- Search and sorting
- Price filtering
- Date-based availability checking
- Equipment details and specifications
- Rental request submission
- Rental history
- Profile management
- Password changes
- Customer reviews

</td>
    <td valign="top">

- Admin dashboard
- Equipment CRUD
- Category CRUD
- Rental request management
- Approval and rejection workflow
- User management
- User activation and deactivation
- Role management
- User details and editing
- Review moderation
- Activity logs
- Operational and inventory analytics

</td>
  </tr>
</table>

<!-- VERIFY: remove any feature above that is not implemented in the repository. -->

---

## 🧰 Technology Stack

| Layer | Technologies |
|---|---|
| **Backend** | ![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white) ![.NET 10](https://img.shields.io/badge/.NET_10-512BD4?logo=dotnet&logoColor=white) ![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core_MVC-5C2D91?logo=dotnet&logoColor=white) ![ASP.NET Core Identity](https://img.shields.io/badge/ASP.NET_Core_Identity-512BD4?logo=dotnet&logoColor=white) ![EF Core](https://img.shields.io/badge/Entity_Framework_Core-512BD4?logo=dotnet&logoColor=white) ![MongoDB.Driver](https://img.shields.io/badge/MongoDB.Driver-47A248?logo=mongodb&logoColor=white) ![AutoMapper](https://img.shields.io/badge/AutoMapper-BE1E2D) ![MailKit](https://img.shields.io/badge/MailKit-0078D4) |
| **Frontend** | ![HTML5](https://img.shields.io/badge/HTML5-E34F26?logo=html5&logoColor=white) ![CSS3](https://img.shields.io/badge/CSS3-1572B6?logo=css3&logoColor=white) ![JavaScript](https://img.shields.io/badge/JavaScript-F7DF1E?logo=javascript&logoColor=black) ![Bootstrap](https://img.shields.io/badge/Bootstrap-7952B3?logo=bootstrap&logoColor=white) ![Razor](https://img.shields.io/badge/Razor_Views-512BD4?logo=dotnet&logoColor=white) |
| **Databases** | ![MongoDB](https://img.shields.io/badge/MongoDB-47A248?logo=mongodb&logoColor=white) ![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white) |

<!-- VERIFY: confirm every package in GearRent.Web.csproj matches this table. -->

---

## 🏛️ Architecture

GearRent is a **modular ASP.NET Core MVC application** (not a microservices system). A single web project is organized into clear layers, with an `Admin` area for back-office features.

```mermaid
flowchart TB
    Browser["🌐 Browser"] --> Views["Razor Views<br/>+ ViewComponents"]
    Views --> Controllers["Controllers<br/>(Public + Admin Area)"]
    Controllers --> VM["ViewModels / DTOs<br/>(AutoMapper)"]
    Controllers --> Services["Services<br/>(Abstract → Concrete)"]
    Services --> Mongo[("MongoDB<br/>Domain data")]
    Services --> Identity["ASP.NET Core Identity<br/>(EF Core)"]
    Identity --> Sql[("SQL Server<br/>Identity data")]
    Services --> Mail["MailKit<br/>Email confirmation"]
    Identity --> Google["Google Authentication"]
```

### Project Structure

<!-- VERIFY: adjust folder names and nesting to match the actual repository. -->

```text
GearRent/
├── GearRent.slnx
└── GearRent.Web/
    ├── Areas/
    │   └── Admin/               # Admin controllers, views, view models
    ├── Controllers/             # Customer-facing controllers
    ├── Services/
    │   ├── Abstract/            # Service interfaces
    │   └── Concrete/            # Service implementations
    ├── Entities/                # Domain entities
    ├── DTOs/                    # Data transfer objects
    ├── ViewModels/              # View-specific models
    ├── Data/                    # MongoDB and Identity (EF Core) contexts
    ├── ViewComponents/          # Reusable view logic
    ├── Views/                   # Razor views
    └── Program.cs               # Service registration and middleware pipeline
```

### Layer Responsibilities

| Layer | Responsibility |
|---|---|
| **Controllers** | Handle HTTP requests, validate input, and call services. |
| **Admin Area** | Isolates back-office controllers and views behind role-based authorization. |
| **Services/Abstract** | Interfaces that define business operations and keep controllers decoupled. |
| **Services/Concrete** | Implementations containing the business rules, including rental availability. |
| **Entities** | Domain models stored in MongoDB. |
| **DTOs / ViewModels** | Shape data for transfer and for views, mapped with AutoMapper. |
| **Data Contexts** | MongoDB access for domain data; EF Core context for Identity. |
| **ViewComponents** | Reusable UI blocks with their own logic. |
| **Razor Views** | Server-rendered UI styled with Bootstrap. |

### Dual-Database Design

| Store | Holds | Accessed through |
|---|---|---|
| 🍃 **MongoDB** | Domain data such as equipment, categories, rentals, and reviews | `MongoDB.Driver` |
| 🗄️ **SQL Server** | Identity data: users, roles, and credentials | ASP.NET Core Identity + EF Core |

Keeping Identity in SQL Server uses the framework's well-supported relational model for accounts, while MongoDB's document model suits catalog data with varying specifications.

---

## 🔄 Rental Availability Logic

Availability is the core business rule of GearRent.

**Key rules**

- 💰 **Daily pricing:** each piece of equipment has a daily rental price; the total depends on the number of rental days and the requested quantity.
- 📅 **Date ranges:** a rental request covers a start and end date.
- 🔢 **Quantities:** a request asks for a number of units, not just a single item.
- ✅ **Approved rentals block inventory:** only approved rentals reduce availability.
- ⏳ **Pending requests do not block inventory:** they reserve nothing until an admin approves them.
- 🔁 **Overlap detection:** two rentals conflict when their date ranges intersect.
- 🧑‍⚖️ **Admin approval:** an administrator decides whether a request becomes an approved rental.

<!-- VERIFY: confirm whether the end date is inclusive and how the day count and total price are calculated. -->

**Overlap condition** (for an existing approved rental `E` and a requested range `R`):

```text
E.StartDate <= R.EndDate  AND  E.EndDate >= R.StartDate
```

**Available quantity** for a requested range:

```text
available = equipment.TotalQuantity − sum(quantity of approved rentals overlapping the range)
```

A request is valid when `requestedQuantity <= available`.

### Rental Request Lifecycle

```mermaid
sequenceDiagram
    autonumber
    actor C as Customer
    participant W as GearRent Web
    participant S as Rental Service
    participant DB as MongoDB
    actor A as Admin

    C->>W: Select equipment, dates, quantity
    W->>S: Check availability
    S->>DB: Load approved rentals overlapping the range
    DB-->>S: Overlapping approved rentals
    S-->>W: Available quantity
    alt Quantity available
        C->>W: Submit rental request
        W->>S: Create request (status: Pending)
        S->>DB: Save request
        Note over S,DB: Pending requests do not block inventory
        A->>W: Review request
        W->>S: Re-check availability, then decide
        alt Approved
            S->>DB: Status → Approved (blocks inventory)
        else Rejected
            S->>DB: Status → Rejected
        end
    else Not enough quantity
        W-->>C: Show unavailable message
    end
```

<!-- VERIFY: confirm whether availability is re-checked at approval time; edit step 11 of the diagram if it is not. -->

---

## 🔐 Authentication & Security

| Mechanism | Details |
|---|---|
| **ASP.NET Core Identity** | Account management and credential storage in SQL Server. |
| **Role-based authorization** | `Admin` and `User` roles protect the admin area and customer actions. |
| **Email confirmation** | Confirmation emails are sent via MailKit. |
| **Google authentication** | External login with Google. |
| **Password management** | Customers can change their password from account settings. |
| **Account activation / deactivation** | Admins can disable and re-enable accounts. |
| **Security stamp updates** | Security stamps are updated so account changes take effect on existing sessions. |
| **Development secrets** | Sensitive configuration is kept in **User Secrets** during development, never in source control. |

> This project applies the mechanisms listed above; it does not claim to cover every security best practice. Review and harden configuration before any production deployment.

<!-- VERIFY: confirm that security stamp updates happen on role changes and deactivation. -->

---

## 🚀 Installation & Setup

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/sql-server) (LocalDB, Express, or full)
- [MongoDB](https://www.mongodb.com/try/download/community) (local instance or Atlas)
- [EF Core CLI tools](https://learn.microsoft.com/ef/core/cli/dotnet): `dotnet tool install --global dotnet-ef`
- A Google OAuth client and an SMTP account (for Google login and email confirmation)

### 1. Clone the repository

```bash
git clone https://github.com/yavuzsevimdev/GearRent.git
cd GearRent/GearRent.Web
```

### 2. Configure User Secrets

```bash
dotnet user-secrets init
```

<!-- VERIFY: replace the keys below with the exact configuration keys used in appsettings.json / Program.cs. -->

```bash
# SQL Server (Identity)
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your-sql-server-connection-string>"

# MongoDB (domain data)
dotnet user-secrets set "MongoDb:ConnectionString" "<your-mongodb-connection-string>"
dotnet user-secrets set "MongoDb:DatabaseName" "<your-database-name>"

# Google authentication
dotnet user-secrets set "Authentication:Google:ClientId" "<your-google-client-id>"
dotnet user-secrets set "Authentication:Google:ClientSecret" "<your-google-client-secret>"

# Email (MailKit)
dotnet user-secrets set "Email:Host" "<smtp-host>"
dotnet user-secrets set "Email:Port" "<smtp-port>"
dotnet user-secrets set "Email:Username" "<smtp-username>"
dotnet user-secrets set "Email:Password" "<smtp-password>"
```

> Never commit real connection strings, passwords, or API keys.

### 3. Apply EF Core migrations

```bash
dotnet ef database update
```

This creates the SQL Server schema used by ASP.NET Core Identity. MongoDB collections are created on first use.

### 4. Run the application

```bash
dotnet run
```

Then open the URL shown in the console output.

---

## 🗺️ Roadmap

**Completed:** see the [Feature Showcase](#-feature-showcase).

**Planned improvements**

- [ ] Online payment integration
- [ ] Production deployment
- [ ] Automated testing
- [ ] Advanced reporting
- [ ] Further catalog optimizations

---

<div align="center">

Built with ASP.NET Core MVC and MongoDB by [@yavuzsevimdev](https://github.com/yavuzsevimdev)

⭐ If you find this project useful, consider giving it a star.

</div>
