# 🚀 Implementation Plan - Dorpspraktijk Lessonio

**Version:** 1.0  
**Last Updated:** February 4, 2025  
**Status:** Phase 1 - In Progress

---

## 📊 Implementation Progress

### Overall Progress: 30% Complete

| Phase | Status | Progress | Completion Date |
|-------|--------|----------|----------------|
| **Phase 1: Core Foundation** | 🟡 In Progress | 50% (2/4) | Target: Week 3 |
| ├─ 1.1 Domain Models | ✅ Complete | 100% | Feb 4, 2025 |
| ├─ 1.2 Database Setup | ✅ Complete | 100% | Feb 4, 2025 |
| ├─ 1.3 Core Services | ⏳ Todo | 0% | - |
| └─ 1.4 Basic UI Pages | ⏳ Todo | 0% | - |
| **Phase 2: Payment Integration** | ⏸️ Not Started | 0% | - |
| **Phase 3: Attendance & Credits** | ⏸️ Not Started | 0% | - |
| **Phase 4: Enhanced Features** | ⏸️ Not Started | 0% | - |
| **Phase 5: Advanced Features** | ⏸️ Not Started | 0% | - |
| **Phase 6: Analytics & Reporting** | ⏸️ Not Started | 0% | - |

### Recent Completions ✅
- ✅ All domain entities enhanced (Client, Trainer, Lesson, etc.)
- ✅ New entities created (CreditTransaction)
- ✅ All enums created (LessonStatus, RegistrationStatus, TransactionType)
- ✅ Database schema designed and implemented
- ✅ EF Core migrations created and tested
- ✅ SQL LocalDB configured with auto-migrations
- ✅ Table names standardized (singular form)
- ✅ Initial data seeding implemented
- ✅ Dependency injection configured
- ✅ Repository pattern implemented
- ✅ Build errors resolved

### Next Up 🎯
- 🔜 Implement CreditTransactionService & Repository
- 🔜 Implement LessonRegistrationService (enhanced)
- 🔜 Create DTO for CreditTransaction
- 🔜 Build basic UI pages (Client Dashboard, Lesson Browse)

---

## 📋 Table of Contents

