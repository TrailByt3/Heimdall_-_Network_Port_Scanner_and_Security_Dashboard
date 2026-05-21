<div align="center">

<img src="docs/HeimdallLogo.png" alt="Heimdall Logo" width="120"/>

# Heimdall

### Network Port Scanner & Security Dashboard

*Automated TCP port monitoring · Real-time alerts · Role-based access control*

[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/download/dotnet/10.0)
[![Blazor WASM](https://img.shields.io/badge/Blazor-WebAssembly-7B2FBE?logo=blazor&logoColor=white)](https://dotnet.microsoft.com/apps/aspnet/web-apps/blazor)
[![SignalR](https://img.shields.io/badge/SignalR-Real--time-0078D4?logo=microsoftazure&logoColor=white)](https://learn.microsoft.com/aspnet/core/signalr/introduction)
[![EF Core](https://img.shields.io/badge/EF_Core-SQL_Server-CC2927?logo=microsoftsqlserver&logoColor=white)](https://learn.microsoft.com/ef/core/)
[![License: MIT](https://img.shields.io/badge/License-MIT-22c55e)](LICENSE)
[![Build](https://img.shields.io/badge/Build-Passing-22c55e?logo=github-actions&logoColor=white)](https://github.com/ThorbenSchira/Heimdall/actions)

</div>

---

Heimdall is a full-stack .NET 10 security dashboard that continuously monitors TCP ports across configured network targets.
Critical findings trigger **real-time push alerts via SignalR**, all scan results are fully historised, and access is controlled through a **role-based permission model** (Admin / PenTester / User).

> Built as a full-stack showcase project using **.NET 10**, **Blazor WebAssembly**, a distributed **Background Agent** and a clean **REST + SignalR API** – designed with security and maintainability in mind.

---

## Why Heimdall?

| Pain Point | Heimdall Solution |
|---|---|
| Manual, one-shot port scans | Automated scans at configurable intervals |
| No visibility when a critical port opens | Real-time push alert via SignalR |
| Scan results lost after the session | Full history with pagination & statistics |
| Everyone can do everything | Role-based access: Admin / PenTester / User |
| Scanner hard to control remotely | Start / stop the agent from the dashboard |

---

## Table of Contents

- [Why Heimdall?](#why-heimdall)
- [Architecture](#architecture)
- [Features](#features)
- [Tech Stack](#tech-stack)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Configuration](#configuration)
- [Roles & Permissions](#roles--permissions)
- [REST API Reference](#rest-api-reference)
- [SignalR Hub](#signalr-hub)
- [Project Structure](#project-structure)
- [Process Model](#process-model)

---

## Architecture

Heimdall consists of four projects working together as a distributed system:

```
┌──────────────────┐     HTTPS / Cookie-Auth      ┌──────────────────────┐        ┌─────────────────────┐
│  Heimdall.Client │ ◄──────────────────────────► │   Heimdall.Server    │        │   SQL Server /      │
│  Blazor WASM     │     SignalR (real-time)      │   ASP.NET Core API   │◄──────►│   LocalDB           │
│  (Browser)       │                              │   ASP.NET Identity   │ EF Core│   (persistence)     │
└──────────────────┘                              └──────────┬───────────┘        └─────────────────────┘
                                                             │
                                                HTTPS / X-API-Key + SignalR
                                                             │
                                                  ┌──────────▼───────────┐
                                                  │   Heimdall.Agent     │
                                                  │   BackgroundService  │
                                                  │   (Port Scanner)     │
                                                  └──────────────────────┘
                                                             │
                                                  ┌──────────▼───────────┐
                                                  │   Heimdall.Shared    │
                                                  │   DTOs & Models      │
                                                  └──────────────────────┘
```

| Project | Description |
|---|---|
| **Heimdall.Server** | ASP.NET Core REST API, SignalR Hub, ASP.NET Core Identity, EF Core, SQL Server |
| **Heimdall.Client** | Blazor WebAssembly frontend (Bootstrap 5, MudBlazor) |
| **Heimdall.Agent** | Autonomous .NET `BackgroundService` – runs TCP scans, communicates via API key |
| **Heimdall.Shared** | Shared DTOs and models – referenced by all three projects |

---

## Features

- ⚡ **Real-time Alerts** via SignalR when a critical port is detected
- 🔄 **Automated Scans** at configurable intervals (default: 5 min)
- 🖱️ **Manual On-demand Scans** triggered directly from the dashboard
- 🎛️ **Remote Scanner Control** (enable / disable) from the dashboard
- 🚨 **Critical Port Marking** – automatically triggers an alert
- 📊 **SVG Donut Chart** – safe vs. critical findings over the last 7 days
- 📜 **Paginated Scan History** with sort-by-newest
- 👤 **User Management** – create / delete users and assign roles
- 🔐 **Role-based Access Control** – Admin / PenTester / User

---

## Tech Stack

| Technology | Version | Purpose |
|---|---|---|
| .NET / C# | 10 | Full platform |
| Blazor WebAssembly | .NET 10 | Interactive web frontend |
| ASP.NET Core | .NET 10 | REST API, hosting, middleware |
| ASP.NET Core Identity | .NET 10 | Authentication, roles |
| SignalR | .NET 10 | Real-time communication |
| Entity Framework Core | 10 | ORM, database access |
| SQL Server / LocalDB | – | Data persistence |
| MudBlazor | v9 | UI component library |
| Bootstrap | 5 | Responsive styling |
| Polly | – | HTTP retry strategy (Agent) |

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server or SQL Server LocalDB
- Visual Studio 2022 / 2026 or VS Code with C# Dev Kit

---

## Getting Started

### Option A – Docker (recommended)

**Prerequisite:** [Docker Desktop](https://www.docker.com/products/docker-desktop/)

```bash
git clone https://github.com/ThorbenSchira/Heimdall.git
cd Heimdall

# Copy the env template and fill in your values
cp .env.example .env

# Build and start all containers (DB + Server + Agent)
docker compose up --build
```

Dashboard available at: **http://localhost:8080**

---

### Option B – Local Development

#### 1. Clone the repository

```bash
git clone https://github.com/ThorbenSchira/Heimdall.git
cd Heimdall
```

#### 2. User Secrets – Server

```bash
cd Heimdall.Server
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\\mssqllocaldb;Database=HeimdallDb;Trusted_Connection=True;"
dotnet user-secrets set "InitialAdmin:Email" "admin@heimdall.local"
dotnet user-secrets set "InitialAdmin:Password" "Admin123!"
dotnet user-secrets set "AgentSettings:ApiKey" "your-secret-api-key"
```

#### 3. User Secrets – Agent

```bash
cd Heimdall.Agent
dotnet user-secrets set "AgentSettings:ApiKey" "your-secret-api-key"
dotnet user-secrets set "AgentSettings:ServerUrl" "https://localhost:7139/"
```

> ⚠️ The API key must be **identical** in both Server and Agent.

#### 4. Apply database migrations

```bash
cd Heimdall.Server
dotnet ef database update
```

#### 5. Run

**Two separate terminals:**
```bash
dotnet run --project Heimdall.Server
dotnet run --project Heimdall.Agent
```

**Visual Studio – Multiple startup projects:**  
Right-click Solution → Properties → Multiple Startup Projects → set `Heimdall.Server` and `Heimdall.Agent` to **Start**.

---

## Configuration

### Heimdall.Server – `appsettings.json`

| Key | Description |
|---|---|
| `ConnectionStrings:DefaultConnection` | SQL Server connection string |
| `InitialAdmin:Email` | First admin e-mail (seeded on first start) |
| `InitialAdmin:Password` | First admin password |
| `AgentSettings:ApiKey` | Shared secret API key for the Agent |

### Heimdall.Agent – `appsettings.json`

| Key | Description |
|---|---|
| `AgentSettings:ServerUrl` | URL of the Heimdall Server (e.g. `https://localhost:7139/`) |
| `AgentSettings:ApiKey` | Must match the server configuration |
| `AgentSettings:ScanIntervalMinutes` | Scan interval in minutes (default: `5`) |

> 🔒 **Security note:** Never commit secrets to version control.  
> Use `dotnet user-secrets` for development and environment variables or Azure Key Vault for production.

---

## Roles & Permissions

| Role | Dashboard | Scan History | Control Scanner | Manage Targets | Manage Users |
|---|:---:|:---:|:---:|:---:|:---:|
| **Admin** | ✅ | ✅ | ✅ | ✅ | ✅ |
| **PenTester** | ✅ | ✅ | ✅ | ❌ | ❌ |
| **User** | ✅ | ✅ | ❌ | ❌ | ❌ |

---

## REST API Reference

### Authentication

| Method | Endpoint | Description | Auth |
|---|---|---|---|
| `POST` | `/api/login` | Login | Anonymous |
| `POST` | `/api/login/logout` | Logout | Anonymous |
| `GET` | `/api/user/me` | Current user info | Cookie |

### Scan

| Method | Endpoint | Description | Auth |
|---|---|---|---|
| `POST` | `/api/scan` | Submit scan result | AgentOrAdmin |
| `GET` | `/api/scan` | Paginated scan results | User+ |
| `GET` | `/api/scan/stats` | Statistics – last 7 days | User+ |

### Targets & Ports

| Method | Endpoint | Description | Auth |
|---|---|---|---|
| `GET` | `/api/targets` | List all scan targets | AnyUserOrAgent |
| `POST` | `/api/targets` | Create scan target | AdminOnly |
| `DELETE` | `/api/targets/{id}` | Delete scan target | AdminOnly |
| `GET` | `/api/ports` | List configured ports | AnyUserOrAgent |
| `POST` | `/api/ports` | Create port | AdminOnly |
| `PUT` | `/api/ports/{id}` | Update port | AdminOnly |
| `DELETE` | `/api/ports/{id}` | Delete port | AdminOnly |

### User Management

| Method | Endpoint | Description | Auth |
|---|---|---|---|
| `GET` | `/api/usermanagement` | List all users | AdminOnly |
| `POST` | `/api/usermanagement` | Create user | AdminOnly |
| `DELETE` | `/api/usermanagement/{id}` | Delete user | AdminOnly |

---

## SignalR Hub

**Endpoint:** `/scanhub` · **Policy:** `AnyUserOrAgent`

### Client → Server

| Method | Called by | Description |
|---|---|---|
| `RegisterAsAgent(apiKey)` | Agent | Register agent and validate API key |
| `ToggleScanner(enabled)` | Dashboard | Enable or disable the scanner |
| `RequestSingleScan(target)` | Dashboard | Trigger an immediate scan of one target |

### Server → Browser

| Event | Description |
|---|---|
| `ReceiveScanAlert(ip, port)` | Critical open port detected |
| `UpdateLastScan(ip, timestamp)` | Last scan timestamp updated |
| `ReceiveScannerState(enabled)` | Scanner state changed |
| `NotifySingleScanComplete(ip)` | On-demand scan for IP completed |

### Server → Agent

| Event | Description |
|---|---|
| `UpdateScannerStatus(enabled)` | Scanner command (enable / disable) |
| `ExecuteSingleScan(target)` | On-demand scan command for a single target |

---

## Project Structure

```
Heimdall/
├── Heimdall.Server/
│   ├── Controllers/          # REST API endpoints
│   ├── Data/                 # AppDbContext, DbInitializer (seeding)
│   ├── Hubs/                 # SignalR ScanHub
│   ├── Migrations/           # EF Core migrations
│   ├── Security/             # AgentOrAdminHandler (custom authorization)
│   └── Program.cs            # Startup, DI, middleware pipeline
│
├── Heimdall.Client/
│   ├── Pages/                # Blazor pages (Dashboard, History, Admin …)
│   ├── Services/             # AccountService, AuthenticationStateProvider
│   ├── Shared/               # MainLayout, NavMenu
│   └── Program.cs            # WASM host, service registration
│
├── Heimdall.Agent/
│   ├── Services/             # ScannerService, HeimdallClient, PortScanner, ScannerState
│   ├── AgentSettings.cs      # Configuration model (IOptions)
│   ├── PollyPolicies.cs      # HTTP retry strategy
│   └── Program.cs            # Generic host, DI configuration
│
├── Heimdall.Shared/
│   ├── Roles.cs
│   ├── ScanResult.cs
│   ├── ScanTargets.cs
│   ├── ScanPorts.cs
│   ├── ScanStatDto.cs
│   ├── PagedResult.cs
│   ├── LoginRequest.cs
│   └── UserInfoResponse.cs
│
├── Heimdall.Tests/           # Unit tests (xUnit + Moq)
│   ├── ScanControllerTests
│   ├── UserManagementControllerTests
│   ├── PortScannerTests
│   └── ScannerStateTests
│
└── docs/
    ├── heimdall-fachlich.bpmn   # BPMN 2.0 business process model
    ├── heimdall-fachlich.mmd    # Mermaid process diagram
    ├── diagram.svg              # Architecture diagram
    └── HeimdallLogo.png         # Project logo
```

---

## Process Model

The business process is documented as a **BPMN 2.0** collaboration model in [`docs/heimdall-fachlich.bpmn`](docs/heimdall-fachlich.bpmn).  
It covers three pools — *Monitoring Agent*, *Security Platform (Server)* and *User Dashboard* — with role-specific swim lanes for **Administrator** and **IT-Security Analyst**, including a mandatory JIRA incident ticket step after a real-time alert.

Open with [bpmn.io](https://demo.bpmn.io) or Camunda Modeler.

---

<div align="center">

*Built by [Thorben Schira](https://github.com/ThorbenSchira) · .NET 10 · Blazor WebAssembly · Visual Studio 2026*

</div>
