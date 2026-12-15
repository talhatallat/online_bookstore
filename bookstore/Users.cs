using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bookstore // namespace bookstore contains all the classes related to the bookstore application
{ // beganing of the namespace body.
    // must have five classes: books, users, customers, staff, inventory. admin class is optional.
    public abstract class Users // abstract class Users has access modifier public, so that it can be accessed from other classes in the bookstore namespace. It contains properties and methods related to users of the bookstore application. It is abstract because it is not meant to be instantiated directly, but rather to be inherited by subclasses such as Customers and Staff.
    { // beganing of the Users class body.
        public string Role { get; protected set; } // property Role has access modifier public, so that it can be accessed from other classes in the bookstore namespace. It is a string that represents the role of the user (e.g., "Customer" or "Staff"). The setter is protected, so that it can only be set by subclasses of Users.

        // Each subclass decides its own discount.
        public abstract decimal CalculateDiscount(decimal total); // abstract method CalculateDiscount has access modifier public, so that it can be accessed from other classes in the bookstore namespace. It takes a decimal parameter total and returns a decimal value representing the discount amount. Each subclass of Users must provide its own implementation of this method.

        public virtual void Browse() // purchase methods required in the base class
        { // beganing of the Browse method body.
            Inventory.BrowseCatalogue(); // calling the method from inventory class. This is not nesssary, but have it for furtur expension. 
        } // end of the Browse method body.

        public virtual void Purchase() // purchase method is virtual, so that it can be overridden in the subclasses
        { // beganing of the Purchase method body.
            // Create a basket to hold the books the user wants to buy. Each item in the basket is a tuple containing the book, the amount, the total price, the discount, and the amount to pay.
            var basket = new List<(Book book, int amount, decimal total, decimal discount, decimal toPay)>();

            while (true) 
            { // beganing of the while loop body.
                Console.Write("\nEnter book id to buy (Enter to finish): "); // .Write() method of class Console from system, displays the text in the console on a single line and the cursor remains on the same line.
                string id = (Console.ReadLine() ?? "").Trim(); // .ReadLine() method of class Console from system, reads the next line of characters from the standard input stream. If the input is null, it assigns an empty string to id. .Trim() method removes any leading or trailing whitespace characters from the input string.
                if (id == "") break; // if the user presses Enter without typing anything, break the loop and finish the purchase process.

                Book book = Inventory.BookList.Find(b => b.Id.Equals(id, StringComparison.OrdinalIgnoreCase)); // find the book in the inventory by its id, ignoring case. If the book is not found, book will be null.
                if (book == null) { Console.WriteLine("No book has that id."); continue; } // if the book is not found, print a message and continue to the next iteration of the loop.

                int available = book.Quantity - basket.Where(c => c.book == book).Sum(c => c.amount); // calculate the number of copies available for purchase by subtracting the total amount of that book already in the basket from the book's quantity in stock.
                if (available <= 0) { Console.WriteLine("Sorry, that book is out of stock."); continue; } // if there are no copies available for purchase, print a message and continue to the next iteration of the loop.

                Console.Write($"How many copies you want to buy? ({available} left in Stock): "); // display a text on the console asking the user how many copies they want to buy, showing the number of copies left in stock.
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
                while (answer != "y" && answer != "n") // while loop to validate the input
                { //beganing of the while loop body.
                    Console.Write("Please enter y or n: "); // print out the text on the console
                    answer = (Console.ReadLine() ?? "").Trim().ToLower(); // reassign the value of answer to the new input from the user
                } // end of the while loop body.

                if (answer == "y") // if the user enters y, call the FindByGenre method from Inventory class to find another book
                {
                    Inventory.FindByGenre();
                }

                else if (answer == "n") break; // else if the user enters n, break the loop and exit the purchase method
            } // end of the while loop body.

            if (basket.Count == 0) // if the basket is empty, print out the message and return to the main menu
            { // beganing of the if body.
                return; // nothing bought, back to the menu
            } // end of the if body.

            Reports.PrintReceipt(Role, basket); //calling the PrintReceipt method from Reports class. and pass the Role and basket as parameters. This method will print the receipt for the user.

            foreach (var c in basket) // foreach loop goes throuh each element in the list
            { // beganing of the foreach loop body.
                c.book.Quantity -= c.amount; // update the quantity of the book in the inventory by subtracting the amount bought from the current quantity
                Reports.RecordSale(c.book, c.amount, c.toPay); // call the RecordSale method from Reports class to record the sale of the book. It takes the book, the amount bought, and the total amount paid as parameters.
            }  // end of the foreach loop body.
        } // end of the Purchase method body.
    } // end of the Users class body.

    public class Customers : Users // Inheritance - Customers class inherits from Users class
    { // beganing of the Customers class body.
        public Customers() { Role = "Customer"; } // constructor to set the Role property to "Customer"

        public override decimal CalculateDiscount(decimal total) // override the CalculateDiscount method from Users class to provide no discount for customers, access modifier is public so that it can be accessed from other classes in the bookstore namespace.
        { // beganing of the CalculateDiscount method body.
            return 0m; // return type is decimal, value is 0, as customers do not receive any discount on their purchases.
        } // end of the CalculateDiscount method body.
    } // end of the Customers class body.

    public class Staff : Users // Inheritance - Staff class inherits from Users class
    { // beganing of the Staff class body.
        public Staff() { Role = "Staff"; } // constructor to set the Role property to "Staff"

        public override decimal CalculateDiscount(decimal total) // override the CalculateDiscount method from Users class to provide a 5% discount for staff members, access modifier is public so that it can be accessed from other classes in the bookstore namespace.
        { // beganing of the CalculateDiscount method body.
            return Math.Round(total * 0.05m, 2); // calculate 5% discount and round to 2 decimal places
        } // end of the CalculateDiscount method body.
    } // end of the Staff class body.
} // end of the namespace body.