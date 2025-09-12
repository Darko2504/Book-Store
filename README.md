# 🎬 Movie Renting MVC Application

This is an ASP.NET Core MVC application for movie renting, developed as part of a homework assignment at **Avenga Academy**.

## Features

### User
- Login via `?userId=` query string
- Rent available movies
- View rented movies
- Return rented movies

### Manager
- Login via `?managerId=` query string
- Create new movies
- Edit existing movies
- Delete movies

> ⚠️ Note: No authentication is implemented. User and manager IDs are passed through the query string.

## Architecture

The project follows **N-Tier Architecture** with the following layers:

📦 **Domain** – Business models and entities  
📤 **DTOs** – Clean data transfer between layers  
🧠 **Services** – Application logic  
🗃️ **Repositories** – Data access via **Entity Framework Core**  
🛠️ **Helpers & Mappers** – Utilities and mapping logic  
   **Unit of Work Pattern** – Efficient and consistent data operations 💡


## Technologies Used

- ASP.NET Core MVC
- Entity Framework Core
- SQL Server LocalDB
- C#
- LINQ

## Database

- The application uses a **local database** (SQL Server LocalDB).
- EF Core is used for data access and migrations.

## How to Run

1. Clone the repository:
   ```bash
   git clone https://github.com/Darko2504/Movie-Store.git
2.Apply EF Core migrations
   ```bash
    dotnet ef database update
