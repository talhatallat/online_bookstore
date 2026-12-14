using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bookstore
{
    // must have five classes: books, users, customers, staff, inventory. admin class is optional.
    public abstract class Users
    {
        public string Role { get; protected set; }

        // Each subclass decides its own discount.
        public abstract decimal CalculateDiscount(decimal total);

        public virtual void Browse() // purchase methods required in the base class
        {
            Inventory.BrowseCatalogue();
        }

        public virtual void Purchase()
        {
            var basket = new List<(Book book, int amount, decimal total, decimal discount, decimal toPay)>();

            while (true)
            {
                Console.Write("\nEnter book id to buy (Enter to finish): ");
                string id = (Console.ReadLine() ?? "").Trim();
                if (id == "") break;

                Book book = Inventory.BookList.Find(b => b.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
                if (book == null) { Console.WriteLine("No book has that id."); continue; }

                int available = book.Quantity - basket.Where(c => c.book == book).Sum(c => c.amount);
                if (available <= 0) { Console.WriteLine("Sorry, that book is out of stock."); continue; }

                Console.Write($"How many copies you want to buy? ({available} left in Stock): ");
                if (!int.TryParse(Console.ReadLine(), out int amount) || amount < 1 || amount > available)
                {
                    Console.WriteLine($"Please enter a whole number from 1 to {available}.");
                    continue;
                }

                decimal total = Math.Round(amount * book.Price, 2);
                decimal discount = CalculateDiscount(total);
                basket.Add((book, amount, total, discount, total - discount));

                Console.Write("Buy another book? (y/n): ");
                string answer = (Console.ReadLine() ?? "").Trim().ToLower();
                while (answer != "y" && answer != "n")
                {
                    Console.Write("Please enter y or n: ");
                    answer = (Console.ReadLine() ?? "").Trim().ToLower();
                }
                if (answer == "n") break;
            }

            if (basket.Count == 0)
            {
                return; // nothing bought, back to the menu
            }

            Reports.PrintReceipt(Role, basket); //calling the PrintReceipt method from Reports class

            foreach (var c in basket) // foreach loop goes throuh each element in the list
            {
                c.book.Quantity -= c.amount; //
                Reports.RecordSale(c.book, c.amount, c.toPay);
            }
        }
    }

    public class Customers : Users // Inheritance - Customers class inherits from Users class
    {
        public Customers()
        {
            Role = "Customer";
        }

        public override decimal CalculateDiscount(decimal total)
        {
            return 0m; // no discount
        }
    }

    public class Staff : Users // Inheritance - Staff class inherits from Users class
    {
        public Staff()
        {
            Role = "Staff";
        }

        public override decimal CalculateDiscount(decimal total)
        {
            return Math.Round(total * 0.05m, 2);
        }
    }
}