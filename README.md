# Employee Management System

This is an Employee Management System built with ASP.NET Core MVC, Entity Framework Core, and AdminLTE 2. It provides functionalities to manage employees and their overtime records.

## Features

*   **Employee Management**:
    *   Create, Read, Update, Delete (CRUD) employee records.
    *   Client-side validation for unique NIK (National Identification Number).
    *   Dynamic allowance checkboxes based on employee position.
    *   Prevention of employee deletion if linked to overtime records.
*   **Overtime Management**:
    *   Create, Read, Delete (CRUD) overtime records.
    *   Client-side calculation of actual and calculated overtime hours.
    *   Validation for maximum overtime hours (3 hours).
    *   Date/Time picker for start and finish times.
*   **Database**: Uses SQL Server via Entity Framework Core.
*   **UI**: Integrated with AdminLTE 2 for a responsive and administrative user interface.
*   **Seeding**: Automatic seeding of initial departments, employees, and overtime records.
*   **Pagination**: Pagination implemented for both Employee and Overtime listings.
*   **Error Handling**: Contextual success/error messages displayed using Bootstrap alerts.

## Technologies Used

*   **Backend**: ASP.NET Core MVC (C#)
*   **Database**: SQL Server (Dockerized)
*   **ORM**: Entity Framework Core
*   **Frontend**: HTML, CSS, JavaScript, jQuery, Bootstrap 3 (via AdminLTE 2)
*   **UI Framework**: AdminLTE 2.4.18
*   **Date Picker**: Bootstrap Datepicker with Moment.js

## Setup and Running the Application

Follow these steps to get the application up and running on your local machine.

### Prerequisites

*   [.NET SDK 10.0 or later](https://dotnet.microsoft.com/download)
*   [Docker Desktop](https://www.docker.com/products/docker-desktop) (for running SQL Server)

### 1. Build and Run with Docker Compose

Navigate to the project's root directory in your terminal and build/start the application and SQL Server containers:

```bash
docker compose up --build -d
```

This command will build the ASP.NET Core application image, download the `mcr.microsoft.com/mssql/server:2022-latest` image, and start both the application and SQL Server instances. It also maps local port `1433` to the SQL Server container's `1433` port and local port `8080` to the application container's `80` port. The database files will be persisted in the `./sql_data` directory.

You can verify the container is running with:
```bash
docker compose ps
```

### 2. Access the Application

Open your web browser and navigate to `http://localhost:8080`.

You should see the Dashboard. From the sidebar menu, you can navigate to "Employees" and "Overtime" sections to manage records.

### Database Connection String

The connection string for the SQL Server is configured in `docker-compose.yaml` for the `employeemanagement` service:

```
ConnectionStrings__DefaultConnection=Server=sqlserver,1433;Database=EmployeeManagement;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;
```
This ensures the application connects to the `sqlserver` service within the Docker network.

**Note**: The password `YourStrong@Passw0rd` is set in `docker-compose.yaml` for the `sa` user. In a production environment, always use strong, randomly generated passwords and secure connection methods.

## Troubleshooting

*   **"Cannot connect to the Docker daemon"**: Ensure Docker Desktop is running on your machine.
*   **Application container fails to start**:
    *   Verify both `employeemanagement` and `sqlserver` containers are running (`docker compose ps`).
    *   Check the logs of the `employeemanagement` container for errors (`docker compose logs employeemanagement`).
*   **"LocalDB is not supported on this platform"**: This error occurs if you try to use `(localdb)\mssqllocaldb` on a non-Windows operating system. The `docker compose` setup is designed to avoid this by using a cross-platform SQL Server container.
*   **UI not displaying correctly**: Clear your browser cache or try a hard refresh (Ctrl+F5 or Cmd+Shift+R). Ensure all static files (CSS/JS) from `wwwroot/lib/adminlte_2.4.18/` are accessible.

Feel free to explore the code, contribute, or report issues!