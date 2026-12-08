# 🏥 MedLink — Smart Medical Records Management System

**A Full-Stack Healthcare Management Platform built with ASP.NET Core Web API and Angular.**

MedLink is a healthcare management system designed to centralize patient medical records and improve collaboration between healthcare professionals and hospitals. It provides secure access to patient information, medical record management, role-based authorization, emergency access, and activity auditing.

---

## 🚀 Key Features

### 🔐 Authentication & Authorization
- Secure user authentication using JWT.
- Role-Based Access Control (RBAC).
- Protected routes and API endpoints.
- Account activation and password management.
- Secure authorization for different user roles.

### 👤 Patient Management
- Patient registration and profile management.
- National ID-based patient identification.
- Patient search and profile retrieval.
- Centralized patient information.

### 🩺 Medical Records
- Create and manage patient medical records.
- Organize medical documents and attachments.
- Access patient medical history.
- Support medical record management workflows.

### 🚨 Emergency Access (Break-the-Glass)
- Emergency access workflow for critical situations.
- Requires a justification for emergency access.
- Records emergency access activities for auditing.

### 📋 Audit Logging
- Track access to sensitive patient information.
- Record user activities and emergency access events.
- Improve accountability and transparency.

### 🏥 Hospital & Staff Management
- Hospital management.
- Staff account management.
- User and staff administration.

### 🎨 Angular Frontend
- Modern responsive user interface.
- Authentication and protected navigation.
- Reusable components and services.
- HTTP Interceptors for authentication.
- Route Guards for access protection.
- Organized feature-based architecture.

---

## 🏗️ System Architecture

MedLink follows **Clean Architecture** principles to maintain separation of concerns, maintainability, and scalability.

```text
MedLink/
│
├── MedLink.API/
│   ├── Controllers/
│   ├── Extensions/
│   └── ...
│
├── MedLink.Application/
│   ├── DTOs/
│   ├── Interfaces/
│   ├── Services/
│   └── ...
│
├── MedLink.Domain/
│   ├── Entities/
│   ├── Enums/
│   └── ...
│
├── MedLink.Infrastructure/
│   ├── Data/
│   ├── Identity/
│   ├── Repositories/
│   └── Services/
│
└── Frontend/
    ├── src/
    │   └── app/
    │       ├── core/
    │       ├── features/
    │       └── shared/
    │
    └── package.json
```

### Backend Layers

| Layer | Responsibility |
|---|---|
| API | HTTP endpoints, controllers, and request handling |
| Application | Business logic, DTOs, and service contracts |
| Domain | Core business entities and domain rules |
| Infrastructure | Database access, repositories, and external services |

### Frontend Architecture

The Angular application is organized into:

- **Core:** Authentication, guards, interceptors, models, and services.
- **Features:** Authentication, patients, medical records, hospitals, staff, and audit.
- **Shared:** Reusable UI components.

---

## 🛠️ Technology Stack

### Backend
- C#
- ASP.NET Core Web API
- .NET 10
- Entity Framework Core
- SQL Server
- JWT Authentication
- AutoMapper
- LINQ
- Clean Architecture
- Dependency Injection

### Frontend
- Angular
- TypeScript
- HTML5
- CSS3
- RxJS

### Development Tools
- Visual Studio
- Visual Studio Code
- Git & GitHub
- Postman
- Swagger / OpenAPI

---

## ⚙️ Getting Started

### Prerequisites

Make sure you have installed:

- .NET 10 SDK
- Node.js and npm
- Angular CLI
- SQL Server
- Git

### 1. Clone the Repository

```bash
git clone https://github.com/ElsayedAli1/medlink.git
```

```bash
cd medlink
```

### 2. Configure the Backend

Configure your database connection string and application settings in:

```text
MedLink.API/appsettings.json
```

Update the connection string according to your SQL Server configuration.

### 3. Apply Database Migrations

If migrations are already available:

```bash
dotnet ef database update --project MedLink.Infrastructure --startup-project MedLink.API
```

### 4. Run the Backend

```bash
dotnet restore
```

```bash
dotnet run --project MedLink.API
```

The API will start on the configured application URL.

### 5. Configure the Angular Frontend

Open a new terminal:

```bash
cd Frontend
```

Install dependencies:

```bash
npm install
```

### 6. Run Angular

```bash
ng serve
```

Open your browser:

```text
http://localhost:4200
```

---

## 🔒 Security & Privacy

MedLink is designed with healthcare data privacy and security considerations in mind.

Key security considerations include:

- Authentication and role-based authorization.
- Controlled access to patient medical information.
- Emergency access justification.
- Audit logging for sensitive operations.
- Secure configuration management.

---

## 🎯 Project Goals

- Build a complete Full-Stack healthcare application.
- Apply Clean Architecture in ASP.NET Core.
- Integrate Angular with a RESTful Web API.
- Implement secure authentication and authorization.
- Improve patient data accessibility and accountability.
- Demonstrate practical enterprise-level application development.

---


## 👨‍💻 Developer

**Elsayed Ali**

Full-Stack .NET Developer

- GitHub: [ElsayedAli1](https://github.com/ElsayedAli1)
- Project Repository: [MedLink](https://github.com/ElsayedAli1/medlink)

---

⭐ If you find this project interesting, feel free to explore the source code!