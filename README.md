Overview

The Bookstore Inventory System is a C#-based console application that allows users to manage book records, add new books across multiple types (Paper Books, E-Books, and Demo Books), remove outdated editions, display books by publication year, and process purchases with type-specific delivery. It is built using Object-Oriented Programming (OOP) principles such as inheritance, abstract classes, and polymorphism with an interactive CLI menu.

Features
Add Books – Enter book details (ISBN, Title, Author, Publication Year, Price, and Quantity for paper books) with duplicate ISBN checks.
Remove Outdated Books – List and remove books published before a specified year.
Display Books by Year – Filter and view books matching a given publication year.
Buy Books – Purchase books by ISBN with automatic stock decrements for paper books, email delivery for e-books, and non-sale handling for demo books.
Input Validation – Ensures numeric inputs for year, price, quantity, and menu selections are safely parsed.
OOP Architecture – Uses an abstract Book base class with Paper_Book, EBook, and Demo_Book subclasses managed by an Inventory class.
Installation
Prerequisites

Ensure you have the .NET SDK (with C# console application support) installed on your system.

Steps
Clone this repository:
git clone https://github.com/<your-username>/csharp-bookstore-inventory.git
Navigate to the project folder:
cd csharp-bookstore-inventory
Place the code in Program.cs (if not already present) and run the application:
dotnet run
