# QR Attendance Students System

This project is a complete attendance tracking system designed for universities and training centers. It allows instructors to manage attendance using QR codes and enables students to check in easily using their mobile devices.

---

## 📘 Business Logic Overview

The system is based on a simple but effective concept:
1. **Instructor Authentication:**  
   Instructors log in using their credentials to access their dashboard.
2. **Session Management:**  
   Instructors can start new attendance sessions. Each session generates a **unique QR code** that students scan.
3. **QR-Based Attendance:**  
   Students scan the QR code to mark their attendance. The scan is validated through the backend API to ensure:
   - The QR belongs to an active session.
   - The student is enrolled in that course.
   - The scan timestamp is within the valid time window.
4. **Attendance Reports:**  
   Instructors can view attendance history for each course and session.

The system ensures data integrity and prevents double attendance using unique tokens per session.

---

## ⚙️ Technical Overview

### 🧩 Architecture

The solution follows a **Clean Architecture** structure:

This layered design separates concerns:
- `CORE` holds entities and contracts.
- `APPLICATION` defines services and interfaces.
- `INFRASTRUCTURE` implements data persistence.
- `API` exposes endpoints for external communication.
- `WEB` provides the user interface for instructors and admins.

---

### 🛠️ Technologies Used

- **.NET 8** 
- **Entity Framework Core**
- **MS SQL Server**
- **LINQ**
- **Repository Pattern + Service Layer**
- **Session-based Authentication**
- **JavaScript (Frontend)**
- **Bootstrap 5**
- **QR Code Generator / Reader Integration**

---

## 🚀 How to Run the Project

  1. Open the Solution:
  Open the .sln file in Visual Studio 2022 (or later).
  2.Configure the Database
      ```bash
      "ConnectionStrings": {
        "DefaultConnection": "Server=.;Database=AttendanceStudentsDB;Integrated Security=SSPI;TrustServerCertificate=True;MultipleActiveResultSets=True"
      }
  Then open Package Manager Console and run:
  
      update-database
  
  3. Configure Local Network IPs:
  To run on a LAN or production-like setup, set your machine’s IP address in both launchSettings.json files.
  
  Example for WEB (frontend)
  
      "applicationUrl": "http://0.0.0.0:7297"
  Example for API (backend) In appsettings.json:
  
      "FrontendBaseUrl": "http://192.168.8.105:7297"
  
  And in Attendance.API/launchSettings.json, keep the applicationUrl to your preferred port (ex: http://0.0.0.0:7083).

##Run the Projects

  Make sure both projects are set as startup:
  
    Attendance.API
    Attendance.WEB
    Then run (F5) in Visual Studio.

  You should be able to access:

    Frontend: http://192.168.x.x:7297
    API: http://192.168.x.x:7083

  Default Credentials: admin , admin 

##Deployment Notes

To deploy externally or on a production server:

  1. Publish both API and WEB to IIS or Docker.

  2. Update the IPs in both appsettings.json and launchSettings.json to public domain or server IP.

  3. Ensure CORS in the API allows the frontend domain:

    
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowFrontend",
            p => p.WithOrigins("https://your-domain.com")
                  .AllowAnyHeader()
                  .AllowAnyMethod());
    });

