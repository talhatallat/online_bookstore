using System;
using System.Collections.Generic;
using System.Linq;

namespace bookstore
{
    // One completed sale. AmountPaid is the amount after any discount.
    public class Sale
    {
        public Book Book { get; }
        public int Quantity { get; }
        public decimal AmountPaid { get; }

        public Sale(Book book, int quantity, decimal amountPaid)
        {
            Book = book;
            Quantity = quantity;
            AmountPaid = amountPaid;
        }
    }

    public class Reports
    {
        public const int LowStockThreshold = 5; // alert when a book has fewer copies than this
        public const decimal VatRate = 0.23m; // Irish standard rate. Printed books are zero-rated (0%): set to 0m if your brief says so.
        private static int receiptCounter = 0;

        public static List<Sale> Sales { get; } = new List<Sale>();

        public static void RecordSale(Book book, int quantity, decimal amountPaid)
        {
            Sales.Add(new Sale(book, quantity, amountPaid));
        }

        public static void ShowSummary()
        {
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

            var lowStock = Inventory.BookList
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
        }

        public static void PrintReceipt(string accountType, List<(Book book, int amount, decimal total, decimal discount, decimal toPay)> basket)
        {
            receiptCounter++;

            decimal subtotal = basket.Sum(c => c.total);
            decimal discount = basket.Sum(c => c.discount);
            decimal toPay = basket.Sum(c => c.toPay);

            // Prices include VAT, so work the VAT out of the amount paid
            decimal net = Math.Round(toPay / (1 + VatRate), 2);
            decimal vat = toPay - net;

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
        }

        private static string Money(decimal value)
        {
            return "€" + value.ToString("0.00");
        }

        private static string Centre(string text, int width)
        {
            return text.PadLeft((width + text.Length) / 2).PadRight(width);
        }

        private static string Shorten(string text, int max)
        {
            return text.Length <= max ? text : text.Substring(0, max - 2) + "..";
        }
    }
}