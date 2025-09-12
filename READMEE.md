# 📚 Bulky Book – ASP.NET Core MVC Application

Bulky Book is a book management (bookstore) web application built using **ASP.NET Core MVC**. It was developed by following a YouTube tutorial and serves as a great introduction to real-world web application 
development with layered architecture, Entity Framework Core, and Razor views.

---

## ✨ Features

🔹 Admin Panel for managing:
- 📁 **Categories**
- 📚 **Books (Products)**
- 🏢 **Companies**
- 👤 **Users & Roles**

🔹 Authentication & Authorization (Identity)
- 👤 Login, Register, and Role-Based Access
- 👮 Admin, Employee, and Individual User roles

🔹 Book Details & Shopping Cart
- 📦 Add books to cart
- 🛒 Manage quantity and remove items
- 💳 Place orders (simulated)

🔹 Order Management
- ✅ View orders by status
- ✏️ Update order/shipping details
- 🚚 Change order status

---

## 🧱 Architecture

The project is organized using **N-Tier Architecture**:

- **BulkyBook.Models** – Domain models  
- **BulkyBook.DataAccess** – Data layer using EF Core  
- **BulkyBook.Utility** – Constants, helpers, SD class  
- **BulkyBook.Web** – UI Layer (ASP.NET MVC with Razor Views)

🛠️ Uses the **Repository & Unit of Work** pattern to abstract data access.

---

## 🧰 Tech Stack

- ⚙️ ASP.NET Core MVC (.NET 8)
- 🗄️ Entity Framework Core
- 🧑‍🤝‍🧑 ASP.NET Identity
- 💅 Bootstrap 5 (for styling)
- 🎨 Razor View Engine
- 🛠️ Repository & Unit of Work Pattern
- 🔐 Role-based authorization

---

## 🚀 Getting Started

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/) (.NET 8)
- SQL Server (Express or LocalDB)
- Visual Studio 2022+ (recommended)

### Clone and Run

```bash
git clone https://github.com/Darko2504/MVC.git
cd Bulky
update database
