using System;
using System.Collections.Generic;
using System.Linq;

namespace bookstore // namespace bookstore contains all the classes related to the bookstore application
{ // beganing of the namespace body.
    // One completed sale. AmountPaid is the amount after any discount.
    public class Sale // class Sale has access modifier public, so that it can be accessed from other classes in the bookstore namespace. It represents a completed sale of a book, including the book sold, the quantity sold, and the amount paid by the customer after any discount.
    { // beganing of the Sale class body.
        //auto-implemented properties
        public Book Book { get; } // the book that was sold and get the book object from the Book class
        public int Quantity { get; } // the number of copies sold and get the quantity of the book sold from the Book class
        public decimal AmountPaid { get; } // the total amount paid by the customer for this sale, after any discount

        public Sale(Book book, int quantity, decimal amountPaid) // parameterized constructor for the Sale class, which takes a Book object, an integer quantity, and a decimal amountPaid as parameters. It initializes the properties of the Sale object with the provided values.
        { // beganing of the Sale constructor body.
            Book = book; // assign the book parameter to the Book property of the Sale object
            Quantity = quantity; // assign the quantity parameter to the Quantity property of the Sale object
            AmountPaid = amountPaid; // assign the amountPaid parameter to the AmountPaid property of the Sale object
        } // end of the Sale constructor body.
    } // end of the Sale class body.

    public class Reports // class Reports has access modifier public, so that it can be accessed from other classes in the bookstore namespace. It contains methods related to generating sales and stock reports for the bookstore application.
    { // beganing of the Reports class body.
        public const int LowStockThreshold = 5; // alert when a book has fewer copies than this
        public const decimal VatRate = 0.23m; // Irish standard rate. Printed books are zero-rated (0%): set to 0m if your brief says so.
        private static int receiptCounter = 0; // counter for receipts issued in this session

        public static List<Sale> Sales { get; } = new List<Sale>(); // list of completed sales for the current session

        public static void RecordSale(Book book, int quantity, decimal amountPaid) // method to record a completed sale by adding a new Sale object to the Sales list. It takes a Book object, an integer quantity, and a decimal amountPaid as parameters.
        { // beganing of the RecordSale method body.
            Sales.Add(new Sale(book, quantity, amountPaid)); // create a new Sale object with the provided parameters and add it to the Sales list
        } // end of the RecordSale method body.

        public static void ShowSummary() // method to display a summary of sales and stock information for the bookstore application. It prints various statistics and reports to the console, including total revenue, copies sold, low-stock alerts, and revenue by genre.
        { // beganing of the ShowSummary method body.
            const int width = 52;
            string heavy = new string('=', width);
            string light = new string('-', width);

            // Figures for the overview
            decimal totalRevenue = Sales.Sum(s => s.AmountPaid);
            int copiesSold = Sales.Sum(s => s.Quantity);
            int titles = Inventory.BookList.Count;
            int copiesLeft = Inventory.BookList.Sum(b => b.Quantity);
            decimal stockValue = Inventory.BookList.Sum(b => b.Price * b.Quantity);

            Console.WriteLine("\n\n\n");
            Console.WriteLine(heavy);
            Console.WriteLine(Centre("SALES AND STOCK REPORT", width));
            Console.WriteLine(Centre($"Generated {DateTime.Now:dd/MM/yyyy HH:mm}", width));
            Console.WriteLine(heavy);

            // Overview
            Console.WriteLine("OVERVIEW");
            Console.WriteLine(light);
            Console.WriteLine($"{"Titles in catalogue",-30}{titles,22}");
            Console.WriteLine($"{"Copies sold this session",-30}{copiesSold,22}");
            Console.WriteLine($"{"Copies remaining",-30}{copiesLeft,22}");
            Console.WriteLine($"{"Sales revenue (incl. VAT)",-30}{Money(totalRevenue),22}");
            Console.WriteLine($"{"Value of remaining stock",-30}{Money(stockValue),22}");
            Console.WriteLine();

            // Revenue by genre, with a simple bar chart
            Console.WriteLine("REVENUE BY GENRE");
            Console.WriteLine(light);

            var byGenre = Sales
                .GroupBy(s => s.Book.Genre)
                .Select(g => new { Genre = g.Key, Revenue = g.Sum(s => s.AmountPaid) })
                .OrderByDescending(g => g.Revenue)
                .ToList();

            if (byGenre.Count == 0)
            {
                Console.WriteLine("  No sales yet.");
            }
            else
            {
                decimal maxRevenue = byGenre.Max(g => g.Revenue);
                foreach (var g in byGenre)
                {
                    int bars = maxRevenue > 0 ? (int)Math.Round(g.Revenue / maxRevenue * 20m) : 0;
                    Console.WriteLine($"  {g.Genre,-10}{new string('#', bars),-20} {Money(g.Revenue),12}");
                }
            }
            Console.WriteLine();

            // Low-stock alerts, lowest first
            Console.WriteLine($"LOW-STOCK ALERTS (fewer than {LowStockThreshold} copies)");
            Console.WriteLine(light);

            var lowStock = Inventory.BookList // get the list of books with low stock by filtering the Inventory.BookList for books with a quantity less than the LowStockThreshold, and then ordering them by quantity in ascending order
                .Where(b => b.Quantity < LowStockThreshold)
                .OrderBy(b => b.Quantity)
                .ToList();

            if (lowStock.Count == 0)
            {
                Console.WriteLine("  All titles are well stocked.");
            }
            else
            {
                Console.WriteLine($"  {"ID",-8}{"Title",-30}{"Left",6}");
                foreach (Book b in lowStock)
                {
                    Console.WriteLine($"  {b.Id,-8}{Shorten(b.Title, 30),-30}{b.Quantity,6}");
                }
            }

            Console.WriteLine(heavy);
        } // end of the ShowSummary method body.

