# Lab 5 – Starter Code Analysis
## Overview
The original program is a console-based Library Management System. It keeps track of books, users, and borrowed books using lists and a dictionary. It also loads book and user information from CSV files.

## Main Features
### Book Management
- `ReadBooks()` loads books from `Books.csv`.
- Books can be added, edited, deleted, and listed.
- Books with the same ID are grouped together to show available copies.

### User Management
- `ReadUsers()` loads users from `Users.csv`.
- Users can be added, edited, deleted, and listed.

### Borrowing and Returning
- `BorrowBook()` removes an available book and adds it to a user's borrowed-book list.
- `ReturnBook()` moves a borrowed book back to the available books list.
- `ListBorrowedBooks()` shows which books each user has borrowed.

## Blazor App
The Blazor app recreates these features using web pages instead of console menus. It uses a `LibraryService` to manage books and users and save changes to the CSV files. Borrowed-book information stays in memory and resets when the application restarts.