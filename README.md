Bookstore Inventory System

## Overview
The Bookstore Inventory System is a C#-based console application for managing book inventory. It allows users to add Paper Books, E-Books, and Demo Books, remove outdated editions, filter by publication year, and handle purchases with type-specific delivery using core OOP principles.

## Features
- **Add Books** – Enter book details (ISBN, Title, Author, Publication Year, Price, and Quantity for paper books) with duplicate ISBN validation.
- **Remove Outdated Books** – List and remove books published before a specified year.
- **Display Books by Year** – Filter and view books matching a given publication year.
- **Buy Books** – Purchase books by ISBN with automatic stock decrements for paper books, email delivery for e-books, and non-sale handling for demo books.
- **Input Validation** – Ensures numeric inputs for year, price, quantity, and menu selections are safely parsed.
- **OOP Architecture** – Built using an abstract `Book` base class with `Paper_Book`, `EBook`, and `Demo_Book` subclasses managed by an `Inventory` class.

## Installation

### Prerequisites
Ensure you have the [.NET SDK](https://dotnet.microsoft.com/download) installed on your system.

### Steps
1. Clone this repository:
   ```bash
   git clone [https://github.com/](https://github.com/)<your-username>/csharp-bookstore-inventory.git
Navigate to the project folder:
cd csharp-bookstore-inventory
Run the application:
dotnet run
