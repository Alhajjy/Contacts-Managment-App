# Contacts Management Application

![C#](https://img.shields.io/badge/C%23-10+-239120?logo=csharp&logoColor=white)  
![.NET](https://img.shields.io/badge/.NET-6.0+-512BD4?logo=.net&logoColor=white)  
![SQL Server](https://img.shields.io/badge/SQL_Server-2022+-CC2927?logo=microsoft-sql-server&logoColor=white)  
![Architecture](https://img.shields.io/badge/Architecture-3--Tier-blue)

A robust, well-structured **Contacts Management Console Application** built with **C#**, **.NET**, and **Microsoft SQL Server**, following industry-standard **3-Tier Architecture** (Presentation → Business Logic → Data Access). Designed for maintainability, scalability, and clean separation of concerns—ideal for enterprise-grade solutions.

---

## 🌟 Features

- ✅ **Full CRUD Operations**: Create, Read, Update, and Delete contacts.
- 🌍 **Country Support**: Contacts linked to a normalized `Countries` table with optional metadata (code, phone prefix).
- 🖼️ **Image Path Handling**: Store local image paths for contact avatars (nullable support).
- 🔍 **Efficient Data Access**: Parameterized SQL queries prevent injection; connection management ensures resource safety.
- 🧪 **Test-Ready Design**: Modular layers enable easy unit testing and future UI expansion (e.g., WinForms, WPF, or Web API).
- 📊 **Data Integrity**: Foreign key constraints, identity columns, and proper error handling.

---

## 🏗️ Architecture Overview

### 1. **Presentation Layer** (`PresentationLayer_ContactsConsoleApp`)
- Console-based interface for testing core functionality.
- Demonstrates real-world usage of business entities without tight coupling.

### 2. **Business Logic Layer** (`BusinessLayer_ContactsConsoleApp`)
- Encapsulates domain logic via `clsContact` and nested `clsCountry`.
- Implements **object state management** (`AddNew` vs `Update` modes).
- Validates existence, delegates persistence, and enforces business rules.

### 3. **Data Access Layer** (`DataAccessLayer_ContactsConsoleApp`)
- Handles all database interactions using **ADO.NET**.
- Secure, reusable methods with proper `SqlConnection` lifecycle management.
- Returns strongly-typed data or `DataTable` for flexibility.

### 4. **Database** (`ContactsDB` on SQL Server)
- Normalized schema with `Contacts` and `Countries` tables.
- Includes sample data and referential integrity via foreign keys.
- Optimized settings (full recovery model, query store enabled).

---

## 🛠️ Technologies Used

- **Language**: C# 10+
- **Framework**: .NET 6+ (Console App)
- **Database**: Microsoft SQL Server 2022
- **Patterns**: 3-Tier Architecture, Separation of Concerns, Encapsulation
- **Tools**: Visual Studio, SSMS

---

## 🚀 Getting Started

1. **Restore Database**  
   Run `ContactsDBScript.sql` on your local SQL Server instance.

2. **Update Connection String**  
   In `DataAccessSettings/DataSettings.cs`, ensure the connection string matches your environment:
   ```csharp
   public static string ConnectionString = "Server=.;Database=ContactsDB;User Id=sa;Password=123456;";
   ```

3. **Build & Run**  
   Open the solution in Visual Studio, restore NuGet packages (if any), and run the console app.  
   Uncomment test methods in `Program.cs` to validate functionality.

---

## 💡 Why This Project Stands Out

This application isn’t just a demo—it’s a **production-ready foundation** that demonstrates:

- Deep understanding of **enterprise software design principles**.
- Commitment to **clean, readable, and maintainable code**.
- Ability to structure applications for **future growth** (e.g., adding logging, validation, or web APIs).
- Proficiency in **database-first development** with real-world constraints.

Whether you're evaluating technical skill, architectural judgment, or attention to detail—this project delivers.

---

## 📬 Let’s Connect

Built by **[Alhajjy](https://github.com/Alhajjy)** — a passionate developer focused on building reliable, scalable software with clarity and purpose.

> *“Great code isn’t just functional—it tells a story.”*

---

Feel free to fork, extend, or integrate this into larger systems. Contributions and feedback are welcome!
