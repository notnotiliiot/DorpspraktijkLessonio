in Developer Powershell...
ga naar root solution folder:
c:\git\DorpspraktijkLessonio\

... en type:

npm install
npm run build:css


# Dorpspraktijk Lessonio

A digital lesson and credit system for sports, coaching, or group classes where customers purchase credits in advance and only pay for lessons they actually attended.

## 📋 Table of Contents

- [Overview](#-overview)
- [Technology Stack](#-technology-stack)
- [Application Purpose](#-application-purpose)
- [Roles](#-roles)
- [Credit System](#-credit-system)
- [Lesson Management](#-lesson-management)
- [Registration Process](#-registration-process)
- [Attendance Registration](#-attendance-registration)
- [No-show Policy](#-no-show-policy)
- [Automation](#-automation-and-reliability)
- [Future Extensions](#-future-extensions)
- [Getting Started](#-getting-started)

---

## 🎯 Overview

Dorpspraktijk Lessonio is a modern credit system that allows trainers and customers to work together in a fair and transparent way. Customers purchase credits in advance, register for lessons, and only pay when they actually attend. The trainer decides on-site who was present.

### Why This System?

- ✅ **Reduced administrative burden** for trainers
- ✅ **No disputes** about payments
- ✅ **Fair no-show policy** - pay only for what you use
- ✅ **Flexible and expandable** to stricter rules if needed
- ✅ **Complete transparency** via audit trail

---

## 🛠️ Technology Stack

- **Backend Framework**: .NET 8
- **Frontend**: Blazor Server
- **UI Framework**: Tailwind CSS + Flowbite
- **Programming Language**: C# 12.0
- **Architecture**: Clean Architecture (Domain, Application, Infrastructure, WebUI)
- **Payments**: Mollie (online payment provider)

### Project Structure

```
DorpspraktijkLessonio/
├── Domain/              # Domain models and business logic
├── Application/         # Use cases, services and DTOs
├── Infrastructure/      # Data access, external services
└── WebUI/              # Blazor Server application
```

---

## 📘 Application Purpose

The application is a lesson and credit system for sports, coaching, or group classes, where customers purchase credits in advance, register for lessons, and the trainer determines who was actually present.

**Only for customers who actually attended will the lesson price be deducted from their credit balance.**

The system is designed to:
- Limit administrative burden for trainers
- Avoid disputes about payments
- Deal fairly and flexibly with no-shows
- Be expandable to stricter rules in the future

---

## 👥 Roles

### 👤 Customer

**Capabilities:**
- ✓ Purchase credits via online payment
- ✓ View credit balance
- ✓ Browse available lessons
- ✓ Register for lessons (if space available and sufficient credits)
- ✓ Only charged after actual attendance

### 🧑‍🏫 Trainer

**Capabilities:**
- ✓ Create and manage lessons
- ✓ View list of registered customers per lesson
- ✓ Confirm who is actually present
- ✓ No manual payment handling required
- ✓ Automatic processing of deductions

---

## 💳 Credit System

### Core Concept

Credits represent a monetary value and are purchased via an online payment provider (Mollie).

**Properties:**
- Each payment results in a **credit transaction**
- The balance is **calculated**, not manually adjusted
- Complete **audit trail** of all transactions

**Benefits:**
```
✓ Transparency        - Every change is traceable
✓ Audit trail         - Who, what, when
✓ Easy corrections    - Refunds via new transactions
✓ No balance errors   - Calculated based on transactions
```

### Credit Flow

```
1. Customer buys credits     → Online payment via Mollie
2. Payment confirmed         → Credit transaction created
3. Balance updated           → Calculated based on all transactions
4. Customer registers        → Credits reserved (not yet deducted)
5. Lesson takes place        → Trainer confirms attendance
6. Credits deducted          → Final deduction upon attendance
```

---

## 📅 Lesson Management

### Lesson Properties

A lesson contains:
- Title / lesson type
- Date and time
- Price in credits
- Maximum number of participants
- Trainer
- Status (open, in progress, closed)

### Trainer Responsibilities

The trainer is responsible for:
1. Creating lessons
2. Tracking attendance
3. Confirming participants

---

## 📝 Registration Process

### Flow for the Customer

```mermaid
graph LR
    A[Customer views lessons] --> B[Customer registers]
    B --> C{Checks}
    C -->|Space available?| D{Credits?}
    C -->|Full| E[Reject]
    D -->|Sufficient| F[Create reservation]
    D -->|Insufficient| E
    F --> G[Credits reserved]
```

### Credit Reservation

During registration, the following happens:

1. **Create reservation** for the lesson amount
2. **No deduction** (not yet paid)
3. Credits **temporarily blocked** for that lesson

**Why Reserve?**

| Benefit | Explanation |
|---------|-------------|
| 🛡️ Protection | Customer cannot register without balance |
| 🔒 Blocking | Credits cannot be used twice |
| ✅ Certainty | Trainer knows payment is possible |

---

## ✅ Attendance Registration

### Flow for the Trainer

**Step 1:** Trainer opens the lesson  
**Step 2:** Sees list of all registered customers  
**Step 3:** For each customer, the trainer can:
- ✓ Confirm attendance
- ✗ Do nothing (no-show)

### Processing

#### ✅ Attendance Confirmed
```
→ Reservation is converted to final deduction
→ Credit balance is decreased
→ Transaction is recorded
```

#### ✗ No-show (lenient option)
```
→ No deduction
→ Reservation automatically expires
→ Credits are released
```

> **💡 The trainer doesn't need to calculate or correct anything.**  
> The system handles everything automatically.

---

## 🚫 No-show Policy

### Current Choice: Lenient Policy

The application currently uses a **lenient no-show policy**:

- ✗ No attendance = **no deduction**
- ✗ **No penalties**
- ✗ **No refunds** needed

### ⚠️ Important

- This rule is in the **logic**, not in the interface
- It can be **easily adjusted** later
- For example: charge no-show with 50% discount
- Or: allow cancellation up to 24h before the lesson

---

## 🤖 Automation and Reliability

The system is designed so that:

| Principle | Implementation |
|-----------|----------------|
| 💳 Automatic payments | Via Mollie payment provider |
| 🛡️ Error prevention | Validations at every step |
| 📊 Transparency | Complete audit trail |
| 🚀 No manual tasks | Everything automated |
| 👤 No financial burden | Trainer has no payment responsibility |

### Clear Distinction

The system distinguishes between:

```
1. Registration      → Reserve credits
2. Attendance        → Trainer confirms
3. Deduction         → Automatic processing
```

Every action is **traceable**: who, what, when.

---

## 🚀 Future Extensions

The current design allows for easy future additions:

### Planned Features

- [ ] **No-show costs** (percentage or fixed amount)
- [ ] **Late cancellation rules** (e.g., 24h before lesson)
- [ ] **Subscriptions** (fixed credits per month)
- [ ] **QR-code check-in** (automatic attendance)
- [ ] **Different prices** per customer type (student, senior, etc.)
- [ ] **Waitlist** functionality
- [ ] **Email notifications** (reminders, confirmations)
- [ ] **Reports** for trainers

> 💡 **Without having to rewrite the basic structure.**  
> The Clean Architecture and current setup make extensions straightforward.

---

## 📦 Getting Started

### Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js](https://nodejs.org/) (for Tailwind CSS)
- IDE: Visual Studio 2022 or JetBrains Rider

### Installation

1. **Clone the repository**
   ```bash
   git clone https://dev.azure.com/ilisegarmyn/Dorpspraktijk%20Lessonio/_git/Dorpspraktijk%20Lessonio
   cd "Dorpspraktijk Lessonio"
   ```

2. **Install npm dependencies (for Tailwind CSS)**
   ```bash
   cd WebUI
   npm install
   npm run css:build
   cd ..
   ```

3. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

4. **Build the solution**
   ```bash
   dotnet build
   ```

5. **Run the application**
   ```bash
   dotnet run --project WebUI
   ```

6. **Open in browser**
   ```
   https://localhost:5001
   ```


### Running Tests

To run all automated tests (unit, application, and infrastructure):

```sh
dotnet test
```

- This will build the solution and execute all xUnit tests in the `DorpspraktijkLessonio.Tests` project.
- Make sure you have restored all NuGet packages and built the solution first.
- You can also run tests from Visual Studio Test Explorer or Rider’s test runner.

---

For continuous Tailwind CSS compilation during development:

```bash
cd WebUI
npx tailwindcss -i ./Styles/app.css -o ./wwwroot/css/app.css --watch
```

More info: see [WebUI/TAILWIND_SETUP.md](WebUI/TAILWIND_SETUP.md)

---

## 📚 Documentation

- [Tailwind Setup Guide](WebUI/TAILWIND_SETUP.md) - Configuration of Tailwind CSS and Flowbite
- [README Tailwind](README_TAILWIND.md) - Comprehensive Tailwind documentation

---

## 🎨 UI Screenshots

*Coming soon - screenshots of the landing page and various modules*

---

## 🧩 Summary

The application:

✅ Works with **prepaid credits**  
✅ Only charges for **actual attendance**  
✅ Gives **control to the trainer**  
✅ Protects against **balance issues**  
✅ Is **fair, simple, and scalable**

> 👉 **Business logic is central, the user interface follows this logic.**

---

## 📄 License

*Add your license here*

---

## 👤 Contact

**Dorpspraktijk Lessonio**  
Email: info@lessonio.com  
Phone: +32 123 456 789

---

<div align="center">
  <p>Made with ❤️ for trainers and students</p>
  <p><strong>Dorpspraktijk Lessonio</strong> - Fair, Transparent, Simple</p>
</div>
