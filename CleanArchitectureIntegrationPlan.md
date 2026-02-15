# Dorpspraktijk Lessonio – Clean Architecture Integration Plan

## 1. Application Layer Analysis

### a. Queries
- List all query classes (e.g., `GetCustomerDashboardQuery`, `GetLessonsOverviewQuery`, `GetLessonDetailQuery`, etc.)
- Identify query handlers/interfaces (e.g., `ICustomerDashboardQueryHandler`, etc.)

### b. Commands
- List all command classes (e.g., `RegisterLessonCommand`, `BuyCreditsCommand`, `UpdateProfileCommand`, etc.)
- Identify command handlers/interfaces (e.g., `ILessonRegistrationCommandHandler`, etc.)

### c. DTOs
- List all DTOs used for data transfer (e.g., `CustomerDashboardDto`, `LessonOverviewDto`, `LessonDetailDto`, `CreditHistoryDto`, etc.)

### d. Interfaces
- List all Application service interfaces (e.g., `ICustomerDashboardService`, `ILessonService`, `ICreditService`, `ITrainerService`, `IAdminService`, `IAuthService`, etc.)

---

## 2. UI Page Mapping

| UI Page                | Application UseCase / Service         | DTO(s) Used                  |
|------------------------|--------------------------------------|------------------------------|
| CustomerDashboard      | `ICustomerDashboardService`           | `CustomerDashboardDto`       |
| LessonsOverview        | `ILessonService`                      | `LessonOverviewDto`          |
| LessonDetail           | `ILessonService`                      | `LessonDetailDto`            |
| MyRegistrations        | `ILessonService`                      | `RegistrationDto`            |
| BuyCredits             | `ICreditService`                      | `BuyCreditsDto`              |
| CreditHistory          | `ICreditService`                      | `CreditHistoryDto`           |
| TrainerDashboard       | `ITrainerService`                     | `TrainerDashboardDto`        |
| LessonManagement       | `ITrainerService`                     | `LessonManagementDto`        |
| AttendanceScreen       | `ITrainerService`                     | `AttendanceDto`              |
| CreateEditLesson       | `ITrainerService`                     | `LessonEditDto`              |
| AuditPage              | `IAdminService`                       | `AuditDto`                   |
| LoginPage              | `IAuthService`                        | `LoginDto`                   |
| ProfilePage            | `IAuthService`                        | `ProfileDto`                 |

---

## 3. Step-by-Step Integration Plan

### Step 1: Customer Dashboard Integration
- **Inject:** `ICustomerDashboardService`
- **DTO:** `CustomerDashboardDto`
- **Actions:** Replace mock data with async query call in `OnInitializedAsync`
- **UI Mapping:** Map DTO to ViewModel if needed

### Step 2: Lessons Overview Integration
- **Inject:** `ILessonService`
- **DTO:** `LessonOverviewDto`
- **Actions:** Replace mock list with async query call

### Step 3: Lesson Detail Integration
- **Inject:** `ILessonService`
- **DTO:** `LessonDetailDto`
- **Actions:** Replace mock detail with async query call

### Step 4: My Registrations Integration
- **Inject:** `ILessonService`
- **DTO:** `RegistrationDto`
- **Actions:** Replace mock registrations with async query call

### Step 5: Buy Credits Integration
- **Inject:** `ICreditService`
- **DTO:** `BuyCreditsDto`
- **Actions:** Replace mock buy credits with async command call

### Step 6: Credit History Integration
- **Inject:** `ICreditService`
- **DTO:** `CreditHistoryDto`
- **Actions:** Replace mock history with async query call

### Step 7: Trainer Dashboard Integration
- **Inject:** `ITrainerService`
- **DTO:** `TrainerDashboardDto`
- **Actions:** Replace mock dashboard with async query call

### Step 8: Lesson Management Integration
- **Inject:** `ITrainerService`
- **DTO:** `LessonManagementDto`
- **Actions:** Replace mock management with async query call

### Step 9: Attendance Screen Integration
- **Inject:** `ITrainerService`
- **DTO:** `AttendanceDto`
- **Actions:** Replace mock attendance with async query call

### Step 10: Create/Edit Lesson Integration
- **Inject:** `ITrainerService`
- **DTO:** `LessonEditDto`
- **Actions:** Replace mock edit/create with async command/query call

### Step 11: Audit Page Integration
- **Inject:** `IAdminService`
- **DTO:** `AuditDto`
- **Actions:** Replace mock audit with async query call

### Step 12: Login Page Integration
- **Inject:** `IAuthService`
- **DTO:** `LoginDto`
- **Actions:** Replace mock login with async command call

### Step 13: Profile Page Integration
- **Inject:** `IAuthService`
- **DTO:** `ProfileDto`
- **Actions:** Replace mock profile with async query/command call

---

## 4. Services to Inject

- Application layer interfaces (services) only, e.g.:
  - `ICustomerDashboardService`
  - `ILessonService`
  - `ICreditService`
  - `ITrainerService`
  - `IAdminService`
  - `IAuthService`

---

## 5. DTOs to Reuse

- Use existing DTOs for each page as listed above.
- Map DTOs to UI ViewModels if UI needs differ.

---

## 6. Missing Queries/Commands

- Identify any UI requirements not covered by existing queries/commands.
- If a page needs data not provided by a DTO or UseCase, propose a new query/command in Application layer.

---

## 7. Minor Backend Adjustments

- If DTOs lack required fields for UI, extend DTOs (not Domain entities).
- If a UseCase is missing, add new Query/Command handler in Application layer.
- Ensure Application layer exposes all needed interfaces for UI.

---

## 8. Integration Order

1. CustomerDashboard
2. LessonsOverview
3. LessonDetail
4. MyRegistrations
5. BuyCredits
6. CreditHistory
7. TrainerDashboard
8. LessonManagement
9. AttendanceScreen
10. CreateEditLesson
11. AuditPage
12. LoginPage
13. ProfilePage

---

This plan ensures strict Clean Architecture, strong typing, and proper separation of concerns. Ready to proceed with Customer Dashboard integration as step 1.
