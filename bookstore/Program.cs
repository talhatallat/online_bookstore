using bookstore;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;


using bs = bookstore; // alias for the bookstore namespace, so to use bs.Book instead of bookstore.Book

public class Program // class Program is the entry point of the application, it contains the Main method which is the first method that gets called when the program starts.
{// beganing of the class Program body.
    static List<bs.Book> bookList => bs.Inventory.BookList; //List is filled by the list in Inventory class which stores the book objects 
    public static void Main(string[] args) // main
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        bs.Inventory.LoadBooks(); // load books once rather than having to load for each time

        if (bookList.Count == 0)
        { //beganing of the if body.
            Console.WriteLine("No books are loaded. Check the file and restart the program.");
        } //end of the else body.
        else
        {
            Console.WriteLine("****************** Online Bookstore System **************\n");

            bs.Users shopper = null;

            while (shopper == null)
            {
                Console.Write("Are you a customer or staff? (c/s): ");
                string type = (Console.ReadLine() ?? "").Trim().ToLower();

                if (type == "c")
                {
                    shopper = new bs.Customers();
                }
                else if (type == "s")
                {
                    shopper = new bs.Staff();
                }
                else
                {
                    Console.WriteLine("Invalid input. Enter c for customer or s for staff.");
                }
            }

            Console.WriteLine("\nPlease select an option from the following:");
            Console.WriteLine("  1: Search for a book by Genre");
            Console.WriteLine("  2: Search for a book by Id");
            Console.WriteLine("  3: Sales and stock reports");
            Console.WriteLine("  4: Browse through the catalogue available");
            Console.WriteLine("  5: Quit");


            int oP;
            while (true)    //while condition true, loop executes the instructions in the body. body repsented by curly brackets {}.
            {   //beganing of the while loop body.
                Console.Write("\nEnter Your option: "); // .Write() method of class Console from system, displays the text in the console on a single line and the cursor remains on the same line.
                string option = Console.ReadLine(); // .ReadLine() method of class Console from system, asks user to input string data, also the data type assigned to the varible is string and .ReadLine() method reads the user input and moves to the next line.
                                                    // if statement condition met then excutes the instruction present in the body. .TryParse(,) method of class int, converts a string into 32bit (4 byte) integer and handles invalid input by user without program crash. and the out parameter provides the converted integer
                if (int.TryParse(option, out oP) && (oP >= 1) && (oP <= 5)) // conditions - won't accept user input with null, spaces, text, sepecial characters and allows numbers ranging from 1 and 5.
                {   //beganing of the if body.
                    break; // and breaks operator breaks the loop when user input meets the condition of if statment which is 1-5 integer value.
                }   //end of the if body.
                else   // if conditions are not met, executes the instrcution in the else body.
                {   //beganing of the else body.
                    Console.WriteLine("Invalid input. Enter a number only between 1 and 5.");// .WriteLine() method of class Console from system, displays the text in the console and moves to a new line.
                }   //end of the else body.
            } //end of the while loop body.

            //bool keepGoing = true;

            switch (oP)
            {
                case 1:
                    bs.Inventory.FindByGenre();
                    shopper.Purchase();
                    bs.Reports.ShowSummary();
                    break;
                case 2:
                    bs.Inventory.BrowseCatalogue();
                    shopper.Purchase();
                    bs.Reports.ShowSummary();
                    break;
                case 3:
                    bs.Reports.ShowSummary();
                    break;
                case 4:
                    bs.Inventory.BrowseCatalogue();
                    shopper.Purchase();
                    bs.Reports.ShowSummary();
                    break;
                case 5:
                    break;
                default:
                    Console.WriteLine("Invalid option");
                    break;
            }// end of the switch body.
        }// end of the else body.
    }//end of Main()
} // end of class Program