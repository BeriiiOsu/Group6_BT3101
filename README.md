# HotelMaster Pro

A layered C# + SQL Server solution for managing hotel reservations, room availability, billing, and guest services.

## ✨ Features
- Reservation, check-in, and check-out workflows
- Room, guest, and service catalogs
- Billing with PDF
- Role-based access (Admin, FrontDesk)
- Activity logging and error handling
- Email Sending Process

## 🏗 Architecture
| Layer | Description |
| --- | --- |
| `HotelMaster_Pro.UI` | WinForms presentation layer |
| `HotelMaster_Pro.BusinessLogic` | Controllers, repositories, validation |
| `HotelMaster_Pro.Common` | Utilities (logging, database helpers, export functions) |
| `HotelMaster_Pro.Model` | DTOs shared across layers |
| `HotelMaster_Pro.DB` | SQL schema, views, stored procedures, seed scripts |

## 🚀 Getting Started
1. `git clone https://github.com/BeriiiOsu/Group6_BT3101.git`
2. Open `HotelMaster_Pro.UI.sln` in Visual Studio 2019/2022
3. Restore NuGet packages (`Update-Package -reinstall`)
4. Create `HotelMasterProDB` in SQL Server and run scripts from `HotelMaster_Pro.DB`
5. Update the `HotelMasterProDB` connection string in each `App.config`
6. Build and run (F5)

## 🛠 Tech Stack
- C# (.NET Framework 4.7.2)
- SQL Server (T-SQL, views, stored procedures)
- ADO.NET (async DB utilities)
- WinForms + Krypton Toolkit

## 📁 Key Paths
- UI Forms: `HotelMaster_Pro.UI/*`
- Business Controllers: `HotelMaster_Pro.BusinessLogic/Controller/*`
- Data Access: `HotelMaster_Pro.BusinessLogic/Repository/*`
- Utilities: `HotelMaster_Pro.Common/Utilities/*`
- Models: `HotelMaster_Pro.Model/*`
- Database Scripts: `HotelMaster_Pro.DB/*`

## 👥 Contributors (Group 6, BT3101)

<table>
  <tr>
    <td align="center">
      <a href="https://github.com/BeriiiOsu">
        <img src="https://avatars.githubusercontent.com/u/157445482?v=4" width="100px;" alt="BeriiiOsu"/>
        <br /><sub><b>BeriiiOsu</b></sub><br /><sub>25 contributions</sub>
      </a>
    </td>
    <td align="center">
      <a href="https://github.com/p4trick19">
        <img src="https://avatars.githubusercontent.com/u/225201214?v=4" width="100px;" alt="p4trick19"/>
        <br /><sub><b>p4trick19</b></sub><br /><sub>14 contributions</sub>
      </a>
    </td>
    <td align="center">
      <a href="https://github.com/maryakult">
        <img src="https://avatars.githubusercontent.com/u/228414234?v=4" width="100px;" alt="maryakult"/>
        <br /><sub><b>maryakult</b></sub><br /><sub>12 contributions</sub>
      </a>
    </td>
  </tr>
</table>

### 👨‍🏫 Instructor
**Ervin Abiad** — BT3101 Course Instructor

## 📝 License
Educational project for BT3101; not intended for production use.
