# HotelMaster Pro - Hotel Reservation System

A comprehensive hotel reservation management system built with C# and SQL Server, designed to streamline hotel operations including booking management, customer relations, and administrative tasks.

## 📋 Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Architecture](#architecture)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Project Structure](#project-structure)
- [Technologies Used](#technologies-used)
- [Getting Started](#getting-started)
- [Contributors](#contributors)
- [Contributing](#contributing)
- [License](#license)

## 🌟 Overview

HotelMaster Pro is a full-featured hotel reservation system developed as part of the BT3101 course project. The application provides an intuitive interface for managing hotel bookings, room availability, customer information, and hotel operations.

## ✨ Features

- **Reservation Management**: Create, modify, and cancel hotel reservations
- **Room Management**: Track room availability, types, and pricing
- **Customer Management**: Maintain customer profiles and booking history
- **Check-in/Check-out**: Streamlined guest registration and departure processes
- **Reporting**: Generate business insights and operational reports
- **User Authentication**: Secure login and role-based access control

## 🏗️ Architecture

The project follows a layered architecture pattern with clear separation of concerns:

```
┌─────────────────────────────────────┐
│     Presentation Layer (UI)         │
├─────────────────────────────────────┤
│     Business Logic Layer            │
├─────────────────────────────────────┤
│     Data Access Layer (DB)          │
├─────────────────────────────────────┤
│     Data Models (Common/Model)      │
└─────────────────────────────────────┘
```

## 📦 Prerequisites

Before you begin, ensure you have the following installed:

- [Visual Studio 2019/2022](https://visualstudio.microsoft.com/) (Community Edition or higher)
- [.NET Framework 4.7.2+](https://dotnet.microsoft.com/download/dotnet-framework) or [.NET 6.0+](https://dotnet.microsoft.com/download)
- [SQL Server 2016+](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express Edition or higher)
- [SQL Server Management Studio (SSMS)](https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms) (optional, for database management)

## 🚀 Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/BeriiiOsu/Group6_BT3101.git
   cd Group6_BT3101
   ```

2. **Open the solution**
   - Launch Visual Studio
   - Open `HotelMaster_Pro.UI.sln`

3. **Restore NuGet packages**
   ```bash
   # In Visual Studio Package Manager Console
   Update-Package -reinstall
   ```
   Or right-click on the solution → "Restore NuGet Packages"

4. **Configure the database**
   - Open SQL Server Management Studio
   - Create a new database (e.g., `HotelMasterProDB`)
   - Execute the SQL scripts in the `HotelMaster_Pro.DB` folder
   - Update the connection string in `App.config` or `appsettings.json`

5. **Update connection string**
   ```xml
   <connectionStrings>
     <add name="HotelMasterProDB" 
          connectionString="Data Source=YOUR_SERVER;Initial Catalog=HotelMasterProDB;Integrated Security=True" 
          providerName="System.Data.SqlClient" />
   </connectionStrings>
   ```

6. **Build and run**
   - Press `F5` or click "Start" in Visual Studio
   - The application should launch successfully

## 📁 Project Structure

```
Group6_BT3101/
│
├── HotelMaster_Pro.UI/              # Presentation layer (WinForms/WPF)
│   ├── Forms/                       # UI forms and windows
│   ├── Controls/                    # Custom UI controls
│   └── Resources/                   # Images, icons, and assets
│
├── HotelMaster_Pro.BusinessLogic/   # Business logic layer
│   ├── Services/                    # Business service classes
│   └── Validators/                  # Input validation logic
│
├── HotelMaster_Pro.DB/              # Database layer
│   ├── Scripts/                     # SQL scripts for schema and data
│   ├── Repositories/                # Data access repositories
│   └── ConnectionManager/           # Database connection management
│
├── HotelMaster_Pro.Model/           # Data models and entities
│   └── Entities/                    # Domain models
│
├── HotelMaster_Pro.Common/          # Shared utilities and helpers
│   ├── Utilities/                   # Helper classes
│   └── Constants/                   # Application constants
│
└── packages/                        # NuGet packages
```

## 🛠️ Technologies Used

- **Language**: C# (92.3%)
- **Database**: SQL Server with T-SQL (7.7%)
- **Framework**: .NET Framework / .NET Core
- **UI**: Windows Forms / WPF
- **Architecture**: N-Tier/Layered Architecture
- **ORM/Data Access**: ADO.NET / Entity Framework (if applicable)
- **Version Control**: Git & GitHub

## 🎯 Getting Started

### For Users

1. Launch the application
2. Log in with your credentials (default admin credentials may be in documentation)
3. Navigate through the dashboard to access different modules
4. Use the reservation module to manage bookings

### For Developers

1. Familiarize yourself with the layered architecture
2. Review the database schema in `HotelMaster_Pro.DB`
3. Explore the business logic in `HotelMaster_Pro.BusinessLogic`
4. UI components are located in `HotelMaster_Pro.UI`
5. Follow C# coding conventions and best practices
6. Ensure proper error handling and validation

### Code Guidelines

- **Use C# conventions**: Follow PascalCase for classes/methods, camelCase for local variables
- **Follow N-Tier Architecture pattern**: Maintain clear separation between UI, Business Logic, Data Access, and Model layers
- **Optimize for maintainability and scalability**: Write clean, testable, and well-documented code

## 👥 Contributors

This project was developed by **Group 6** for BT3101:

<table>
  <tr>
    <td align="center">
      <a href="https://github.com/BeriiiOsu">
        <img src="https://avatars.githubusercontent.com/u/157445482?v=4" width="100px;" alt="BeriiiOsu"/>
        <br />
        <sub><b>BeriiiOsu</b></sub>
      </a>
      <br />
      <sub>25 contributions</sub>
    </td>
    <td align="center">
      <a href="https://github.com/p4trick19">
        <img src="https://avatars.githubusercontent.com/u/225201214?v=4" width="100px;" alt="p4trick19"/>
        <br />
        <sub><b>p4trick19</b></sub>
      </a>
      <br />
      <sub>14 contributions</sub>
    </td>
    <td align="center">
      <a href="https://github.com/maryakult">
        <img src="https://avatars.githubusercontent.com/u/228414234?v=4" width="100px;" alt="maryakult"/>
        <br />
        <sub><b>maryakult</b></sub>
      </a>
      <br />
      <sub>12 contributions</sub>
    </td>
  </tr>
</table>

### 👨‍🏫 Instructor

**Ervin Abiad** - Course Instructor, BT3101

## 🤝 Contributing

This is a course project for BT3101. If you're a team member:

1. Create a feature branch (`git checkout -b feature/AmazingFeature`)
2. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
3. Push to the branch (`git push origin feature/AmazingFeature`)
4. Open a Pull Request

## 📝 License

This project is developed for educational purposes as part of BT3101 coursework.

---

**Note**: This is an academic project developed for learning purposes.
