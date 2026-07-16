# IOT Engineering Dashboard

A full-stack industrial dashboard for real-time monitoring of PLC-connected machines, built using **Raspberry Pi 5**, **Python**, **ASP.NET Core MVC**, and **C#**. Designed for **smart manufacturing lines**, this system provides end-to-end visibility into production metrics across various factory areas like **P1FA Oil Proof**, **P1SA Winding**, **P1FA Wire Harness**, **P1SA Circuit**, **P1SA Press**, and **P1SA Molding**.

---

## 🏗️ Architecture Overview

### 🔌 System Components

- **Raspberry Pi 5 (Python Script)**
  - Communicates with **Keyence PLCs** via socket protocol.
  - Continuously gathers live data from machine sensors.
  - Pushes structured data to a central SQL Server database.

- **ASP.NET Core MVC Web App**
  - Developed in **C#** using the **MVC pattern**.
  - Retrieves and processes data to deliver real-time insights.
  - Features interactive charts, status indicators, and KPIs for each production area.

- **SQL Server Database**
  - Central storage for historical and real-time PLC data.
  - Enables fast querying for visualizations and reporting.

---

## 🧰 Tech Stack

| Layer              | Technology              |
|--------------------|-------------------------|
| Edge Device        | Raspberry Pi 5          |
| Data Collector     | Python                  |
| PLC Interface      | Keyence PLC             |
| Backend Framework  | ASP.NET Core MVC        |
| Backend Language   | C#                      |
| Database           | SQL Server              |
| Frontend View      | Razor / HTML / JS / CSS |
| IDE                | Visual Studio 2022      |

---

## 🏭 Production Areas Covered

- 🔧 **P1FA Oil Proof**  
- 🔩 **P1SA Winding**  
- 🧵 **P1FA Wire Harness**  
- ⚙️ **P1SA Circuit**  
- 🛠️ **P1SA Press**  
- 🧰 **P1SA Molding**

---

## 🧑‍💻 Developer Workflow

### 📡 Raspberry Pi (Python Script)
1. Establish a socket connection with the **Keyence PLC**.
2. Read and format the data from the PLC.
3. Send the data to the database at regular time intervals.

### 🌐 ASP.NET Core MVC Application
1. Clone this repository.
2. Open the solution with **Visual Studio 2022**.
3. Configure your DB connection string in `appsettings.json`.
4. Build and run the solution.
5. View live production metrics via the dashboard in your browser.

---

## 🚀 Getting Started

### Prerequisites

Ensure you have the following installed:

- **Visual Studio 2022** with the following components:
  - .NET SDK
  - SQL Server Management Studio (SSMS) for local database setup
  - C# and ASP.NET Core MVC workloads

- **SQL Server** (Local or Remote) configured to store the collected data.

- **Raspberry Pi 5** with a running Python script to collect data from **Keyence PLC**.

### Steps to Set Up

1. **Clone the Repository**

    ```bash
    git clone https://github.com/SDPPEPI/Oil-Proof-Dashboard.git
    ```

2. **Open the Solution in Visual Studio 2022**

    - Launch **Visual Studio 2022**.
    - Select **File > Open > Project/Solution**.
    - Navigate to the folder where you cloned the repository, and select `IOT-Engineering-Dashboard.sln`.

3. **Configure Database Connection**

    - Open the `appsettings.json` file located in the root directory.
    - Update the `ConnectionStrings` section to point to your **SQL Server** instance.

    ```json
    {
      "ConnectionStrings": {
        "DefaultConnection": "Server=172.29.3.139;Database=db_RaspberryPiHMI;User ID=sa;Password=sa1234a*;TrustServerCertificate=True",
        "EMSConnection": "Server=172.29.3.139;Database=dbEMS;User ID=sa;Password=sa1234a*;TrustServerCertificate=True"
      }
    }
    ```

4. **Build and Run the Project**

    - Click **Build > Build Solution**.
    - After the build is successful, press **F5** or click **Debug > Start Debugging** to launch the application.

---

## 💡 Notes

- **Raspberry Pi Data Collection**: The Raspberry Pi 5 collects data from the Keyence PLC at fixed intervals. Ensure that the Python script is running and correctly connected to the PLC.
- **Database Setup**: If you don't have a local SQL Server instance, you can set up **SQL Server Express** or use a remote SQL Server.
- **Customizing the Dashboard**: The web application uses **ASP.NET Core MVC**. You can easily extend the dashboard with new views, controllers, or custom JavaScript functionality.

---