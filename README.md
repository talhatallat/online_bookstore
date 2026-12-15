# Csharp Bookstore System

A console-based online bookstore built in C#. It loads a catalogue of books from a CSV dataset, supports searching and browsing, handles multi-item purchases with a single VAT receipt, and generates sales and stock reports.

## Features

- **Role-based users:** an abstract `Users` base class with `Customers` (standard pricing) and `Staff` (5% discount) subclasses.
- **Catalogue from CSV:** books are loaded at runtime from `books.csv`, so the inventory can be changed without recompiling.
- **Search and browse:** find books by genre or ID, or list the whole catalogue in a formatted table.
- **Basket checkout:** buy several titles in one session, then receive one receipt.
- **Irish VAT receipt:** VAT is calculated from VAT-inclusive prices, with a net, VAT and gross breakdown.
- **Sales and stock reports:** total revenue, revenue by genre with a bar chart, and low-stock alerts.
- **Input validation:** every prompt re-asks until it receives a valid answer.

## Design

- **Inheritance:** `Customers` and `Staff` inherit shared purchase and browse behaviour from `Users`, and each overrides only its discount rate.
- **Encapsulation:** fields are private, properties are read-only where they should be, and the discount is clamped so it can't make a price negative.
- **Static services:** `Inventory` and `Reports` manage shared state for the whole program.
- **Separation of concerns:** data loading, user behaviour, reporting and the entry point live in separate classes.

## UML Diagram 
<img src="https://raw.githubusercontent.com/talhatallat/csharp-bookstore-system/main/uml.png" alt="UML diagram of the bookstore system" width="600"/>
![UML Class Diagram](../UML%20Class%20Diagram.png)

## Project structure

```
bookstore/
├── Program.cs      Entry point and menu loop
├── Books.cs        Book class (data model)
├── Users.cs        Users (abstract), Customers, Staff
├── Inventory.cs    CSV loading, search and catalogue display
├── Reports.cs      Sales recording, receipts and summary report
└── books.csv       Starting inventory dataset
```

## Getting started

**Requirements:** .NET 6.0 or later (or .NET Framework 4.7.2+), Visual Studio 2022 or the `dotnet` CLI.

```bash
git clone https://github.com/<your-username>/csharp-bookstore-system.git
cd csharp-bookstore-system
dotnet run
```

The program reads `books.csv` from the output folder. Make sure the file's *Copy to Output Directory* setting is *Copy if newer* when using Visual Studio.

## Usage

1. Choose customer or staff.
2. Pick an option from the menu: search by genre, buy, view reports, browse, or quit.
3. When buying, enter a book ID and quantity, then choose whether to add another book.
4. The receipt prints once the basket is finished.

## Possible improvements

- Save sales and stock changes back to a file so they persist between sessions.
- Replace the simple CSV split with a quote-aware parser to support commas inside titles.
- Add unit tests for the discount and VAT calculations.

## Author

<Talha Tallat> · [LinkedIn](https://linkedin.com/in/talhatallat) · Dublin Business School