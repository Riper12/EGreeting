# 💌 E-Greeting Services — ASP.NET Core 8 Web Application

A full-featured intranet E-Greeting portal for organizations to help employees celebrate and appreciate each other.

---

## 📋 Project Overview

This project is based on the E-Greeting Services synopsis. It allows employees to:
- Send digital greeting cards for birthdays, anniversaries, achievements, and more
- View their inbox and read greetings they received
- Set reminders for important dates (with optional HR notification)

HR admins get additional tools:
- Manage all employee accounts (enable/disable)
- View comprehensive reports on greeting activity
- Manage the greeting card library
- View all HR-flagged reminders

---

## 🧱 Tech Stack

| Layer         | Technology                                |
|---------------|-------------------------------------------|
| Framework     | ASP.NET Core 8 MVC                        |
| Auth          | ASP.NET Core Identity                     |
| ORM           | Entity Framework Core 8                   |
| Database      | SQL Server (LocalDB for dev)              |
| Frontend      | Razor Views + Vanilla CSS/JS              |
| Fonts         | Playfair Display + DM Sans (Google Fonts) |

---

## 🗂️ Project Structure

```
EGreeting/
├── Controllers/
│   ├── AccountController.cs    ← Login, Register, Logout
│   ├── HomeController.cs       ← Landing page, Dashboard
│   ├── GreetingController.cs   ← Send, Inbox, View, Browse Cards
│   ├── HRController.cs         ← HR admin panel (HR role only)
│   └── ReminderController.cs   ← Add/view/delete reminders
│
├── Models/
│   └── Models.cs               ← All domain models + ViewModels
│
├── Data/
│   ├── ApplicationDbContext.cs ← EF Core DbContext + seed data
│   └── DbInitializer.cs        ← Seeds roles + demo users on startup
│
├── Views/
│   ├── Shared/_Layout.cshtml   ← Site-wide nav + layout
│   ├── Account/                ← Login, Register, AccessDenied
│   ├── Home/                   ← Index (landing), Dashboard
│   ├── Greeting/               ← Send, Inbox, View, Cards
│   ├── HR/                     ← Index, Report, Reminders, AddCard, Cards
│   └── Reminder/               ← Index, Add
│
└── wwwroot/
    ├── css/site.css            ← All styles (warm coral/cream theme)
    └── js/site.js              ← Tabs, card selector, filters
```

---

## 🚀 Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server or SQL Server LocalDB (comes with Visual Studio)
- Visual Studio 2022 or VS Code with C# extension

### Step-by-Step Setup

**1. Clone / extract the project**
```bash
cd EGreeting
```

**2. Restore packages**
```bash
dotnet restore
```

**3. Apply database migrations**
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

**4. Run the application**
```bash
dotnet run
```

**5. Open in browser**
```
https://localhost:5001
```

The database will be automatically seeded with demo accounts and 10 greeting cards on first run.

---

## 👤 Demo Accounts

| Role     | Email                    | Password    |
|----------|--------------------------|-------------|
| HR Admin | hr@egreeting.com         | Hr@12345!   |
| Employee | alice@egreeting.com      | Emp@12345!  |
| Employee | bob@egreeting.com        | Emp@12345!  |
| Employee | carol@egreeting.com      | Emp@12345!  |
| Employee | david@egreeting.com      | Emp@12345!  |

---

## 🎯 Modules

### 1. Authentication Module
- Secure login/logout with ASP.NET Core Identity
- Role-based access control (HR | Employee)
- Password hashing, anti-forgery tokens on all forms

### 2. HR Module
- View and manage all employee accounts
- Enable/disable employee access
- Access reports and HR-flagged reminders
- Manage greeting card library

### 3. Employee Module
- Self-registration
- Personal dashboard with stats
- Send and receive greetings

### 4. Send Greeting Module
- Browse 10+ greeting card templates across 7 categories
- Filter cards by category
- Pick recipient from employee list
- Write personalized message

### 5. Inbox Module
- Two-panel inbox: Received | Sent
- Unread badge indicators
- Mark as read on open
- Full greeting view with card design

### 6. Reminder Module
- Add reminders with title, date, type, and notes
- Optional "Notify HR" flag
- Upcoming reminders shown on dashboard
- HR can see all HR-flagged reminders

### 7. Reports Module (HR only)
- Total employees, greetings, read/unread stats
- Bar charts for greetings by category
- Top senders leaderboard
- Full greetings table
- HR-flagged reminders table

---

## 🗄️ Database Schema

```
AspNetUsers (ApplicationUser)
  ├── Id, UserName, Email, PasswordHash (Identity)
  ├── FullName, Department, Role, DateJoined, IsActive

GreetingCards
  ├── Id, Title, Category, ImageUrl, Description, IsActive

SentGreetings
  ├── Id, SenderId → AspNetUsers
  ├── RecipientId → AspNetUsers
  ├── GreetingCardId → GreetingCards
  ├── PersonalMessage, SentAt, IsRead, ReadAt

Reminders
  ├── Id, UserId → AspNetUsers
  ├── Title, Description, EventDate, EventType
  ├── NotifyHR, IsNotified, CreatedAt
```

---

## ⚙️ Configuration

Edit `appsettings.json` to change:
- `ConnectionStrings:DefaultConnection` — your SQL Server connection string
- `EmailSettings` — SMTP config for future email notifications

---

## 🔮 Future Enhancements

1. **Email Notifications** — Send actual emails via MailKit when a greeting is received
2. **Background Service** — Auto-trigger HR reminders on event dates using IHostedService
3. **File Upload** — Allow custom card image uploads
4. **Push Notifications** — Real-time unread badge with SignalR
5. **Mobile App** — Wrap in MAUI or expose REST API
6. **Audit Log** — Track all actions for compliance

---

## 📄 License

Built as an educational/internal project. Customize freely for your organization.
