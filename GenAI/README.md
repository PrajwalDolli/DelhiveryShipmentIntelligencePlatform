# 🚚 Delhivery Shipment Intelligence Platform (DSIP)

## Project Overview

The **Delhivery Shipment Intelligence Platform (DSIP)** is a logistics management system developed as part of the Delhivery Graduate Developer Assessment.

The project demonstrates database design, layered architecture, ASP.NET Core Web API development, frontend integration, Python automation, analytics reporting, and responsible use of Generative AI.

---

# Technologies Used

* C#
* .NET 8 ASP.NET Core Web API
* ADO.NET
* SQL Server
* HTML
* CSS
* JavaScript
* Bootstrap
* jQuery
* Python
* Requests
* Pandas
* GitHub Copilot
* ChatGPT

---

# Database Setup

## Database Name

```text
DelhiveryDB
```

## Steps to Run SQL Scripts

1. Open **SQL Server Management Studio (SSMS)**.
2. Connect to your SQL Server instance.
3. Open the SQL scripts from the **Database** folder.
4. Execute the scripts in the following order:

   * Create Database
   * Create Tables
   * Insert Sample Data
   * Create Stored Procedures
5. Verify that the database **DelhiveryDSIP has been created successfully.**

---

# Connection String

Update the connection string inside **appsettings.json**.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=<SERVER_NAME>;Database=DelhiveryDSIP;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

If SQL Authentication is used:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=<SERVER_NAME>;Database=DelhiveryDSIP;User Id=<USERNAME>;Password=<PASSWORD>;TrustServerCertificate=True;"
  }
}
```

**Note:** Do not store real passwords in the repository.

---

# Running the Application

## 1. Start the Console Application

1. Open the solution in Visual Studio.
2. Set **Delhivery.ConsoleApp** as the Startup Project.
3. Press **F5** or **Ctrl + F5**.

---

## 2. Start the ASP.NET Core API

1. Set **Delhivery.API** as the Startup Project.
2. Press **F5**.

The API runs on:

```text
http://localhost:5218
```

Useful endpoints:

```text
GET    /api/shipments
GET    /api/shipments/stats
POST   /api/shipments
PUT    /api/shipments/{id}
DELETE /api/shipments/{id}
```

---

## 3. Start the Frontend

When the API starts, the frontend opens automatically using:

```text
http://localhost:5218/index.html
```

---

## 4. Run the Python Analytics Report

Open the **Python** folder in VS Code.

Install dependencies:

```bash
pip install -r requirements.txt
```

Generate the report:

```bash
python report.py
```

Generate the report and export CSV:

```bash
python report.py --export
```

The exported CSV file will be created in:

```text
Python/Exports/
```

---

# Project Structure

```text
Delhivery.ShipmentIntelligencePlatform
│
├── Delhivery.API
├── Delhivery.ConsoleApp
├── Delhivery.Data
├── Delhivery.Domain
├── Database
├── Python
│   ├── report.py
│   ├── requirements.txt
│   └── Exports
├── UI
├── COPILOT_LOG.md
├── PROMPT_LOG.md
├── REFLECTION.md
└── README.md
```

---

# Features

* Shipment Booking
* Shipment Tracking
* Update Shipment Status
* Delete Shipment
* Shipment Statistics
* Custom Exception Handling
* Python End-of-Day Analytics Report
* CSV Export
* AI Usage Documentation

---

# Known Issues / Incomplete Sections

* The project currently uses a local SQL Server instance and localhost API URL. These values should be updated for deployment to another environment.
* The Python analytics report requires the ASP.NET Core API to be running before execution.
* The application does not include authentication or authorization because it was outside the scope of the assessment.

---

# Documentation

The repository also contains:

* **COPILOT_LOG.md** – AI assistant usage log.
* **PROMPT_LOG.md** – Prompt engineering iterations.
* **REFLECTION.md** – Reflection on the use of AI during development.

---

# Author

**Prajwal Dolli**

Graduate Developer Assessment

Delhivery Shipment Intelligence Platform (DSIP)
