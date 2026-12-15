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
        Console.OutputEncoding = System.Text.Encoding.UTF8; // set the output encoding of the console to UTF-8, so that it can display special characters such as the Euro symbol (€) correctly.

        bs.Inventory.LoadBooks(); // load books once rather than having to load for each time

        if (bookList.Count == 0) // if the bookList is empty, print a message to the console indicating that no books are loaded and suggest checking the file and restarting the program.
        { //beganing of the if body.
            Console.WriteLine("No books are loaded. Check the file and restart the program."); // displays the text in the console and moves to a new line.
        } //end of the else body.
        else
        { // beganing of the else body.
            Console.WriteLine("****************** Online Bookstore System **************\n");

            bs.Users shopper = null; // declare a variable of type Users (the abstract base class) to hold the current user (either a Customer or Staff). It is initialized to null, meaning no user is logged in yet. The actual object will be created based on the user's input (customer or staff).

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


            int oP; // declare an integer variable oP to hold the user's option selection. It will be assigned a value based on the user's input (1-5) and used in the switch statement to determine which action to perform.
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

            switch (oP) // switch statement to handle the user's option selection. It evaluates the value of oP and executes the corresponding case block based on the user's choice.
            { // beganing of the switch body.
                case 1: // if the user selects option 1, execute the following instructions in the case 1 body.
                    bs.Inventory.FindByGenre(); // call the FindByGenre method from Inventory class to find a book by genre
                    shopper.Purchase(); // call the Purchase method from the current user (either Customer or Staff) to handle the purchase process
                    bs.Reports.ShowSummary(); // call the ShowSummary method from Reports class to display a summary of sales and stock information
                    break; // break statement to exit the switch statement after executing the case 1 block
                case 2: // if the user selects option 2, execute the following instructions in the case 2 body.
                    bs.Inventory.BrowseCatalogue(); // call the BrowseCatalogue method from Inventory class to browse through the catalogue of books
                    shopper.Purchase(); // call the Purchase method from the current user (either Customer or Staff) to handle the purchase process
                    bs.Reports.ShowSummary(); // call the ShowSummary method from Reports class to display a summary of sales and stock information
                    break; // break statement to exit the switch statement after executing the case 2 block
                case 3: // if the user selects option 3, execute the following instructions in the case 3 body.
                    bs.Reports.ShowSummary(); // call the ShowSummary method from Reports class to display a summary of sales and stock information
                    break; // break statement to exit the switch statement after executing the case 3 block
                case 4: // if the user selects option 4, execute the following instructions in the case 4 body.
                    bs.Inventory.BrowseCatalogue(); // call the BrowseCatalogue method from Inventory class to browse through the catalogue of books
                    shopper.Purchase(); // call the Purchase method from the current user (either Customer or Staff) to handle the purchase process
                    bs.Reports.ShowSummary(); // call the ShowSummary method from Reports class to display a summary of sales and stock information
                    break; // break statement to exit the switch statement after executing the case 4 block
                case 5: // if the user selects option 5, execute the following instructions in the case 5 body.
                    Console.WriteLine("Thank you for using the Online Bookstore System. Goodbye!"); // print a thank you message to the console
                    break; // break statement to exit the switch statement after executing the case 5 block
                default: // if the user selects an invalid option (not 1-5), execute the following instructions in the default case body.
                    Console.WriteLine("Invalid option"); // print an error message to the console indicating that the selected option is invalid
                    break; // break statement to exit the switch statement after executing the default case block
            }// end of the switch body.
        }// end of the else body.
    }//end of Main()
} // end of class Program