- [Current State Analysis](#-current-state-analysis)
- [Architecture Overview](#-architecture-overview)
- [Phase 1: Core Foundation](#-phase-1-core-foundation-mvp)
- [Phase 2: Payment Integration](#-phase-2-payment-integration)
- [Phase 3: Attendance & Credits](#-phase-3-attendance--credit-management)
- [Phase 4: Enhanced Features](#-phase-4-enhanced-features)
- [Phase 5: Advanced Features](#-phase-5-advanced-features)
- [Phase 6: Analytics & Reporting](#-phase-6-analytics--reporting)
- [Database Schema](#-database-schema)
- [Testing Strategy](#-testing-strategy)
- [Deployment Strategy](#-deployment-strategy)

---

## 🔍 Current State Analysis

### Existing Components

#### Domain Layer ✅ **COMPLETED**
- ✅ `Client` - Customer entity (Enhanced with PhoneNumber, CreatedAt)
- ✅ `Trainer` - Trainer entity (Restructured with FirstName, LastName, Bio)
- ✅ `Lesson` - Lesson entity (Enhanced with Description, EndTime, PriceInCredits, Status)
- ✅ `MembershipCard` - Credit card entity (Enhanced with Client navigation)
- ✅ `LessonRegistration` - Registration entity (Enhanced with all tracking fields)
- ✅ `CreditTransaction` - **NEW** - Transaction tracking entity
- ✅ `LessonStatus` - **NEW** - Enum (Draft, Open, InProgress, Completed, Cancelled)
- ✅ `RegistrationStatus` - **NEW** - Enum (Registered, Confirmed, NoShow, Cancelled)
- ✅ `TransactionType` - **NEW** - Enum (Purchase, Reservation, Deduction, Refund, Cancellation)

#### Application Layer ✅ **PARTIALLY COMPLETE**
- ✅ `ClientService` & `IClientService`
- ✅ `LessonService` & `ILessonService`
- ✅ `MembershipCardService` & `IMembershipCardService`
- ✅ `DependencyInjection` - Service registration
- ✅ All DTOs updated (ClientDto, LessonDto, LessonRegistrationDto, MembershipCardDto)
- ✅ Repository interfaces (IClientRepository, ILessonRepository, etc.)
- ⏳ `CreditTransactionService` - **TODO**
- ⏳ `LessonRegistrationService` - **TODO**

#### Infrastructure Layer ✅ **COMPLETED**
- ✅ Repository implementations (ClientRepository, LessonRepository, etc.)
- ✅ Database context setup (LessonioDbContext)
- ✅ Entity configurations for all entities
- ✅ SQL LocalDB connection configured
- ✅ Migrations: InitialCreate, RenameTablesToSingular
- ✅ Automatic migration on startup
- ✅ Initial data seeding
- ✅ DependencyInjection setup

#### WebUI Layer ✅ **BASIC SETUP COMPLETE**
- ✅ Blazor Server setup
- ✅ Tailwind CSS + Flowbite configured
- ✅ Landing page
- ✅ EF Core Design tools installed
- ✅ Program.cs configured with DI and migrations
- ⏳ UI Pages - **TODO**

### Missing Components 🔴

- Payment integration (Mollie)
- Credit transaction tracking
- Attendance confirmation system
- No-show handling logic
- Email notification system
- QR code generation
- Reporting system
- User authentication & authorization

---

## 🏗️ Architecture Overview

### Clean Architecture Layers

```
┌─────────────────────────────────────────┐
│          WebUI (Blazor Server)          │
│  - Pages, Components, ViewModels        │
└──────────────────┬──────────────────────┘
                   │
┌──────────────────▼──────────────────────┐
│         Application Layer               │
│  - Services, DTOs, Interfaces           │
│  - Business Logic, Validation           │
└──────────────────┬──────────────────────┘
                   │
┌──────────────────▼──────────────────────┐
│         Infrastructure Layer            │
│  - Repositories, DbContext              │
│  - External Services (Mollie, Email)    │
└──────────────────┬──────────────────────┘
                   │
┌──────────────────▼──────────────────────┐
│            Domain Layer                 │
│  - Entities, Enums, Value Objects       │
│  - Core Business Rules                  │
└─────────────────────────────────────────┘
```

### Technology Decisions

| Component | Technology | Rationale |
|-----------|-----------|-----------|
| Backend | .NET 8 | Modern, performant, LTS support |
| Frontend | Blazor Server | Real-time updates, C# full-stack |
| Database | SQL Server / PostgreSQL | Relational data, ACID compliance |
| ORM | Entity Framework Core 8 | Built-in .NET support |
| Payments | Mollie API | Popular in Belgium/Netherlands |
| Authentication | ASP.NET Core Identity | Built-in security |
| Email | SendGrid / SMTP | Reliable delivery |
| QR Codes | QRCoder NuGet | Simple, lightweight |

---

## 🎯 Phase 1: Core Foundation (MVP)

**Goal:** Basic functional system without payments  
**Duration:** 2-3 weeks  
**Priority:** HIGH 🔴

### 1.1 Complete Domain Models ✅ **COMPLETED**

#### Tasks

- [x] **Enhance Lesson Entity**
  ```csharp
  public class Lesson
  {
      public Guid Id { get; set; }
      public string Title { get; set; } = null!;
      public string? Description { get; set; }
      public DateTime StartTime { get; set; }
      public DateTime EndTime { get; set; }
      public int PriceInCredits { get; set; }
      public int MaxParticipants { get; set; }
      public LessonStatus Status { get; set; }
      public Guid TrainerId { get; set; }
      public Trainer Trainer { get; set; } = null!;
      public List<LessonRegistration> Registrations { get; set; } = new();
  }
  
  public enum LessonStatus
  {
      Draft,
      Open,
      InProgress,
      Completed,
      Cancelled
  }
  ```

- [x] **Create CreditTransaction Entity**
  ```csharp
  public class CreditTransaction
  {
      public Guid Id { get; set; }
      public Guid ClientId { get; set; }
      public Client Client { get; set; } = null!;
      public int Amount { get; set; } // Positive = add, Negative = deduct
      public TransactionType Type { get; set; }
      public string Description { get; set; } = null!;
      public DateTime CreatedAt { get; set; }
      public Guid? RelatedLessonRegistrationId { get; set; }
      public LessonRegistration? RelatedLessonRegistration { get; set; }
      public string? PaymentReference { get; set; }
  }
  
  public enum TransactionType
  {
      Purchase,
      Reservation,
      Deduction,
      Refund,
      Cancellation
  }
  ```

- [x] **Enhance LessonRegistration Entity**
  ```csharp
  public class LessonRegistration
  {
      public Guid Id { get; set; }
      public Guid LessonId { get; set; }
      public Lesson Lesson { get; set; } = null!;
      public Guid ClientId { get; set; }
      public Client Client { get; set; } = null!;
      public Guid MembershipCardId { get; set; }
      public MembershipCard MembershipCard { get; set; } = null!;
      public DateTime RegisteredAt { get; set; }
      public RegistrationStatus Status { get; set; }
      public DateTime? AttendanceConfirmedAt { get; set; }
      public Guid? ConfirmedByTrainerId { get; set; }
      public int CreditsReserved { get; set; }
  }
  
  public enum RegistrationStatus
  {
      Registered,      // Initial state
      Confirmed,       // Attendance confirmed by trainer
      NoShow,          // Marked as no-show
      Cancelled        // Cancelled by customer
  }
  ```

- [x] **Enhance Client Entity**
  ```csharp
  public class Client
  {
      public Guid Id { get; set; }
      public string FirstName { get; set; } = null!;
      public string LastName { get; set; } = null!;
      public string Email { get; set; } = null!;
      public string? PhoneNumber { get; set; }
      public DateTime CreatedAt { get; set; }
      public List<MembershipCard> MembershipCards { get; set; } = new();
      public List<LessonRegistration> Registrations { get; set; } = new();
      public List<CreditTransaction> Transactions { get; set; } = new();
  }
  ```

- [x] **Enhance Trainer Entity**
  ```csharp
  public class Trainer
  {
      public Guid Id { get; set; }
      public string FirstName { get; set; } = null!;
      public string LastName { get; set; } = null!;
      public string Email { get; set; } = null!;
      public string? Bio { get; set; }
      public List<Lesson> Lessons { get; set; } = new();
  }
  ```

### 1.2 Database Setup ✅ **COMPLETED**

#### Tasks

- [x] **Create Entity Framework Migrations**
  ```bash
  cd Infrastructure
  dotnet ef migrations add InitialCreate
  dotnet ef database update
  ```
  ✅ Created: InitialCreate migration + RenameTablesToSingular migration

- [x] **Configure Relationships in DbContext**
  ```csharp
  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
      // Client
      modelBuilder.Entity<Client>()
          .HasMany(c => c.MembershipCards)
          .WithOne()
          .HasForeignKey(mc => mc.ClientId)
          .OnDelete(DeleteBehavior.Restrict);
      
      // Lesson
      modelBuilder.Entity<Lesson>()
          .HasOne(l => l.Trainer)
          .WithMany(t => t.Lessons)
          .HasForeignKey(l => l.TrainerId)
          .OnDelete(DeleteBehavior.Restrict);
      
      // LessonRegistration
      modelBuilder.Entity<LessonRegistration>()
          .HasOne(lr => lr.Lesson)
          .WithMany(l => l.Registrations)
          .HasForeignKey(lr => lr.LessonId)
          .OnDelete(DeleteBehavior.Cascade);
      
      // CreditTransaction
      modelBuilder.Entity<CreditTransaction>()
          .HasOne(ct => ct.Client)
          .WithMany(c => c.Transactions)
          .HasForeignKey(ct => ct.ClientId)
          .OnDelete(DeleteBehavior.Restrict);
      
      // Indexes
      modelBuilder.Entity<Client>()
          .HasIndex(c => c.Email)
          .IsUnique();
      
      modelBuilder.Entity<Trainer>()
          .HasIndex(t => t.Email)
          .IsUnique();
  }
  ```
  ✅ All relationships configured in entity configuration classes

- [x] **Seed Initial Data**
  ```csharp
  public static class DbInitializer
  {
      public static void Initialize(ApplicationDbContext context)
      {
          context.Database.EnsureCreated();
          
          // Seed trainers
          if (!context.Trainers.Any())
          {
              var trainer = new Trainer
              {
                  Id = Guid.NewGuid(),
                  FirstName = "John",
                  LastName = "Doe",
                  Email = "trainer@lessonio.com"
              };
              context.Trainers.Add(trainer);
              context.SaveChanges();
          }
      }
  }
  ```
  ✅ Seed logic implemented in Program.cs - runs automatically on startup

### Additional Configuration Completed ✅

- [x] **SQL LocalDB Configuration**
  - Connection string configured in `appsettings.json`
  - Database: `LessonioDb`
  - Server: `(localdb)\mssqllocaldb`

- [x] **Automatic Migrations on Startup**
  - Configured in `Program.cs` using `MigrateAsync()`
  - Database created automatically if it doesn't exist
  - All pending migrations applied on startup

- [x] **Dependency Injection Setup**
  - `Application/DependencyInjection.cs` - Registers application services
  - `Infrastructure/DependencyInjection.cs` - Registers DbContext and repositories
  - All services registered in `Program.cs`

- [x] **Table Naming Convention**
  - All tables renamed from plural to singular
  - Entity configurations updated with `ToTable()` calls
  - Migration created: `RenameTablesToSingular`

### Current Database Schema ✅

| Table Name | Status |
|-----------|--------|
| Client | ✅ Created |
| Trainer | ✅ Created |
| Lesson | ✅ Created |
| LessonRegistration | ✅ Created |
| MembershipCard | ✅ Created |
| CreditTransaction | ✅ Created |

### Documentation Created ✅

- [x] `DATABASE_SETUP.md` - Complete database configuration guide
- [x] `PHASE_1.2_COMPLETE.md` - Phase 1.2 completion summary
- [x] `BUILD_ERRORS_FIXED.md` - Build issues resolution
- [x] `TABLE_NAMES_FIXED.md` - Table renaming documentation
- [x] `NuGet.config` - Package source configuration
- [x] `.gitignore` - Comprehensive .NET/Blazor gitignore

---

### 1.3 Core Services Implementation 🔴 **IN PROGRESS**

#### Tasks

- [ ] **CreditTransactionService**
  ```csharp
  public interface ICreditTransactionService
  {
      Task<int> GetClientBalanceAsync(Guid clientId);
      Task<IReadOnlyCollection<CreditTransactionDto>> GetClientTransactionsAsync(Guid clientId);
      Task CreateReservationAsync(Guid clientId, Guid lessonRegistrationId, int amount);
      Task ConvertReservationToDeductionAsync(Guid lessonRegistrationId);
      Task CancelReservationAsync(Guid lessonRegistrationId);
  }
  
  public class CreditTransactionService : ICreditTransactionService
  {
      private readonly ICreditTransactionRepository _repository;
      
      public async Task<int> GetClientBalanceAsync(Guid clientId)
      {
          var transactions = await _repository.GetByClientIdAsync(clientId);
          return transactions.Sum(t => t.Amount);
      }
      
      public async Task CreateReservationAsync(Guid clientId, Guid lessonRegistrationId, int amount)
      {
          var balance = await GetClientBalanceAsync(clientId);
          if (balance < amount)
              throw new BusinessRuleException("Insufficient credits");
          
          var transaction = new CreditTransactionDto(
              Guid.NewGuid(),
              clientId,
              -amount, // Negative for reservation
              TransactionType.Reservation,
              $"Reserved for lesson",
              DateTime.UtcNow,
              lessonRegistrationId,
              null
          );
          
          await _repository.AddAsync(transaction);
      }
      
      // ... other methods
  }
  ```

- [ ] **LessonRegistrationService**
  ```csharp
  public interface ILessonRegistrationService
  {
      Task RegisterForLessonAsync(Guid clientId, Guid lessonId, Guid membershipCardId);
      Task ConfirmAttendanceAsync(Guid registrationId, Guid trainerId);
      Task MarkNoShowAsync(Guid registrationId);
      Task CancelRegistrationAsync(Guid registrationId, Guid clientId);
      Task<IReadOnlyCollection<LessonRegistrationDto>> GetLessonRegistrationsAsync(Guid lessonId);
  }
  
  public class LessonRegistrationService : ILessonRegistrationService
  {
      private readonly ILessonRegistrationRepository _registrationRepository;
      private readonly ILessonRepository _lessonRepository;
      private readonly ICreditTransactionService _creditService;
      private readonly IMembershipCardService _membershipCardService;
      
      public async Task RegisterForLessonAsync(Guid clientId, Guid lessonId, Guid membershipCardId)
      {
          // 1. Validate lesson exists and is open
          var lesson = await _lessonRepository.GetByIdAsync(lessonId)
              ?? throw new NotFoundException("Lesson not found");
          
          if (lesson.Status != LessonStatus.Open)
              throw new BusinessRuleException("Lesson is not open for registration");
          
          // 2. Check if lesson is full
          var registrations = await _registrationRepository.GetByLessonIdAsync(lessonId);
          if (registrations.Count >= lesson.MaxParticipants)
              throw new BusinessRuleException("Lesson is full");
          
          // 3. Check if already registered
          if (registrations.Any(r => r.ClientId == clientId && r.Status == RegistrationStatus.Registered))
              throw new BusinessRuleException("Already registered for this lesson");
          
          // 4. Check credit balance
          var balance = await _creditService.GetClientBalanceAsync(clientId);
          if (balance < lesson.PriceInCredits)
              throw new BusinessRuleException("Insufficient credits");
          
          // 5. Create registration
          var registration = new LessonRegistrationDto(
              Guid.NewGuid(),
              lessonId,
              clientId,
              membershipCardId,
              DateTime.UtcNow,
              RegistrationStatus.Registered,
              null,
              null,
              lesson.PriceInCredits
          );
          
          await _registrationRepository.AddAsync(registration);
          
          // 6. Reserve credits
          await _creditService.CreateReservationAsync(clientId, registration.Id, lesson.PriceInCredits);
      }
      
      public async Task ConfirmAttendanceAsync(Guid registrationId, Guid trainerId)
      {
          var registration = await _registrationRepository.GetByIdAsync(registrationId)
              ?? throw new NotFoundException("Registration not found");
          
          if (registration.Status != RegistrationStatus.Registered)
              throw new BusinessRuleException("Registration cannot be confirmed");
          
          // Update registration
          var updatedRegistration = registration with
          {
              Status = RegistrationStatus.Confirmed,
              AttendanceConfirmedAt = DateTime.UtcNow,
              ConfirmedByTrainerId = trainerId
          };
          
          await _registrationRepository.UpdateAsync(updatedRegistration);
          
          // Convert reservation to deduction
          await _creditService.ConvertReservationToDeductionAsync(registrationId);
      }
      
      // ... other methods
  }
  ```

### 1.4 Basic UI Pages

#### Tasks

- [ ] **Client Dashboard** (`/client/dashboard`)
  - Display credit balance
  - List membership cards
  - Recent transactions
  - Upcoming lessons

- [ ] **Browse Lessons** (`/lessons`)
  - List all open lessons
  - Filter by date, trainer, availability
  - Show lesson details
  - Register button

- [ ] **Trainer Dashboard** (`/trainer/dashboard`)
  - List trainer's lessons
  - Create new lesson button
  - Upcoming lessons

- [ ] **Lesson Details** (`/lessons/{id}`)
  - Full lesson information
  - List of registered participants
  - Availability counter

- [ ] **Create/Edit Lesson** (`/trainer/lessons/create`)
  - Form for lesson details
  - Date/time picker
  - Price in credits
  - Max participants

- [ ] **Attendance Confirmation** (`/trainer/lessons/{id}/attendance`)
  - List of registered clients
  - Check-in buttons
  - Real-time updates

### 1.5 Deliverables

✅ **Working MVP with:**
- ⏳ Clients can view lessons (UI pending)
- ⏳ Clients can register (service pending, credits reserved)
- ⏳ Trainers can create lessons (UI pending)
- ⏳ Trainers can confirm attendance (service & UI pending)
- ⏳ Credits automatically deducted on confirmation (service pending)
- ⏳ No-show releases credits (service pending)

**Phase 1 Status:** 50% Complete (2 of 4 sections done)
- ✅ 1.1 Domain Models
- ✅ 1.2 Database Setup
- ⏳ 1.3 Core Services
- ⏳ 1.4 Basic UI Pages

---

## 💳 Phase 2: Payment Integration

**Goal:** Integrate Mollie for credit purchases  
**Duration:** 1-2 weeks  
**Priority:** HIGH 🔴

### 2.1 Mollie Setup

#### Tasks

- [ ] **Install Mollie SDK**
  ```bash
  dotnet add package Mollie.Api
  ```

- [ ] **Configuration**
  ```json
  // appsettings.json
  {
    "Mollie": {
      "ApiKey": "test_xxxxx",
      "WebhookUrl": "https://yourdomain.com/api/webhooks/mollie",
      "RedirectUrl": "https://yourdomain.com/payments/complete"
    }
  }
  ```

- [ ] **Create Payment Service**
  ```csharp
  public interface IPaymentService
  {
      Task<string> CreatePaymentAsync(Guid clientId, decimal amount, int credits);
      Task HandleWebhookAsync(string paymentId);
      Task<PaymentStatus> GetPaymentStatusAsync(string paymentId);
  }
  
  public class MolliePaymentService : IPaymentService
  {
      private readonly MollieClient _mollieClient;
      private readonly ICreditTransactionService _creditService;
      private readonly IConfiguration _configuration;
      
      public async Task<string> CreatePaymentAsync(Guid clientId, decimal amount, int credits)
      {
          var payment = await _mollieClient.CreatePaymentAsync(new PaymentRequest
          {
              Amount = new Amount(Currency.EUR, amount),
              Description = $"Purchase of {credits} credits",
              RedirectUrl = _configuration["Mollie:RedirectUrl"],
              WebhookUrl = _configuration["Mollie:WebhookUrl"],
              Metadata = new Dictionary<string, string>
              {
                  { "clientId", clientId.ToString() },
                  { "credits", credits.ToString() }
              }
          });
          
          return payment.Links.Checkout.Href;
      }
      
      public async Task HandleWebhookAsync(string paymentId)
      {
          var payment = await _mollieClient.GetPaymentAsync(paymentId);
          
          if (payment.Status == PaymentStatus.Paid)
          {
              var clientId = Guid.Parse(payment.Metadata["clientId"]);
              var credits = int.Parse(payment.Metadata["credits"]);
              
              // Create credit transaction
              await _creditService.AddCreditsAsync(clientId, credits, paymentId);
          }
      }
  }
  ```

- [ ] **Create Webhook Controller**
  ```csharp
  [ApiController]
  [Route("api/webhooks")]
  public class WebhooksController : ControllerBase
  {
      private readonly IPaymentService _paymentService;
      
      [HttpPost("mollie")]
      public async Task<IActionResult> MollieWebhook([FromForm] string id)
      {
          await _paymentService.HandleWebhookAsync(id);
          return Ok();
      }
  }
  ```

### 2.2 Credit Purchase Flow

#### Tasks

- [ ] **Purchase Credits Page** (`/credits/purchase`)
  ```razor
  @page "/credits/purchase"
  
  <div class="max-w-4xl mx-auto p-6">
      <h1 class="text-3xl font-bold mb-6">Purchase Credits</h1>
      
      <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
          <CreditPackage 
              Credits="10" 
              Price="10.00" 
              OnPurchase="HandlePurchase" />
          <CreditPackage 
              Credits="50" 
              Price="45.00" 
              Discount="10%" 
              OnPurchase="HandlePurchase" />
          <CreditPackage 
              Credits="100" 
              Price="80.00" 
              Discount="20%" 
              OnPurchase="HandlePurchase" />
      </div>
  </div>
  
  @code {
      private async Task HandlePurchase(int credits, decimal price)
      {
          var paymentUrl = await PaymentService.CreatePaymentAsync(ClientId, price, credits);
          NavigationManager.NavigateTo(paymentUrl);
      }
  }
  ```

- [ ] **Payment Completion Page** (`/payments/complete`)
  - Show payment status
  - Display new credit balance
  - Link back to dashboard

### 2.3 Deliverables

✅ **Payment System:**
- Clients can purchase credits via Mollie
- Webhook processes payments automatically
- Transactions are tracked
- Credit balance updated in real-time

---

## ✅ Phase 3: Attendance & Credit Management

**Goal:** Refine attendance and credit workflows  
**Duration:** 1-2 weeks  
**Priority:** HIGH 🔴

### 3.1 Enhanced Attendance System

#### Tasks

- [ ] **Bulk Attendance Confirmation**
  ```csharp
  public async Task ConfirmMultipleAttendancesAsync(IEnumerable<Guid> registrationIds, Guid trainerId)
  {
      foreach (var id in registrationIds)
      {
          await ConfirmAttendanceAsync(id, trainerId);
      }
  }
  ```

- [ ] **Attendance UI Improvements**
  - Select all checkbox
  - Filter by status
  - Search by client name
  - Real-time updates with SignalR

- [ ] **Post-Lesson Automatic Closure**
  ```csharp
  public class LessonClosureBackgroundService : BackgroundService
  {
      protected override async Task ExecuteAsync(CancellationToken stoppingToken)
      {
          while (!stoppingToken.IsCancellationRequested)
          {
              // Find lessons that ended > 2 hours ago and are still InProgress
              var lessonsToClose = await _lessonRepository.GetLessonsToCloseAsync();
              
              foreach (var lesson in lessonsToClose)
              {
                  // Auto-close and handle unconfirmed registrations
                  await _lessonService.CloseLessonAsync(lesson.Id);
              }
              
              await Task.Delay(TimeSpan.FromMinutes(15), stoppingToken);
          }
      }
  }
  ```

### 3.2 Credit Expiration

#### Tasks

- [ ] **Expiration Logic**
  ```csharp
  public async Task<int> GetAvailableCreditsAsync(Guid clientId)
  {
      var membershipCards = await _membershipCardRepository.GetByClientIdAsync(clientId);
      
      return membershipCards
          .Where(mc => !mc.ExpiresAt.HasValue || mc.ExpiresAt.Value > DateTime.UtcNow)
          .Sum(mc => mc.RemainingCredits);
  }
  ```

- [ ] **Expiration Warnings**
  - Email notification 7 days before expiration
  - Dashboard warning for expiring credits

### 3.3 Deliverables

✅ **Enhanced System:**
- Streamlined attendance confirmation
- Automatic lesson closure
- Credit expiration handling
- Real-time UI updates

---

## 🎨 Phase 4: Enhanced Features

**Goal:** Improve user experience  
**Duration:** 2-3 weeks  
**Priority:** MEDIUM 🟡

### 4.1 Authentication & Authorization

#### Tasks

- [ ] **Add ASP.NET Core Identity**
  ```bash
  dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore
  ```

- [ ] **Create User Roles**
  ```csharp
  public static class Roles
  {
      public const string Admin = "Admin";
      public const string Trainer = "Trainer";
      public const string Client = "Client";
  }
  ```

- [ ] **Implement Login/Register Pages**
  - Email confirmation
  - Password reset
  - Two-factor authentication (optional)

- [ ] **Authorization Policies**
  ```csharp
  services.AddAuthorization(options =>
  {
      options.AddPolicy("TrainerOnly", policy => 
          policy.RequireRole(Roles.Trainer, Roles.Admin));
      options.AddPolicy("ClientOnly", policy => 
          policy.RequireRole(Roles.Client));
  });
  ```

### 4.2 Email Notifications

#### Tasks

- [ ] **Install Email Service**
  ```bash
  dotnet add package SendGrid
  ```

- [ ] **Email Templates**
  - Registration confirmation
  - Lesson reminder (24h before)
  - Payment confirmation
  - Credit expiration warning
  - Attendance confirmation

- [ ] **Email Service Implementation**
  ```csharp
  public interface IEmailService
  {
      Task SendRegistrationConfirmationAsync(string email, LessonDto lesson);
      Task SendLessonReminderAsync(string email, LessonDto lesson);
      Task SendPaymentConfirmationAsync(string email, int credits, decimal amount);
  }
  ```

- [ ] **Background Job for Reminders**
  ```csharp
  public class EmailReminderBackgroundService : BackgroundService
  {
      protected override async Task ExecuteAsync(CancellationToken stoppingToken)
      {
          while (!stoppingToken.IsCancellationRequested)
          {
              var tomorrow = DateTime.UtcNow.AddDays(1);
              var lessonsToRemind = await _lessonRepository.GetLessonsByDateAsync(tomorrow);
              
              foreach (var lesson in lessonsToRemind)
              {
                  var registrations = await _registrationRepository.GetByLessonIdAsync(lesson.Id);
                  foreach (var reg in registrations)
                  {
                      await _emailService.SendLessonReminderAsync(reg.Client.Email, lesson);
                  }
              }
              
              await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
          }
      }
  }
  ```

### 4.3 Cancellation Policy

#### Tasks

- [ ] **Add Cancellation Deadline**
  ```csharp
  public class Lesson
  {
      // ... existing properties
      public int CancellationDeadlineHours { get; set; } = 24; // Default 24h
  }
  ```

- [ ] **Cancellation Logic**
  ```csharp
  public async Task CancelRegistrationAsync(Guid registrationId, Guid clientId)
  {
      var registration = await _registrationRepository.GetByIdAsync(registrationId);
      var lesson = await _lessonRepository.GetByIdAsync(registration.LessonId);
      
      var hoursUntilLesson = (lesson.StartTime - DateTime.UtcNow).TotalHours;
      
      if (hoursUntilLesson < lesson.CancellationDeadlineHours)
      {
          throw new BusinessRuleException(
              $"Cannot cancel within {lesson.CancellationDeadlineHours} hours of the lesson");
      }
      
      // Update registration status
      var updated = registration with { Status = RegistrationStatus.Cancelled };
      await _registrationRepository.UpdateAsync(updated);
      
      // Release credits
      await _creditService.CancelReservationAsync(registrationId);
  }
  ```

- [ ] **UI for Cancellation**
  - Show cancellation deadline on registration
  - Allow cancellation if within deadline
  - Show reason if deadline passed

### 4.4 Waitlist

#### Tasks

- [ ] **Create Waitlist Entity**
  ```csharp
  public class Waitlist
  {
      public Guid Id { get; set; }
      public Guid LessonId { get; set; }
      public Lesson Lesson { get; set; } = null!;
      public Guid ClientId { get; set; }
      public Client Client { get; set; } = null!;
      public DateTime AddedAt { get; set; }
      public int Position { get; set; }
  }
  ```

- [ ] **Waitlist Service**
  ```csharp
  public interface IWaitlistService
  {
      Task AddToWaitlistAsync(Guid clientId, Guid lessonId);
      Task RemoveFromWaitlistAsync(Guid waitlistId);
      Task NotifyWaitlistAsync(Guid lessonId);
  }
  ```

- [ ] **Auto-notify on Cancellation**
  - When someone cancels, notify first person on waitlist
  - Give them 24h to register before moving to next person

### 4.5 Deliverables

✅ **Enhanced UX:**
- User authentication & roles
- Email notifications
- Cancellation policy
- Waitlist functionality

---

## 🚀 Phase 5: Advanced Features

**Goal:** Advanced functionality  
**Duration:** 2-3 weeks  
**Priority:** LOW 🟢

### 5.1 QR Code Check-in

#### Tasks

- [ ] **Install QRCoder**
  ```bash
  dotnet add package QRCoder
  ```

- [ ] **Generate QR Codes**
  ```csharp
  public interface IQrCodeService
  {
      byte[] GenerateQrCode(string data);
      string GenerateCheckInToken(Guid registrationId);
      Task<bool> ValidateCheckInTokenAsync(string token);
  }
  
  public class QrCodeService : IQrCodeService
  {
      public byte[] GenerateQrCode(string data)
      {
          using var qrGenerator = new QRCodeGenerator();
          using var qrCodeData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
          using var qrCode = new PngByteQRCode(qrCodeData);
          return qrCode.GetGraphic(20);
      }
      
      public string GenerateCheckInToken(Guid registrationId)
      {
          var payload = new
          {
              RegistrationId = registrationId,
              ExpiresAt = DateTime.UtcNow.AddHours(2)
          };
          
          return Convert.ToBase64String(
              Encoding.UTF8.GetBytes(JsonSerializer.Serialize(payload)));
      }
  }
  ```

- [ ] **QR Code UI**
  - Client receives QR code in email before lesson
  - Trainer scans QR code to confirm attendance
  - Mobile-friendly scanner interface

### 5.2 Different Price Tiers

#### Tasks

- [ ] **Create CustomerType Enum**
  ```csharp
  public enum CustomerType
  {
      Regular,
      Student,
      Senior,
      Employee
  }
  ```

- [ ] **Add to Client Entity**
  ```csharp
  public class Client
  {
      // ... existing properties
      public CustomerType CustomerType { get; set; }
      public DateTime? DateOfBirth { get; set; }
  }
  ```

- [ ] **Price Calculation**
  ```csharp
  public int CalculateLessonPrice(Lesson lesson, Client client)
  {
      var basePrice = lesson.PriceInCredits;
      
      return client.CustomerType switch
      {
          CustomerType.Student => (int)(basePrice * 0.8), // 20% discount
          CustomerType.Senior => (int)(basePrice * 0.85),  // 15% discount
          CustomerType.Employee => (int)(basePrice * 0.9), // 10% discount
          _ => basePrice
      };
  }
  ```

### 5.3 Subscription System

#### Tasks

- [ ] **Create Subscription Entity**
  ```csharp
  public class Subscription
  {
      public Guid Id { get; set; }
      public Guid ClientId { get; set; }
      public Client Client { get; set; } = null!;
      public string Name { get; set; } = null!;
      public int CreditsPerMonth { get; set; }
      public decimal MonthlyPrice { get; set; }
      public DateTime StartDate { get; set; }
      public DateTime? EndDate { get; set; }
      public bool IsActive { get; set; }
  }
  ```

- [ ] **Recurring Payment Setup**
  - Use Mollie Subscriptions API
  - Auto-credit monthly
  - Handle failed payments

- [ ] **Background Job**
  ```csharp
  public class SubscriptionBackgroundService : BackgroundService
  {
      protected override async Task ExecuteAsync(CancellationToken stoppingToken)
      {
          while (!stoppingToken.IsCancellationRequested)
          {
              var today = DateTime.UtcNow.Date;
              var subscriptions = await _subscriptionRepository.GetActiveDueSubscriptionsAsync(today);
              
              foreach (var subscription in subscriptions)
              {
                  await ProcessSubscriptionRenewalAsync(subscription);
              }
              
              await Task.Delay(TimeSpan.FromHours(24), stoppingToken);
          }
      }
  }
  ```

### 5.4 No-show Cost Configuration

#### Tasks

- [ ] **Add NoShowPolicy to Lesson**
  ```csharp
  public class Lesson
  {
      // ... existing properties
      public NoShowPolicy NoShowPolicy { get; set; }
  }
  
  public class NoShowPolicy
  {
      public NoShowPolicyType Type { get; set; }
      public int Percentage { get; set; } // 0-100
      public int FixedAmount { get; set; }
  }
  
  public enum NoShowPolicyType
  {
      NoCharge,
      Percentage,
      FixedAmount,
      FullCharge
  }
  ```

- [ ] **Update Attendance Logic**
  ```csharp
  public async Task MarkNoShowAsync(Guid registrationId)
  {
      var registration = await _registrationRepository.GetByIdAsync(registrationId);
      var lesson = await _lessonRepository.GetByIdAsync(registration.LessonId);
      
      int chargeAmount = lesson.NoShowPolicy.Type switch
      {
          NoShowPolicyType.NoCharge => 0,
          NoShowPolicyType.Percentage => 
              (int)(registration.CreditsReserved * lesson.NoShowPolicy.Percentage / 100.0),
          NoShowPolicyType.FixedAmount => lesson.NoShowPolicy.FixedAmount,
          NoShowPolicyType.FullCharge => registration.CreditsReserved,
          _ => 0
      };
      
      if (chargeAmount > 0)
      {
          await _creditService.ChargeNoShowFeeAsync(registration.ClientId, registrationId, chargeAmount);
      }
      else
      {
          await _creditService.CancelReservationAsync(registrationId);
      }
      
      var updated = registration with { Status = RegistrationStatus.NoShow };
      await _registrationRepository.UpdateAsync(updated);
  }
  ```

### 5.5 Deliverables

✅ **Advanced Features:**
- QR code check-in system
- Customer type pricing
- Subscription system
- Configurable no-show policies

---

## 📊 Phase 6: Analytics & Reporting

**Goal:** Insights and business intelligence  
**Duration:** 1-2 weeks  
**Priority:** LOW 🟢

### 6.1 Trainer Reports

#### Tasks

- [ ] **Create Reporting Service**
  ```csharp
  public interface IReportingService
  {
      Task<TrainerReportDto> GetTrainerReportAsync(Guid trainerId, DateTime from, DateTime to);
      Task<LessonAttendanceReportDto> GetLessonAttendanceAsync(Guid lessonId);
      Task<FinancialReportDto> GetFinancialReportAsync(DateTime from, DateTime to);
  }
  
  public record TrainerReportDto
  {
      public int TotalLessons { get; init; }
      public int TotalParticipants { get; init; }
      public int AverageAttendance { get; init; }
      public decimal NoShowRate { get; init; }
      public Dictionary<string, int> LessonTypeBreakdown { get; init; }
  }
  ```

- [ ] **Report Pages**
  - `/trainer/reports/overview` - Dashboard with key metrics
  - `/trainer/reports/attendance` - Attendance trends
  - `/trainer/reports/financial` - Revenue breakdown

### 6.2 Admin Dashboard

#### Tasks

- [ ] **System-wide Metrics**
  ```csharp
  public record SystemMetricsDto
  {
      public int TotalClients { get; init; }
      public int ActiveClients { get; init; }
      public int TotalLessonsThisMonth { get; init; }
      public decimal TotalRevenueThisMonth { get; init; }
      public int TotalCreditsInCirculation { get; init; }
      public decimal AverageNoShowRate { get; init; }
  }
  ```

- [ ] **Charts & Visualizations**
  - Install ApexCharts or Chart.js
  - Revenue over time
  - Lesson popularity
  - Client growth

### 6.3 Export Functionality

#### Tasks

- [ ] **Export to CSV/Excel**
  ```csharp
  public interface IExportService
  {
      byte[] ExportTransactionsToCsv(IEnumerable<CreditTransactionDto> transactions);
      byte[] ExportAttendanceToExcel(IEnumerable<LessonRegistrationDto> registrations);
  }
  ```

- [ ] **PDF Reports**
  - Install QuestPDF
  - Generate monthly statements
  - Attendance certificates

### 6.4 Deliverables

✅ **Analytics:**
- Trainer reports
- Admin dashboard
- Export functionality
- PDF generation

---

## 🗄️ Database Schema

### Complete Schema Diagram

```sql
-- Clients
CREATE TABLE Clients (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    PhoneNumber NVARCHAR(20),
    CustomerType INT NOT NULL DEFAULT 0,
    DateOfBirth DATE,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

-- Trainers
CREATE TABLE Trainers (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    FirstName NVARCHAR(100) NOT NULL,
    LastName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    Bio NVARCHAR(MAX),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);

-- MembershipCards
CREATE TABLE MembershipCards (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    ClientId UNIQUEIDENTIFIER NOT NULL FOREIGN KEY REFERENCES Clients(Id),
    Name NVARCHAR(100) NOT NULL,
    TotalCredits INT NOT NULL,
    RemainingCredits INT NOT NULL,
    PurchasedAt DATETIME2 NOT NULL,
    ExpiresAt DATETIME2
);

-- Lessons
CREATE TABLE Lessons (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX),
    StartTime DATETIME2 NOT NULL,
    EndTime DATETIME2 NOT NULL,
    PriceInCredits INT NOT NULL,
    MaxParticipants INT NOT NULL,
    Status INT NOT NULL DEFAULT 0,
    TrainerId UNIQUEIDENTIFIER NOT NULL FOREIGN KEY REFERENCES Trainers(Id),
    CancellationDeadlineHours INT NOT NULL DEFAULT 24,
    NoShowPolicyType INT NOT NULL DEFAULT 0,
    NoShowPolicyPercentage INT,
    NoShowPolicyFixedAmount INT
);

-- LessonRegistrations
CREATE TABLE LessonRegistrations (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    LessonId UNIQUEIDENTIFIER NOT NULL FOREIGN KEY REFERENCES Lessons(Id) ON DELETE CASCADE,
    ClientId UNIQUEIDENTIFIER NOT NULL FOREIGN KEY REFERENCES Clients(Id),
    MembershipCardId UNIQUEIDENTIFIER NOT NULL FOREIGN KEY REFERENCES MembershipCards(Id),
    RegisteredAt DATETIME2 NOT NULL,
    Status INT NOT NULL DEFAULT 0,
    AttendanceConfirmedAt DATETIME2,
    ConfirmedByTrainerId UNIQUEIDENTIFIER FOREIGN KEY REFERENCES Trainers(Id),
    CreditsReserved INT NOT NULL
);

-- CreditTransactions
CREATE TABLE CreditTransactions (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    ClientId UNIQUEIDENTIFIER NOT NULL FOREIGN KEY REFERENCES Clients(Id),
    Amount INT NOT NULL,
    Type INT NOT NULL,
    Description NVARCHAR(500) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    RelatedLessonRegistrationId UNIQUEIDENTIFIER FOREIGN KEY REFERENCES LessonRegistrations(Id),
    PaymentReference NVARCHAR(100)
);

-- Waitlist
CREATE TABLE Waitlists (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    LessonId UNIQUEIDENTIFIER NOT NULL FOREIGN KEY REFERENCES Lessons(Id) ON DELETE CASCADE,
    ClientId UNIQUEIDENTIFIER NOT NULL FOREIGN KEY REFERENCES Clients(Id),
    AddedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    Position INT NOT NULL
);

-- Subscriptions
CREATE TABLE Subscriptions (
    Id UNIQUEIDENTIFIER PRIMARY KEY,
    ClientId UNIQUEIDENTIFIER NOT NULL FOREIGN KEY REFERENCES Clients(Id),
    Name NVARCHAR(100) NOT NULL,
    CreditsPerMonth INT NOT NULL,
    MonthlyPrice DECIMAL(10,2) NOT NULL,
    StartDate DATE NOT NULL,
    EndDate DATE,
    IsActive BIT NOT NULL DEFAULT 1,
    MollieSubscriptionId NVARCHAR(100)
);

-- Indexes
CREATE INDEX IX_MembershipCards_ClientId ON MembershipCards(ClientId);
CREATE INDEX IX_Lessons_TrainerId ON Lessons(TrainerId);
CREATE INDEX IX_Lessons_StartTime ON Lessons(StartTime);
CREATE INDEX IX_LessonRegistrations_LessonId ON LessonRegistrations(LessonId);
CREATE INDEX IX_LessonRegistrations_ClientId ON LessonRegistrations(ClientId);
CREATE INDEX IX_CreditTransactions_ClientId ON CreditTransactions(ClientId);
CREATE INDEX IX_Waitlists_LessonId ON Waitlists(LessonId);
```

---

## 🧪 Testing Strategy

### Unit Tests

```csharp
// Example test
public class MembershipCardServiceTests
{
    [Fact]
    public async Task PurchaseMembershipCard_ValidData_CreatesCard()
    {
        // Arrange
        var repository = new Mock<IMembershipCardRepository>();
        var service = new MembershipCardService(repository.Object);
        
        // Act
        await service.PurchaseMembershipCardAsync(
            Guid.NewGuid(), 
            "10 Credits", 
            10, 
            DateTime.UtcNow.AddMonths(6));
        
        // Assert
        repository.Verify(r => r.AddAsync(It.IsAny<MembershipCardDto>()), Times.Once);
    }
    
    [Fact]
    public async Task UseCreditAsync_InsufficientCredits_ThrowsException()
    {
        // Arrange
        var card = new MembershipCardDto(
            Guid.NewGuid(), 
            Guid.NewGuid(), 
            "Test", 
            10, 
            0,  // No remaining credits
            DateTime.UtcNow, 
            null);
        
        var repository = new Mock<IMembershipCardRepository>();
        repository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>())).ReturnsAsync(card);
        
        var service = new MembershipCardService(repository.Object);
        
        // Act & Assert
        await Assert.ThrowsAsync<BusinessRuleException>(
            () => service.UseCreditAsync(card.Id));
    }
}
```

### Integration Tests

```csharp
public class LessonRegistrationIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task RegisterForLesson_ValidRequest_ReturnsSuccess()
    {
        // Test full flow: registration → credit reservation → database changes
    }
}
```

### Testing Checklist

- [ ] Unit tests for all services (>80% coverage)
- [ ] Integration tests for critical flows
- [ ] End-to-end tests with Playwright
- [ ] Load testing with k6 or JMeter
- [ ] Security testing (OWASP Top 10)

---

## 🚀 Deployment Strategy

### Infrastructure

```yaml
# docker-compose.yml
version: '3.8'
services:
  web:
    build: .
    ports:
      - "80:80"
      - "443:443"
    environment:
      - ASPNETCORE_ENVIRONMENT=Production
      - ConnectionStrings__DefaultConnection=${DB_CONNECTION_STRING}
      - Mollie__ApiKey=${MOLLIE_API_KEY}
    depends_on:
      - db
  
  db:
    image: postgres:15
    environment:
      - POSTGRES_DB=lessonio
      - POSTGRES_PASSWORD=${DB_PASSWORD}
    volumes:
      - postgres_data:/var/lib/postgresql/data

volumes:
  postgres_data:
```

### CI/CD Pipeline (Azure DevOps)

```yaml
# azure-pipelines.yml
trigger:
  - master

pool:
  vmImage: 'ubuntu-latest'

variables:
  buildConfiguration: 'Release'

stages:
- stage: Build
  jobs:
  - job: Build
    steps:
    - task: UseDotNet@2
      inputs:
        version: '8.x'
    
    - task: DotNetCoreCLI@2
      displayName: 'Restore packages'
      inputs:
        command: 'restore'
    
    - task: DotNetCoreCLI@2
      displayName: 'Build'
      inputs:
        command: 'build'
        arguments: '--configuration $(buildConfiguration)'
    
    - task: DotNetCoreCLI@2
      displayName: 'Run tests'
      inputs:
        command: 'test'
        arguments: '--configuration $(buildConfiguration) --collect:"XPlat Code Coverage"'
    
    - task: PublishCodeCoverageResults@1
      inputs:
        codeCoverageTool: 'Cobertura'
        summaryFileLocation: '$(Agent.TempDirectory)/**/*coverage.cobertura.xml'

- stage: Deploy
  dependsOn: Build
  condition: and(succeeded(), eq(variables['Build.SourceBranch'], 'refs/heads/master'))
  jobs:
  - deployment: DeployWeb
    environment: 'production'
    strategy:
      runOnce:
        deploy:
          steps:
          - task: AzureWebApp@1
            inputs:
              azureSubscription: 'Azure-Connection'
              appName: 'lessonio-app'
              package: '$(Pipeline.Workspace)/**/*.zip'
```

### Monitoring

- [ ] Application Insights for logging
- [ ] Health checks endpoint
- [ ] Performance monitoring
- [ ] Error tracking (Sentry)
- [ ] Uptime monitoring

---

## 📅 Timeline Summary

| Phase | Duration | Priority | Dependencies |
|-------|----------|----------|--------------|
| Phase 1: Core Foundation | 2-3 weeks | HIGH 🔴 | None |
| Phase 2: Payment Integration | 1-2 weeks | HIGH 🔴 | Phase 1 |
| Phase 3: Attendance & Credits | 1-2 weeks | HIGH 🔴 | Phase 1, 2 |
| Phase 4: Enhanced Features | 2-3 weeks | MEDIUM 🟡 | Phase 1, 2, 3 |
| Phase 5: Advanced Features | 2-3 weeks | LOW 🟢 | Phase 1-4 |
| Phase 6: Analytics & Reporting | 1-2 weeks | LOW 🟢 | Phase 1-3 |

**Total Estimated Time:** 9-15 weeks (2-4 months)

---

## 🎯 Success Criteria

### MVP (End of Phase 3)
- ✅ Clients can register and login
- ✅ Clients can purchase credits via Mollie
- ✅ Clients can browse and register for lessons
- ✅ Trainers can create and manage lessons
- ✅ Trainers can confirm attendance
- ✅ Credits automatically deducted on attendance
- ✅ No-show releases credits
- ✅ Basic email notifications
- ✅ Responsive UI

### Full Release (End of Phase 6)
- ✅ All MVP features
- ✅ Waitlist functionality
- ✅ Cancellation policies
- ✅ QR code check-in
- ✅ Subscription system
- ✅ Customer type pricing
- ✅ Analytics and reporting
- ✅ Export functionality
- ✅ Comprehensive documentation
- ✅ 80%+ test coverage

---

## 📚 Resources & Links

### Documentation
- [.NET 8 Documentation](https://docs.microsoft.com/dotnet/core/)
- [Blazor Documentation](https://docs.microsoft.com/aspnet/core/blazor/)
- [Mollie API Reference](https://docs.mollie.com/)
- [Entity Framework Core](https://docs.microsoft.com/ef/core/)

### Tools
- [Visual Studio 2022](https://visualstudio.microsoft.com/)
- [Azure DevOps](https://dev.azure.com/)
- [Postman](https://www.postman.com/) - API testing
- [DB Browser for SQLite](https://sqlitebrowser.org/) - Local DB management

### Libraries to Consider
- **FluentValidation** - Input validation
- **AutoMapper** - Object mapping
- **Serilog** - Structured logging
- **Hangfire** - Background jobs
- **SignalR** - Real-time updates
- **QuestPDF** - PDF generation
- **EPPlus** - Excel generation

---

## 🤝 Contributing

When implementing features:

1. Create a feature branch from `master`
2. Follow Clean Architecture principles
3. Write unit tests for business logic
4. Update this document if architecture changes
5. Create pull request with detailed description
6. Ensure CI pipeline passes
7. Get code review approval
8. Merge to master

---

## 📝 Notes

- Keep this document updated as implementation progresses
- Mark completed tasks with ✅
- Add actual completion dates for tracking
- Document any deviations from the plan
- Update timeline estimates based on actual progress

---

<div align="center">
  <p><strong>Ready to build something amazing! 🚀</strong></p>
  <p>Let's create the best lesson management system!</p>
</div>
