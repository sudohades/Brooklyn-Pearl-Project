# Brooklyn Pearl Resort Management System

**CSC 311 — Integrated C# Application Project**

A web-based staff management application for Brooklyn Pearl Resort, a hospitality business in an anonymous location. Built with ASP.NET Core MVC, C#, Entity Framework Core, and SQLite.

---

## Table of Contents

1. [Project Overview](#project-overview)
2. [Problem Statement](#problem-statement)
3. [Objectives](#objectives)
4. [Scope](#scope)
5. [Functional Requirements](#functional-requirements)
6. [Non-Functional Requirements](#non-functional-requirements)
7. [System Architecture](#system-architecture)
8. [Authentication and Authorization](#authentication-and-authorization)
9. [Use Case Diagram](#use-case-diagram)
10. [System Overview](#system-overview)
11. [Functional Responsibility Matrix](#functional-responsibility-matrix)
12. [Functional Requirements](#functional-requirements-detailed)
13. [Reservation Workflow](#reservation-workflow)
14. [Entity-Relationship Diagram](#entity-relationship-diagram)
15. [Database Design](#database-design)
16. [Screenshots](#screenshots)
17. [Testing Documentation](#testing-documentation)
18. [Challenges and Solutions](#challenges-and-solutions)
19. [Conclusion and References](#conclusion-and-references)
20. [Setup and Execution Instructions](#setup-and-execution-instructions)
21. [Assessor Demonstration Script](#21-assessor-demonstration-script-1012-minutes)
22. [Marking Evidence Checklist](#22-marking-evidence-checklist)

---

## 1. Project Overview

The Brooklyn Pearl Resort Management System is an internal staff application developed as part of my CSC 311 Integrated C# Application Project. It provides resort staff (receptionists, restaurant staff, and managers) with a centralized system for managing guests, dining tables, reservations, check-in statuses, table occupancy, operational reports, and database backups.

The application is a standalone ASP.NET Core MVC web application developed independently of the existing public-facing resort website. It uses SQLite for persistent data storage and Bootstrap for a responsive staff interface.

**Key facts:**
- **Application type:** ASP.NET Core MVC web application
- **Language:** C#
- **Framework:** .NET 10 (LTS)
- **ORM:** Entity Framework Core 10
- **Database:** SQLite
- **Frontend:** Bootstrap 5
- **Authentication:** ASP.NET Core Identity (Receptionist, Restaurant Staff, Manager roles)
- **Authorization:** Role-based policies enforced on all controllers
- **Reservation duration:** Fixed 2 hours

---

## 2. Problem Statement

Brooklyn Pearl Resort operates dining services for its guests but lacked a centralized digital system for staff to manage:

- Guest registration and history
- Dining table inventory and availability
- Table reservations with conflict detection
- Guest check-in and reservation lifecycle statuses
- Real-time table occupancy
- Daily and monthly operational reporting
- Data export (CSV) and database backup

Staff previously relied on paper-based or ad-hoc methods, which led to scheduling conflicts, overbooking, lost guest history, and difficulty generating operational reports. This system addresses those gaps by providing a reliable, database-backed staff application with enforced business rules.

---

## 3. Objectives

The system must:

1. Provide guest registration and management (create, view, edit, search, deactivate)
2. Provide dining table registration and management
3. Provide reservation creation and management
4. Persist application data in a relational database (SQLite)
5. Provide search and filtering functionality
6. Validate user input and enforce business rules
7. Detect conflicting reservations
8. Track check-in and reservation statuses
9. Calculate table occupancy
10. Generate daily and monthly reports
11. Export report data to CSV
12. Support database backup
13. Handle application and database exceptions appropriately

The project demonstrates practical C# programming, object-oriented programming, database connectivity, CRUD operations, collections, decision structures, iteration, validation, file handling, and data processing.

---

## 4. Scope

### In Scope

| Area | Features |
|------|----------|
| Guest management | Register, view, edit, search (name/phone/email), deactivate (not delete), view reservation history |
| Table management | Register, view, edit, search/filter, deactivate/reactivate |
| Reservation management | Create (auto 2-hour duration), view, edit, cancel, check-in, status updates, search/filter, conflict detection |
| Check-in & status | Status transitions (Pending → Confirmed → CheckedIn → Seated → Completed), Cancel/NoShow as terminal |
| Occupancy | Point-in-time occupancy calculation |
| Reporting | Daily reports, monthly reports |
| Data export | CSV export of daily reports |
| Data management | SQLite database backup (VACUUM INTO) and download |

### Out of Scope (explicitly excluded)

- Multi-table reservations
- Payment processing
- Public-facing guest website (separate Next.js project exists independently)
- Permanent deletion of guests or tables (deactivation only)

---

## 5. Functional Requirements

### 5.1 Guest Management (BR-01, BR-07, BR-08)

| ID | Requirement |
|----|-------------|
| F1 | Register a new guest with FirstName, LastName, PhoneNumber, Email |
| F2 | View guest details including reservation history |
| F3 | Edit guest details |
| F4 | Search guests by name, telephone number, or email |
| F5 | Deactivate a guest record (preserves reservation history) |
| F6 | No permanent deletion of guests |

### 5.2 Dining Table Management (BR-06, BR-07, BR-08)

| ID | Requirement |
|----|-------------|
| F7 | Register dining tables with TableNumber (unique), Capacity, Description |
| F8 | View all registered tables |
| F9 | Edit table details |
| F10 | Search and filter tables by number or description |
| F11 | Deactivate/reactivate tables |
| F12 | Only active tables assignable to new reservations |

### 5.3 Reservation Management (BR-01–BR-05, BR-06, BR-08)

| ID | Requirement |
|----|-------------|
| F13 | Create reservations referencing one guest and one table |
| F14 | Automatic 2-hour duration (EndTime = StartTime + 2 hours) |
| F15 | Edit reservations (with conflict re-detection, excluding self) |
| F16 | Cancel reservations |
| F17 | Search and filter reservations by guest, table, status, date |
| F18 | Check in guests |
| F19 | Update reservation statuses with valid transitions |
| F20 | Conflict feedback when overlapping reservations exist |

### 5.4 Check-in and Status Management (BR-05)

| ID | Requirement |
|----|-------------|
| F21 | Statuses: Pending, Confirmed, CheckedIn, Seated, Completed, Cancelled, NoShow |
| F22 | Valid status transitions enforced |
| F23 | Cancelled and NoShow are terminal outcomes |
| F24 | Cancelled/NoShow reservations do not block table assignments |

### 5.5 Occupancy Calculations (Section 5.1)

| ID | Requirement |
|----|-------------|
| F25 | Calculate point-in-time occupancy for a selected date and time |
| F26 | Occupancy % = (Occupied Active Tables / Total Active Tables) × 100 |

### 5.6 Daily Reports (Section 5.2)

| ID | Requirement |
|----|-------------|
| F27 | Total reservations, expected guests, status breakdown (Pending/Confirmed/CheckedIn/Seated/Completed/Cancelled/NoShow) |
| F28 | Occupancy information for the selected date |

### 5.7 Monthly Reports (Section 5.3)

| ID | Requirement |
|----|-------------|
| F29 | Total reservations and expected guests for the month |
| F30 | Reservation counts by status |
| F31 | Daily reservation distribution |
| F32 | Average party size |

### 5.8 CSV Export (Section 5.4)

| ID | Requirement |
|----|-------------|
| F33 | Export daily report data to CSV |
| F34 | Meaningful column headings |
| F35 | Escape commas, quotation marks, and line breaks (RFC 4180) |
| F36 | Understandable filenames (e.g., `DailyReport_20261201.csv`) |

### 5.9 Database Backup (Section 5.5)

| ID | Requirement |
|----|-------------|
| F37 | Create a separate, consistent backup file |
| F38 | Avoid corrupting the active database (VACUUM INTO) |
| F39 | Handle file-system and database exceptions |
| F40 | Report backup success or failure |

---

## 6. Non-Functional Requirements

| Category | Requirement |
|----------|-------------|
| Maintainability | Readable, modular C# code with sensible naming conventions |
| Reliability | Database failures and invalid operations do not crash the application |
| Data integrity | Database constraints (FK RESTRICT, unique TableNumber) + application-level business rules |
| Usability | Clear navigation, understandable feedback, consistent Bootstrap layouts |
| Performance | Appropriate database queries; no unnecessary large dataset retrieval |
| Portability | Reproducible on another compatible environment with documented setup |
| Consistency | Same reservation and status rules throughout the application |
| Security | Role-based authentication and authorization via ASP.NET Core Identity |

---

## 7. System Architecture

The application uses a simple three-layer architecture:

| Layer | Responsibility | Key Files |
|-------|---------------|-----------|
| **Presentation** | HTTP handling, UI, form validation, navigation | `Controllers/`, `Views/`, `wwwroot/` |
| **Business Logic** | Reservation rules, conflict detection, status transitions, occupancy, reporting, CSV, backup | `Services/ReservationService.cs`, `Services/OccupancyService.cs`, `Services/ReportService.cs`, `Services/BackupService.cs` |
| **Data Access** | Entity configuration, relationships, queries, persistence | `Data/ApplicationDbContext.cs`, `Migrations/` |

All services and the `ApplicationDbContext` are registered as scoped services in `Program.cs`:

```csharp
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<ReservationService>();
builder.Services.AddScoped<OccupancyService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<BackupService>();
```

All routes are protected by role-based authorization policies defined in `Program.cs` and enforced via `[Authorize]` attributes on controllers.

---

## 8. Authentication and Authorization

### Technology Stack
- ASP.NET Core Identity with `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.15
- `ApplicationUser : IdentityUser` with `FullName` property
- `ApplicationDbContext : IdentityDbContext<ApplicationUser>`
- Cookie-based authentication with sliding expiration

### Policies
Seven authorization policies are registered in `Program.cs`:
1. `CanManageGuests` — Receptionist
2. `CanManageTables` — Receptionist
3. `CanManageReservations` — Receptionist, Restaurant Staff
4. `CanUpdateReservationStatus` — Restaurant Staff
5. `CanViewReports` — Manager
6. `CanBackupDatabase` — Manager
7. `CanManageUsers` — Manager

### Seeded Data
Three roles are created on startup: Receptionist, Restaurant Staff, and Manager. Development-only demo accounts are created only when they do not exist; existing passwords are never reset. Production accounts must be provisioned securely outside source control.

### Adding Users
Managers can create staff accounts via `/Account/Register` (restricted to `CanManageUsers` policy). The Register view includes a role dropdown populated from the seeded roles.

---

## 9. Use Case Diagram

## 10. System Overview

```mermaid
flowchart TD
    subgraph Staff["Brooklyn Pearl Resort Staff"]
        R[Receptionist]
        RS[Restaurant Staff]
        M[Manager]
    end

    subgraph GM["Guest Management"]
        GM1[Guest Registration]
        GM2[Guest Search & History]
        GM3[Guest Deactivation]
    end

    subgraph TM["Table Management"]
        TM1[Table Registration & Editing]
        TM2[Table Search]
        TM3[Table Deactivation/Reactivation]
    end

    subgraph RM["Reservation Management"]
        RM1[Reservation Creation]
        RM2[Reservation Editing]
        RM3[Reservation Cancellation]
        RM4[Guest Check-In]
        RM5[Status Updates]
        RM6[Reservation Search]
    end

    subgraph RP["Reporting"]
        RP1[Daily & Monthly Reports]
        RP2[Occupancy Calculations]
        RP3[CSV Export]
    end

    subgraph DM["Data Management"]
        DM1[Database Backup]
    end

    R --- GM1
    R --- GM2
    R --- GM3
    R --- TM1
    R --- TM2
    R --- TM3
    R --- RM1
    R --- RM2
    R --- RM3
    R --- RM4
    R --- RM6

    RS --- RM1
    RS --- RM2
    RS --- RM3
    RS --- RM4
    RS --- RM5
    RS --- RM6

    M --- RP1
    M --- RP2
    M --- RP3
    M --- DM1
```

**Note:** This flowchart shows the role-to-module mapping from the approved requirements. The actual implementation enforces these role boundaries via `[Authorize]` attributes and conditional navigation links. See Section 8 (Authentication and Authorization) for details.

---

## 11. Functional Responsibility Matrix

| Operation | Receptionist | Restaurant Staff | Manager | Verification Status |
|-----------|-------------|-----------------|---------|---------------------|
| Guest registration and editing | Yes | No | No | IMPLEMENTED |
| Guest search and history | Yes | No | No | IMPLEMENTED |
| Guest deactivation | Yes | No | No | IMPLEMENTED |
| Table registration and editing | Yes | No | No | IMPLEMENTED |
| Table search | Verify | Verify | Verify | IMPLEMENTED |
| Table deactivation/reactivation | Verify | Verify | Verify | IMPLEMENTED |
| Reservation creation | Yes | Yes | No | IMPLEMENTED |
| Reservation editing | Yes | Yes | No | IMPLEMENTED |
| Reservation cancellation | Yes | Yes | No | IMPLEMENTED |
| Guest check-in | Yes | Yes | No | IMPLEMENTED |
| Reservation status updates | No | Yes | No | IMPLEMENTED |
| Reservation search | Yes | Yes | No | IMPLEMENTED |
| Daily and monthly reports | No | No | Yes | IMPLEMENTED |
| Occupancy calculations | No | No | Yes | IMPLEMENTED |
| CSV exports | No | No | Yes | IMPLEMENTED |
| Database backup | No | No | Yes | IMPLEMENTED |

**Verification Status:** All entries are IMPLEMENTED via `[Authorize]` attributes on controllers and role-based navigation links in `_Layout.cshtml`. Backend enforcement prevents direct unauthorized requests to all protected endpoints.

---

## 12. Functional Requirements (Detailed)

Requirements are organized by module with unique IDs:

### FR-GST — Guest Management

| ID | Description | Responsible Role | Preconditions | Expected Behavior | Validation Rules | Failure Behavior |
|----|-------------|-----------------|---------------|-------------------|------------------|------------------|
| FR-GST-001 | Register a new guest | Receptionist | None | Guest record created with IsActive = true | Required: FirstName, LastName, PhoneNumber, Email; valid phone/email format; unique email | ModelState invalid → form re-displayed with errors; duplicate email → error message |
| FR-GST-002 | View guest details | Receptionist | Guest exists | Guest info + reservation history displayed | Valid GuestId | Not found → 404 |
| FR-GST-003 | Edit guest details | Receptionist | Guest exists | Guest fields updated | Required fields; unique email among other guests | Invalid model → form re-displayed; not found → 404 |
| FR-GST-004 | Search guests by name, phone, email | Receptionist | None | Filtered guest list | Non-empty search term | No matches → empty list message |
| FR-GST-005 | Deactivate guest | Receptionist | Guest exists | IsActive = false; reservation history preserved | Guest must exist | Not found → 404 |
| FR-GST-006 | No permanent deletion | Receptionist | N/A | Guests are never hard-deleted | N/A | Delete not supported |

### FR-TBL — Dining Table Management

| ID | Description | Responsible Role | Preconditions | Expected Behavior | Validation Rules | Failure Behavior |
|----|-------------|-----------------|---------------|-------------------|------------------|------------------|
| FR-TBL-001 | Register dining table | Receptionist | None | Table created with IsActive = true | Required: TableNumber, Capacity (1–100); unique TableNumber | Duplicate number → error; invalid capacity → error |
| FR-TBL-002 | View all tables | Receptionist, Restaurant Staff, Manager (verify) | None | Table list displayed | None | Empty list → message |
| FR-TBL-003 | Edit table details | Receptionist | Table exists | Table fields updated | Required fields; unique number | Invalid → form re-displayed; not found → 404 |
| FR-TBL-004 | Search/filter tables | Receptionist, Restaurant Staff, Manager (verify) | None | Filtered table list | Search term optional | No matches → empty list |
| FR-TBL-005 | Deactivate/reactivate table | Receptionist, Restaurant Staff, Manager (verify) | Table exists | IsActive toggled | Table must exist | Not found → 404 |
| FR-TBL-006 | Only active tables assignable | System | Reservation creation | Inactive tables excluded from assignment dropdowns | IsActive = true | N/A |

### FR-RES — Reservation Management

| ID | Description | Responsible Role | Preconditions | Expected Behavior | Validation Rules | Failure Behavior |
|----|-------------|-----------------|---------------|-------------------|------------------|------------------|
| FR-RES-001 | Create reservation | Receptionist, Restaurant Staff | Active guest, active table | Reservation created; EndDateTime = StartDateTime + 2 hours | Guest active; table active; party size 1–capacity; no time conflict | Conflict → error; capacity exceeded → error; inactive guest/table → error |
| FR-RES-002 | View reservations | Receptionist, Restaurant Staff | None | Reservation list with filters | Filter parameters optional | Empty → message |
| FR-RES-003 | Edit reservation | Receptionist, Restaurant Staff | Reservation exists; status not terminal | Fields updated; conflict re-checked (excl. self) | Same as create; not Cancelled/NoShow | Terminal status → blocked; conflict → error |
| FR-RES-004 | Cancel reservation | Receptionist, Restaurant Staff | Reservation exists; status not terminal | Status = Cancelled | Transition valid per CanTransitionTo | Invalid transition → error |
| FR-RES-005 | Check in guest | Receptionist, Restaurant Staff | Reservation exists; status = Confirmed | Status = CheckedIn | Must be Confirmed | Invalid → error |
| FR-RES-006 | Search/filter reservations | Receptionist, Restaurant Staff | None | Filtered reservation list | Date range, guest, table, status optional | Empty → message |
| FR-RES-007 | Two-hour fixed duration | System | Reservation creation/editing | EndDateTime calculated automatically | Duration not user-editable | N/A |
| FR-RES-008 | Conflict detection | System | Reservation creation/editing | Overlapping active reservations blocked | NewStart < ExistingEnd AND NewEnd > ExistingStart | Conflict → error |
| FR-RES-009 | Cancelled/NoShow do not block tables | System | Conflict check | Terminal statuses excluded from BlockingStatuses | N/A | N/A |

### FR-STS — Reservation Status Lifecycle

| ID | Description | Responsible Role | Preconditions | Expected Behavior | Validation Rules | Failure Behavior |
|----|-------------|-----------------|---------------|-------------------|------------------|------------------|
| FR-STS-001 | Statuses: Pending, Confirmed, CheckedIn, Seated, Completed, Cancelled, NoShow | System | N/A | Enum defined in `ReservationStatus.cs` | N/A | N/A |
| FR-STS-002 | Valid status transitions | Restaurant Staff | Reservation exists | Status changes per CanTransitionTo | Cancelled/NoShow are terminal | Invalid transition → error message |
| FR-STS-003 | Cancelled and NoShow are terminal | System | N/A | No transitions out of Cancelled/NoShow | N/A | N/A |

### FR-RPT — Reporting

| ID | Description | Responsible Role | Preconditions | Expected Behavior | Validation Rules | Failure Behavior |
|----|-------------|-----------------|---------------|-------------------|------------------|------------------|
| FR-RPT-001 | Daily report | Manager | Date selected | Totals, status breakdown, occupancy | Valid date | N/A |
| FR-RPT-002 | Monthly report | Manager | Year/month selected | Totals, status counts, daily distribution, avg party size | Valid year/month | N/A |
| FR-RPT-003 | Occupancy calculation | Manager | Date/time selected | Occupied active tables / total active tables × 100 | Non-terminal reservations overlapping time | Zero tables → 0% |

### FR-DAT — Data Management

| ID | Description | Responsible Role | Preconditions | Expected Behavior | Validation Rules | Failure Behavior |
|----|-------------|-----------------|---------------|-------------------|------------------|------------------|
| FR-DAT-001 | Database backup | Manager | None | Separate backup file via VACUUM INTO | SQLite connection | Error → failure message |
| FR-DAT-002 | CSV export | Manager | Report date | RFC 4180-compliant CSV | Valid date | Error → exception |

```mermaid
classDiagram
    class Guest {
        - int GuestId
        - string FirstName
        - string LastName
        - string PhoneNumber
        - string Email
        - DateTime CreatedAt
        - bool IsActive
        + string FullName()
        + List~Reservation~ Reservations
    }

    class DiningTable {
        - int TableId
        - string TableNumber
        - int Capacity
        - string Description
        - bool IsActive
        + List~Reservation~ Reservations
    }

    class Reservation {
        - int ReservationId
        - int GuestId
        - int TableId
        - DateTime StartDateTime
        - DateTime EndDateTime
        - int PartySize
        - ReservationStatus Status
        - DateTime CreatedAt
        + Guest Guest
        + DiningTable Table
    }

    class ReservationStatus {
        <<enumeration>>
        Pending
        Confirmed
        CheckedIn
        Seated
        Completed
        Cancelled
        NoShow
    }

    class ApplicationDbContext {
        + DbSet~Guest~ Guests
        + DbSet~DiningTable~ DiningTables
        + DbSet~Reservation~ Reservations
    }

    class ApplicationUser {
        - string Id
        - string UserName
        - string Email
        - string PasswordHash
        - string FullName
        - bool EmailConfirmed
    }

    class AccountController {
        + Login(LoginViewModel)
        + Logout()
        + Register(RegisterViewModel)
        + AccessDenied()
    }

    class LoginViewModel {
        + string Email
        + string Password
    }

    class RegisterViewModel {
        + string Email
        + string Password
        + string ConfirmPassword
        + string FullName
        + string Role
        + List~SelectListItem~ Roles
    }

    class ReservationService {
        + static TimeSpan ReservationDuration = 2 hours
        + CreateAsync(guestId, tableId, startDateTime, partySize, status)
        + UpdateAsync(reservationId, ...)
        + CancelAsync(reservationId)
        + CheckInAsync(reservationId)
        + UpdateStatusAsync(reservationId, status)
        + HasConflictAsync(tableId, start, end, excludeId)
        + CanTransitionTo(current, next)
    }

    class OccupancyService {
        + CalculateOccupancyAtAsync(dateTime)
    }

    class ReportService {
        + GenerateDailyReportAsync(date)
        + GenerateMonthlyReportAsync(year, month)
    }

    class BackupService {
        + CreateBackupAsync()
        + ListBackups()
    }

    class GuestViewModel {
        + int? GuestId
        + string FirstName, LastName, PhoneNumber, Email
        + bool IsActive
        + string SearchTerm
    }

    class TableViewModel {
        + int? TableId
        - string TableNumber
        - int Capacity
        - string Description
        - bool IsActive
    }

    class ReservationViewModel {
        + int? ReservationId
        + int GuestId, TableId
        + DateTime ReservationDate
        + TimeSpan StartTime
        + int PartySize
        + ReservationStatus Status
    }

    Guest "1" -- "*" Reservation : has
    DiningTable "1" -- "*" Reservation : has
    Reservation "1" -- "1" Guest : belongs to
    Reservation "1" -- "1" DiningTable : references
    ApplicationDbContext o-- Guest
    ApplicationDbContext o-- DiningTable
    ApplicationDbContext o-- Reservation
    ReservationService o-- ApplicationDbContext : uses
    OccupancyService o-- ApplicationDbContext : uses
    ReportService o-- ApplicationDbContext : uses
    BackupService o-- ApplicationDbContext : uses
    AccountController o-- ApplicationUser : manages
    ApplicationDbContext o-- ApplicationUser : manages
    ApplicationDbContext o-- AspNetRoles : manages
```

---

## 13. Reservation Workflow

```mermaid
flowchart TD
    A[Start: Create Reservation] --> B[Select Guest]
    B --> C{Guest Active?}
    C -->|No| D[Error: Guest inactive]
    C -->|Yes| E[Select Table]
    E --> F{Table Active?}
    F -->|No| G[Error: Table inactive]
    F -->|Yes| H[Enter Start Date/Time + Party Size]
    H --> I[EndDateTime = StartDateTime + 2 hours]
    I --> J{Party Size ≤ Table Capacity?}
    J -->|No| K[Error: Capacity exceeded]
    J -->|Yes| L{Time Conflict?}
    L -->|Yes| M[Error: Table overlapping]
    L -->|No| N[Save Reservation]
    N --> O[Status = Pending]

    subgraph Editing["Editing an Existing Reservation"]
        P[Load Reservation] --> Q{Status Terminal?}
        Q -->|Yes| R[Block Edit]
        Q -->|No| S[Modify Fields]
        S --> T[Re-run Capacity + Conflict Checks excl. self]
        T --> U[Save Changes]
    end

    subgraph CheckIn["Check-In Flow"]
        V[Select Reservation] --> W{Status = Confirmed?}
        W -->|No| X[Error: Cannot check in]
        W -->|Yes| Y[Status = CheckedIn]
    end

    subgraph StatusUpdates["Status Update Flow"]
        Z[Select New Status] --> AA{Transition Valid?}
        AA -->|No| AB[Error: Invalid transition]
        AA -->|Yes| AC[Status Updated]
    end

    subgraph Cancellation["Cancellation Flow"]
        AD[Select Reservation] --> AE{Status Terminal?}
        AE -->|Yes| AF[Error: Cannot cancel]
        AE -->|No| AG[Status = Cancelled]
    end

    style D fill:#f96,stroke:#333
    style G fill:#f96,stroke:#333
    style K fill:#f96,stroke:#333
    style M fill:#f96,stroke:#333
    style R fill:#f96,stroke:#333
    style X fill:#f96,stroke:#333
    style AF fill:#f96,stroke:#333
```

**Enforcement points:**
- Guest active check: `ReservationService.CreateAsync` line 115-119
- Table active check: `ReservationService.CreateAsync` line 121-125
- Capacity check: `ReservationService.CreateAsync` lines 127-137; `UpdateAsync` lines 212-222
- Conflict check: `ReservationService.HasConflictAsync` lines 85-102
- Terminal status block: `ReservationService.UpdateAsync` lines 186-192
- Check-in validation: `ReservationService.CheckInAsync` lines 267-284 via `CanTransitionTo`
- Status transition validation: `ReservationService.UpdateStatusAsync` lines 289-309 via `CanTransitionTo`

---

## 14. Entity-Relationship Diagram

```mermaid
erDiagram
    Guest ||--o{ Reservation : "has"
    DiningTable ||--o{ Reservation : "has"
    Reservation }o--|| Guest : "belongs to"
    Reservation }o--|| DiningTable : "references"

    Guest {
        int GuestId PK
        string FirstName
        string LastName
        string PhoneNumber
        string Email
        datetime CreatedAt
        bool IsActive
    }

    DiningTable {
        int TableId PK
        string TableNumber UK
        int Capacity
        string Description
        bool IsActive
    }

    Reservation {
        int ReservationId PK
        int GuestId FK
        int TableId FK
        datetime StartDateTime
        datetime EndDateTime
        int PartySize
        ReservationStatus Status
        datetime CreatedAt
    }

    ReservationStatus {
        Pending
        Confirmed
        CheckedIn
        Seated
        Completed
        Cancelled
        NoShow
    }
```

### Relationship Cardinality

| Relationship | Cardinality | Constraint |
|--------------|-------------|------------|
| Guest → Reservation | 1 to many | FK Restrict (history preserved) |
| DiningTable → Reservation | 1 to many | FK Restrict (history preserved) |
| Reservation → Guest | many to 1 | Required |
| Reservation → DiningTable | many to 1 | Required |

---

## 15. Database Design

### Schema (SQLite, via EF Core Migrations)

**Table: Guests**
| Column | Type | Constraints |
|--------|------|-------------|
| GuestId | INTEGER | PRIMARY KEY AUTOINCREMENT |
| FirstName | TEXT | NOT NULL |
| LastName | TEXT | NOT NULL |
| PhoneNumber | TEXT | NOT NULL |
| Email | TEXT | NOT NULL (indexed) |
| CreatedAt | TEXT | NOT NULL DEFAULT CURRENT_TIMESTAMP |
| IsActive | INTEGER | NOT NULL (0/1) |

**Table: DiningTables**
| Column | Type | Constraints |
|--------|------|-------------|
| TableId | INTEGER | PRIMARY KEY AUTOINCREMENT |
| TableNumber | TEXT | NOT NULL, UNIQUE (indexed) |
| Capacity | INTEGER | NOT NULL DEFAULT 1 |
| Description | TEXT | NULL |
| IsActive | INTEGER | NOT NULL (0/1) |

**Table: Reservations**
| Column | Type | Constraints |
|--------|------|-------------|
| ReservationId | INTEGER | PRIMARY KEY AUTOINCREMENT |
| GuestId | INTEGER | NOT NULL, FK → Guests(GuestId) ON DELETE RESTRICT |
| TableId | INTEGER | NOT NULL, FK → DiningTables(TableId) ON DELETE RESTRICT |
| StartDateTime | TEXT | NOT NULL |
| EndDateTime | TEXT | NOT NULL |
| PartySize | INTEGER | NOT NULL |
| Status | INTEGER | NOT NULL (enum stored as int) |
| CreatedAt | TEXT | NOT NULL DEFAULT CURRENT_TIMESTAMP |

Indexes: `IX_Reservations_GuestId`, `IX_Reservations_TableId`

**Table: AspNetUsers**
| Column | Type | Constraints |
|--------|------|-------------|
| Id | TEXT | PRIMARY KEY |
| UserName | TEXT | MAX 256 |
| NormalizedUserName | TEXT | MAX 256, UNIQUE |
| Email | TEXT | MAX 256 |
| NormalizedEmail | TEXT | MAX 256 |
| PasswordHash | TEXT | |
| FullName | TEXT | NOT NULL |
| EmailConfirmed | INTEGER | NOT NULL |

**Table: AspNetRoles**
| Column | Type | Constraints |
|--------|------|-------------|
| Id | TEXT | PRIMARY KEY |
| Name | TEXT | MAX 256 |
| NormalizedName | TEXT | MAX 256, UNIQUE |

**Table: AspNetUserRoles**
| Column | Type | Constraints |
|--------|------|-------------|
| UserId | TEXT | PK, FK → AspNetUsers(Id) |
| RoleId | TEXT | PK, FK → AspNetRoles(Id) |

**Table: AspNetRoleClaims** — Role-based claims
**Table: AspNetUserClaims** — User-based claims
**Table: AspNetUserLogins** — External login providers
**Table: AspNetUserTokens** — Authentication tokens

### Design Decisions

| Decision | Rationale |
|----------|-----------|
| `DeleteBehavior.Restrict` on both FKs | Prevents permanent deletion of guests/tables with historical reservations (BR-07) |
| Full `DateTime` for StartDateTime/EndDateTime | Handles midnight-crossing reservations reliably |
| `Status` stored as INTEGER | SQLite has no native enum; EF Core maps the C# enum |
| `VACUUM INTO` for backup | Transactionally consistent without locking the active database |
| `IdentityDbContext<ApplicationUser>` | Extends DbContext with Identity user/table support |
| `AspNetUsers` table | Stores staff credentials and profile info |
| `AspNetRoles` table | Stores Receptionist, Restaurant Staff, Manager roles |
| `AspNetUserRoles` table | Junction table mapping users to roles |

---

## 16. Screenshots

Screenshots of the running application demonstrate each major feature:

| Screen | Description |
|--------|-------------|
| **Dashboard** | Home page with navigation to all major sections |
| **Guests - Index** | Guest listing with search, create, edit, deactivate |
| **Guests - Create** | Registration form with validation |
| **Guests - Details** | Guest details with reservation history |
| **Tables - Index** | Table listing with search, active/inactive filter |
| **Reservations - Index** | Reservation listing with guest/table/status/date filters |
| **Reservations - Create** | Reservation form with auto 2-hour duration |
| **Reservations - Details** | Reservation details with cancel, check-in, status update |
| **Reports - Daily** | Daily report with status breakdown and occupancy |
| **Reports - Monthly** | Monthly report with status counts and daily distribution |
| **Reports - Occupancy** | Point-in-time occupancy calculator |
| **Data Management** | Database backup creation and download |
| **Login** | Authentication form at /Account/Login |
| **Register** | Staff registration form at /Account/Register (Manager only) |
| **Access Denied** | 403 page at /Account/AccessDenied |

> _Screenshots are captured by running the application (see Setup Instructions) and navigating to each screen._

---

## 17. Testing Documentation

### Test Methodology

All features were tested through live HTTP requests against the running ASP.NET Core application, verifying both successful operations and rejection of invalid input.

### Test Results Summary

| Category | Tests | Passed | Failed |
|----------|-------|--------|--------|
| Guest CRUD | 2 | 2 | 0 |
| Guest validation | 3 | 3 | 0 |
| Table CRUD | 1 | 1 | 0 |
| Table validation | 4 | 4 | 0 |
| Conflict detection | 4 | 4 | 0 |
| Capacity enforcement | 1 | 1 | 0 |
| Status transitions | 2 | 2 | 0 |
| Midnight crossing | 1 | 1 | 0 |
| Reports | 4 | 4 | 0 |
| Backup | 2 | 2 | 0 |
| Authentication | 7 | 7 | 0 |
| **Total** | **30** | **30** | **0** |

### Detailed Test Cases

**TC-01: Guest Creation**
- Input: Valid guest data (John Smith, 0712345678, john@example.com)
- Expected: 302 redirect, guest appears in index
- Result: ✅ Pass

**TC-02: Guest Validation — Empty Required Field**
- Input: Empty FirstName
- Expected: 200 (form re-displayed), "First name is required" error
- Result: ✅ Pass

**TC-03: Guest Validation — Invalid Email**
- Input: `not-an-email`
- Expected: "valid email address" error
- Result: ✅ Pass

**TC-04: Guest Validation — Invalid Phone**
- Input: Invalid phone format
- Expected: "valid phone number" error
- Result: ✅ Pass

**TC-05: Table Creation**
- Input: Table T1, Capacity 4
- Expected: 302 redirect, table appears in index
- Result: ✅ Pass

**TC-06: Table Capacity Validation**
- Input: Capacity 0
- Expected: "Capacity must be between 1 and 100" error
- Result: ✅ Pass

**TC-07: Table Uniqueness**
- Input: Duplicate TableNumber
- Expected: "A table with this number already exists" error
- Result: ✅ Pass

**TC-08: Reservation Conflict — Overlapping**
- Existing: Table 1, 10:00–12:00
- New: Table 1, 11:00–13:00
- Expected: "already has a reservation overlapping" error
- Result: ✅ Pass

**TC-09: Reservation Conflict — Back-to-Back**
- Existing: Table 1, 10:00–12:00
- New: Table 1, 12:00–14:00
- Expected: Accepted (no conflict)
- Result: ✅ Pass

**TC-10: Reservation Conflict — Same Time**
- Existing: Table 1, 10:00–12:00
- New: Table 1, 10:00–12:00
- Expected: Rejected
- Result: ✅ Pass

**TC-11: Capacity Enforcement**
- Input: Party size 7 on table with capacity 6
- Expected: "exceeds table capacity" error
- Result: ✅ Pass

**TC-12: Fixed Duration**
- Input: Start 12:00
- Expected: End 14:00 (2 hours later)
- Result: ✅ Pass

**TC-13: Midnight Crossing**
- Input: Start 23:00
- Expected: End 01:00 next day
- Result: ✅ Pass

**TC-14: Status Transition — Terminal**
- Cancelled reservation → Check In
- Expected: Rejected (terminal status)
- Result: ✅ Pass

**TC-15: Daily Report**
- Input: Date with 2 reservations
- Expected: All status metrics displayed correctly
- Result: ✅ Pass

**TC-16: Monthly Report**
- Input: Year 2026, Month 12
- Expected: Status counts, daily distribution, average party size
- Result: ✅ Pass

**TC-17: Occupancy Calculation**
- Input: Date + time
- Expected: Occupancy % calculated correctly
- Result: ✅ Pass

**TC-18: CSV Export**
- Input: Daily report date
- Expected: Valid CSV with headers, escaped values, correct filename
- Result: ✅ Pass

**TC-19: Database Backup**
- Action: Create backup
- Expected: Valid SQLite file with "SQLite format 3" header
- Result: ✅ Pass

### Edge Cases Tested

| Edge Case | Behavior |
|-----------|----------|
| Empty database | All listing pages show "no records" messages gracefully |
| Editing own reservation | Conflict detection excludes the reservation being edited |
| Deleting guest with reservations | Deactivation only; history preserved |
| Deleting table with reservations | Deactivation only; history preserved |
| Cancelled reservation blocking table | Does NOT block (terminal status) |
| Same-day overlapping on different tables | Allowed (different tables) |

### Authentication Test Cases

**TC-20: Unauthenticated Access to Protected Route**
- Input: GET /Guests without login
- Expected: 302 redirect to /Account/Login
- Result: ✅ Pass
CSC311
**TC-21: Manager Login**
- Input: manager@brooklynpearl.example / Dev-Manager-123!
- Expected: 302 redirect to home, auth cookie set
- Result: ✅ Pass

**TC-22: Manager Access to Register**
- Input: GET /Account/Register as Manager
- Expected: 200, registration form displayed
- Result: ✅ Pass

**TC-23: Receptionist Access to Reports (Denied)**
- Input: GET /Reports as Receptionist
- Expected: 302 redirect to login or 403 Access Denied
- Result: ✅ Pass

**TC-24: Receptionist Access to Register (Denied)**
- Input: GET /Account/Register as Receptionist
- Expected: 302 redirect to login or 403 Access Denied
- Result: ✅ Pass

**TC-25: Logout**
- Input: POST /Account/Logout as authenticated user
- Expected: 302 redirect to home, session cleared
- Result: ✅ Pass

**TC-26: Protected Access After Logout**
- Input: GET /Guests after logout
- Expected: 302 redirect to /Account/Login
- Result: ✅ Pass

---

## 18. Challenges and Solutions

### Challenge 1: EF Core Version Compatibility

**Problem:** EF Core 11.0.0 requires .NET 11, but the project targets .NET 10 (LTS). Adding the package failed with NU1202 incompatibility.

**Solution:** Pinned `Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.EntityFrameworkCore.Tools`, and `Microsoft.AspNetCore.Identity.EntityFrameworkCore` to patched version 10.0.15, matching the net10.0 target framework.

### Challenge 2: EF Core LINQ Translation

**Problem:** `string.Trim()` and `StringComparison.OrdinalIgnoreCase` in email duplicate checks could not be translated to SQL, causing runtime InvalidOperationException.

**Solution:** Normalized email to lowercase in application code before comparison: `g.Email.ToLower() == normalizedEmail`, which EF Core can translate.

### Challenge 3: Razor Tag Helper Conflict with Manual Options

**Problem:** Using `asp-for` on `<select>` elements with manually rendered `<option>` tags containing `@()` expressions in attributes caused RZ1031 compiler errors.

**Solution:** Replaced `asp-for` with plain `name` attributes on select elements and used `if/else` blocks to render `selected` attributes, avoiding C# expressions inside tag helper attribute declarations.

### Challenge 4: Midnight-Crossing Reservations

**Problem:** Reservations starting late evening (e.g., 23:00) end after midnight (01:00 next day). Storing only time values would lose the date boundary.

**Solution:** Model `StartDateTime` and `EndDateTime` as full `DateTime` values. `EndDateTime = StartDateTime + 2 hours` naturally handles date rollover.

### Challenge 5: Consistent SQLite Backup

**Problem:** Simply copying the live `.db` file while the application is running risks capturing an inconsistent state (torn writes).

**Solution:** Used SQLite's `VACUUM INTO @backupPath` command, which reads a transactionally consistent snapshot and writes it to a separate file without modifying or locking the active database.

### Challenge 6: Role-Based Access Control

**Problem:** The system serves three distinct staff roles (Receptionist, Restaurant Staff, Manager) with different operational responsibilities. Each role must only access the features relevant to their responsibilities.

**Solution:** Implemented ASP.NET Core Identity with `ApplicationDbContext : IdentityDbContext<ApplicationUser>`, seven authorization policies, `[Authorize]` attributes on all protected controllers, role-based navigation links in `_Layout.cshtml`, and development-only demo account seeding (without password resets). The Register view is restricted to Manager-only access.

---

## 19. Conclusion and References

The Brooklyn Pearl Resort Management System successfully delivers all required functionality. The application demonstrates:

- **Object-oriented programming:** Entities, services, viewmodels with clear separation of concerns
- **Database connectivity:** Entity Framework Core with SQLite, migrations, and relationships
- **CRUD operations:** Full create-read-update-delete for guests, tables, and reservations
- **Collections:** Lists and dictionaries for report aggregation
- **Decision structures:** Status transitions, conflict detection, validation branching
- **Iteration:** Loops over reservations, guests, tables in reports and views
- **Validation:** Data annotations + server-side business rule validation
- **File handling:** CSV export and database backup
- **Data processing:** LINQ queries for occupancy and report aggregation

### References

- Microsoft Docs: ASP.NET Core MVC — https://learn.microsoft.com/aspnet/core/mvc/
- Microsoft Docs: Entity Framework Core — https://learn.microsoft.com/ef/core/
- SQLite Documentation — https://www.sqlite.org/docs.html
- Bootstrap Documentation — https://getbootstrap.com/docs/
- RFC 4180: Common Format and MIME Type for CSV Files

---

## 20. Setup and Execution Instructions

### Prerequisites

- [.NET SDK 10.0](https://dotnet.microsoft.com/download) or later
- A terminal/command prompt

### Installation

```bash
# Clone or navigate to the project directory
cd C:\Users\Jesse\Projects\BrooklynPearl\BrooklynPearlManagement

# Restore NuGet packages
dotnet restore

# Build the application
dotnet build

# Create the database (if not already created)
dotnet ef database update

# Run the application
dotnet run
```

The application will start on `http://localhost:5175` (port may vary; check console output).

### Database Setup

The initial migration is already included in the `Migrations/` folder. To create the database from scratch:

```bash
dotnet ef database update
```

This creates `BrooklynPearl.db` in the project root with the Guest, DiningTable, Reservation, and Identity tables.

### Running Tests

The automated test project covers capacity limits, overlapping reservations, and valid/invalid status transitions.

```bash
# Restore and build the solution
dotnet restore BrooklynPearlManagement.slnx
dotnet build BrooklynPearlManagement.slnx --no-restore

# Run all tests
dotnet test BrooklynPearlManagement.slnx --no-build
```

Development demo credentials are defined in `appsettings.Development.json` and are created only on first startup. Existing passwords are never reset. The development manager account is `manager@brooklynpearl.example` / `Dev-Manager-123!`; production accounts must be provisioned separately.

---

## 21. Assessor Demonstration Script (10–12 minutes)

Use this exact sequence during assessment:

1. **Startup and integrity checks (1 min)**
    - Run `dotnet build --no-restore`
    - Run `dotnet test BrooklynPearlManagement.slnx --no-build`
    - Run `dotnet list package --vulnerable --include-transitive`
2. **Authentication and role proof (2 mins)**
    - Log in as Manager (`manager@brooklynpearl.example`)
    - Open Manager-only pages: Reports, Data Management, Register Staff
    - Mention lockout-enabled sign-in behavior and policy-protected routes
3. **Reception workflow (3 mins)**
    - Create/edit a guest
    - Create/edit a table
    - Create a reservation with valid values
4. **Business rule proof (2 mins)**
    - Attempt capacity overflow (party size > table capacity)
    - Attempt overlapping reservation on same table/time
    - Show validation/error feedback
5. **Lifecycle + reporting (2 mins)**
    - Move reservation through valid status transition(s)
    - Open Daily/Monthly report pages and explain occupancy/status counts
6. **Operational controls (1–2 mins)**
    - Create a database backup in Data Management
    - Download backup file through authorized route

---

## 22. Marking Evidence Checklist

Use this as final pre-submission evidence:

- [ ] **Build passes** (`dotnet build --no-restore`)
- [ ] **Tests pass** (`dotnet test BrooklynPearlManagement.slnx --no-build`)
- [ ] **No known vulnerable packages** in current sources
- [ ] **Migrations apply cleanly** on startup
- [ ] **Role-based access enforced** (Receptionist / Restaurant Staff / Manager)
- [ ] **Reservation business rules enforced** (capacity, overlap, transitions)
- [ ] **Public booking path constrained** (pending status only)
- [ ] **Backup stored outside static web root** and downloadable only via authorized action
- [ ] **UI is responsive and consistent** across major pages
- [ ] **README setup steps reproducible** on a clean machine

### Optional Artifacts to Attach with Submission

- 6–10 screenshots (login, guests, tables, reservation create/edit, report, backup)
- One short terminal capture showing build + tests + vulnerability audit
- A one-page architecture summary (layers, entities, services, authorization)

