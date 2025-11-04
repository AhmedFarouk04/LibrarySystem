# 📚 Library Management System (C# .NET Console App)

A professional **Library Management System** built in **C#** using **Object-Oriented Programming (OOP)** and **SOLID principles**.  
The project demonstrates clean architecture, event-driven design, and layered code structure to simulate real-world library operations.

---

## 🚀 Key Features

### 🧱 Core Functionalities

- Add / Update / Remove books and members.
- Borrow, return, and renew books.
- Check book availability and borrowing history.

### 💰 Fine & Penalty System

- Automatically calculates late-return fines.
- Supports viewing and managing fines per member.

### 🎟️ Reservation System

- Allows users to reserve unavailable books.
- Notifies users automatically when a reserved book becomes available.

### 📚 Recommendation Engine

- Suggests books based on author or category preferences.

### ⭐ Book Reviews & Ratings

- Members can rate and review books (1–5 stars).
- Calculates average ratings per book.

### 📊 Reports & Statistics

- Most borrowed books.
- Most active members.
- Borrowing rates and percentages.

### 🔔 Event-Driven Notifications

- `BookReturned` → Triggers automatic notification.
- `DueDateApproaching` → Alerts members when return date is near.

---

## 🧠 Tech Stack & Concepts Used

| Category              | Description                                        |
| --------------------- | -------------------------------------------------- |
| **Language**          | C# (.NET 8 Console Application)                    |
| **Architecture**      | Multi-layer (Entities, Interfaces, Services, Core) |
| **Design Principles** | SOLID + Clean Code + Encapsulation                 |
| **Advanced C#**       | Generics, Delegates, Events, LINQ, Tuples          |
| **Data Handling**     | In-memory Lists (can be extended to SQL/EF Core)   |
| **Testing Interface** | Console-based modular UI                           |

---

## 🏗️ Project Architecture