        // Print a receipt for the current basket of books purchased by the user
        public static void PrintReceipt(string accountType, List<(Book book, int amount, decimal total, decimal discount, decimal toPay)> basket) // method to print a receipt for the current basket of books purchased by the user. It takes the account type (Customer or Staff) and a list of tuples representing the books in the basket, including the book object, amount, total price, discount, and amount to pay.
        { // beganing of the PrintReceipt method body.
            receiptCounter++; // increment the receipt counter for each receipt printed in the current session

            decimal subtotal = basket.Sum(c => c.total); // calculate the subtotal by summing the total price of each book in the basket
            decimal discount = basket.Sum(c => c.discount); // calculate the total discount by summing the discount for each book in the basket
            decimal toPay = basket.Sum(c => c.toPay); // calculate the total amount to pay by summing the amount to pay for each book in the basket

            // Prices include VAT, so work the VAT out of the amount paid
            decimal net = Math.Round(toPay / (1 + VatRate), 2); // calculate the net amount (excluding VAT) by dividing the total amount to pay by (1 + VAT rate) and rounding to 2 decimal places
            decimal vat = toPay - net; // calculate the VAT amount by subtracting the net amount from the total amount to pay

            string heavy = new string('=', 44);
            string light = new string('-', 44);

            Console.WriteLine();
            Console.WriteLine(heavy);
            Console.WriteLine(Centre("ONLINE BOOKSTORE", 44));
            Console.WriteLine(Centre("Tax Receipt", 44));
            Console.WriteLine(Centre("VAT Reg No: IE1234567X", 44)); // replace with your VAT number
            Console.WriteLine(Centre("Dublin, Ireland", 44));       // replace with your address
            Console.WriteLine(heavy);
            Console.WriteLine($"Receipt No:  {receiptCounter:D5}");
            Console.WriteLine($"Date:        {DateTime.Now:dd/MM/yyyy HH:mm}");
            Console.WriteLine($"Account:     {accountType}");
            Console.WriteLine(light);
            Console.WriteLine($"{"Item",-26}{"Qty",4}{"Amount",14}");
            Console.WriteLine(light);
            foreach (var c in basket)
            {
                Console.WriteLine($"{Shorten(c.book.Title, 26),-26}{c.amount,4}{Money(c.total),14}");
            }
            Console.WriteLine(light);
            Console.WriteLine($"{"Subtotal (incl. VAT)",-30}{Money(subtotal),14}");
            if (discount > 0)
            {
                Console.WriteLine($"{"Staff discount",-30}{"-" + Money(discount),14}");
            }
            else {Console.WriteLine($"{"No discount applied",-30}{Money(0),14}");}
            Console.WriteLine(heavy);
            Console.WriteLine($"{"TOTAL PAYABLE",-30}{Money(toPay),14}");
            Console.WriteLine(heavy);
            Console.WriteLine();
            Console.WriteLine("VAT breakdown");
            Console.WriteLine($"{"Rate",-8}{"Net",12}{"VAT",12}{"Gross",12}");
            Console.WriteLine($"{(VatRate * 100).ToString("0") + "%",-8}{Money(net),12}{Money(vat),12}{Money(toPay),12}");
            Console.WriteLine(light);
            Console.WriteLine(Centre("Thank you for shopping with us!", 44));
            Console.WriteLine(Centre("Keep this receipt for your records.", 44));
            Console.WriteLine(heavy);
        } // end of the PrintReceipt method body.

        private static string Money(decimal value) // method to format a decimal value as a currency string with the Euro symbol (€) and two decimal places
        { // beganing of the Money method body.
            return "€" + value.ToString("0.00"); // concatenate the Euro symbol (€) with the string representation of the decimal value formatted to two decimal places
        } // end of the Money method body.

        private static string Centre(string text, int width) // method to center-align the text within a specified width
        { // beganing of the Centre method body.
            return text.PadLeft((width + text.Length) / 2).PadRight(width); // PadLeft() method adds spaces to the left of the text to center it within the specified width, and PadRight() method adds spaces to the right of the text to ensure it occupies the full width.
        } // end of the Centre method body.

        private static string Shorten(string text, int max) // method to shorten the text if it exceeds the maximum length
        { // beganing of the Shorten method body.
            return text.Length <= max ? text : text.Substring(0, max - 2) + ".."; // if the text is longer than the maximum length, return the substring of the text from index 0 to max - 2 and add ".." at the end
        } // end of the Shorten method body.
    } // end of the Reports class body.
} // end of the namespace body.