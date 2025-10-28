# Task Management Application

A full-stack task management application built with **ASP.NET Core 9.0** (backend) and **Vue.js 3** with TypeScript (frontend), demonstrating Clean Architecture principles.


## Overview

This is a simple task management application that allows users to:

- Create tasks with a title and description
- View all tasks
- Mark tasks as complete/incomplete
- Persist data during runtime (in-memory database)

The application demonstrates:

- Clean Architecture with proper separation of concerns
- Dependency Injection patterns
- RESTful API design with Minimal APIs
- Modern frontend development with Vue 3
- TypeScript for type safety

## Architecture

The backend follows **Clean Architecture** with four distinct layers:

### Layer Responsibilities

- **Core**: Contains domain entities (`TaskItem`, `BaseEntity`) and repository interfaces. No dependencies on other layers.
- **Application**: Business logic, service interfaces, and DTOs. Depends only on Core.
- **Infrastructure**: Data access implementation with EF Core and in-memory database. Implements Core interfaces.
- **API**: HTTP endpoints using ASP.NET Core Minimal APIs. Orchestrates the application layers.

The frontend uses a **component-based architecture** with composables for API communication.

## Tech Stack

### Backend

- **Framework**: ASP.NET Core 9.0
- **Language**: C#
- **Database**: Entity Framework Core with In-Memory Provider
- **API Style**: Minimal APIs

### Frontend

- **Framework**: Vue.js 3.5.22
- **Language**: TypeScript 5.9.0
- **API Communication**: Fetch API

---

## Prerequisites

Ensure you have the following installed:

### Backend

- **.NET 9.0 SDK** or later
  - Download: https://dotnet.microsoft.com/download/dotnet/9.0
  - Verify: `dotnet --version`

### Frontend

- **Node.js**
  - Download: https://nodejs.org/
  - Verify: `node --version`
- **npm** (comes with Node.js)
  - Verify: `npm --version`

---

## Setup Instructions

### 1. Clone the Repository

```bash
git clone https://github.com/luisdeol/task-management-tht.git
cd task-management-tht
```

### 2. Backend Setup

Navigate to the backend directory:

```bash
cd TaskManagement
```

Build the solution:

```bash
dotnet build
```

### 3. Frontend Setup

Navigate to the frontend directory:

```bash
cd ../taskmanagement-app
```

Install dependencies:

```bash
npm install
```

---

## Running the Application

You need to run both the backend and frontend servers.
You can do it by opening two terminal windows.

**Terminal 1 - Backend:**

```bash
cd TaskManagement
dotnet run --project TaskManagement.API
```

The backend API will start at: **http://localhost:5228**

**Terminal 2 - Frontend:**

```bash
cd taskmanagement-app
npm run dev
```

The frontend will start at: **http://localhost:5173**

### Access the Application

Open your browser and navigate to:

- **Frontend**: http://localhost:5173
- **Backend API**: http://localhost:5228/api/tasks

---

## Future Improvements

- Testing (Unit, Integrationm E2E)
- Task Filtering and Sorting
- Due Dates
- Task Editing and Deletion
- Real Database
- Global Exception Handling
- API Versioning
- Pagination
- Input Validation
- Logging
- Monitoring
