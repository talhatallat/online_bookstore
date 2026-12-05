using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;

public class Program
{
    static List<Book> bookList = new List<Book>(); //List to store the book objects
    public static void Main(string[] args)
    {

        LoadBooks(); // load books once rather than having to load for each time


        if (bookList.Count == 0)
        {
            Console.WriteLine("No books are loaded. Check the file and restart the program.");
        }
        else
        {
            Console.WriteLine("****************** Online Bookstore System **************\n");
            Console.WriteLine("Please select an option from the following:");
            Console.WriteLine("  1: Search for a book by genre");
            Console.WriteLine("  2: Search for a book by Id");
            Console.WriteLine("  3: na");
            Console.WriteLine("  4: Browse through the catalogue available");
            Console.WriteLine("  5: Quit");

            
            int oP;

            while (true)    //while condition true, loop executes the instructions in the body. body repsented by curly brackets {}.
            {   //beganing of the while loop body.
                Console.Write("\nEnter Your option: "); // .Write() method of class Console from system, displays the text in the console on a single line and the cursor remains on the same line.
                string option = Console.ReadLine(); // .ReadLine() method of class Console from system, asks user to input string data, also the data type assigned to the varible is string and .ReadLine() method reads the user input and moves to the next line.
                // if statement condition met then excutes the instruction present in the body. .TryParse(,) method of class int, converts a string into 32bit (4 byte) integer and handles invalid input by user without program crash. and the out parameter provides the converted integer
                if (int.TryParse(option, out  oP) && (oP >= 1) && (oP <= 5)) // conditions - won't accept user input with null, spaces, text, sepecial characters and allows numbers ranging from 1 and 5.
                {   //beganing of the if body.
                    break; // and breaks operator breaks the loop when user input meets the condition of if statment which is 1-5 integer value.
                }   //end of the if body.
                else   // if conditions are not met, executes the instrcution in the else body.
                {   //beganing of the else body.
                    Console.WriteLine("Invalid input. Enter a number only between 1 and 5.");// .WriteLine() method of class Console from system, displays the text in the console and moves to a new line.
                }   //end of the else body.
            } //end of the while loop body.

            bool keepGoing = true;

            switch (oP)
            {
                case 1:
                    FindByGenre();
                    break;
                case 2:
                    FindById();
                    break;
                case 3:
                    break;
                case 4:
                    Inventory();
                    break;
                case 5:
                    keepGoing = false;
                    break;
                default:
                    Console.WriteLine("Invalid option");
                    break;
            }
        }
    }//end of Main()


    public static void LoadBooks()
    {
        string path = @"C:\Users\talha\OneDrive - Dublin Business School (DBS)\Documents\Introduction to Programming\CA2\bookstore\books.csv";

        try
        {
            using (var reader = new StreamReader(path))
            {
                reader.ReadLine(); // skip the header row

                while (!reader.EndOfStream)
                {
                    var values = reader.ReadLine().Split(',');

                    Book book = new Book(values[0].Trim('"'), values[1], values[2], values[3], values[4], int.Parse(values[5]), decimal.Parse(values[6]));
                    bookList.Add(book); // store the book in the list
                }
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"\nError: the file was not found at {path}");
        }
        catch (DirectoryNotFoundException)
        {
            Console.WriteLine("\nError: the folder in the file path does not exist.");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"\nError: could not read the file. {ex.Message}");
        }
        catch (FormatException)
        {
            Console.WriteLine("\nError: a number in books.csv is not valid (check Quantity and Price).");
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine("\nError: a line in books.csv is missing columns. Each line needs 8 values.");
        }
    }
    

    // Looks through the list and returns the matching book, or null if none match
    public static void FindById() // 
    {
        Console.Write("\nEnter book id: ");
        string id = Console.ReadLine();

        bool found = false;

        foreach (Book b in bookList)
        {
            if (b.Id == id)
            {
                Console.WriteLine("\nBook found with the Book ID {0}: ",b.Id);
                Console.WriteLine(b);
                found = true;
                break; // stop searching once the book is found
            }
        }

        if (!found)
        {
            Console.WriteLine("Book not found");
        }
    }

    public static void FindByGenre()
    {
        //Console.Write("\nEnter genre (Fiction, Drama or Science): ");
        //string genre = Console.ReadLine().Trim();
        string genre;

        while (true)
        { //beganing of the while loop body.
            Console.Write("\nEnter genre (Fiction, Drama or Science): ");
            genre = Console.ReadLine();
            if ((!string.IsNullOrWhiteSpace(genre)) && (genre.All(char.IsLetterOrDigit)) && (genre.Length <= 7) && (genre == "Fiction") || (genre == "Science") || (genre == "Drama")) // won't accept user input with null, spaces, sepecial characters, anything above 6 characters, and other then green, yellow, brown
            { //start of the if body.
                break; // and then exit the validation loop
            } //end of the else body.
            else // if conditions are not met, executes the instrcution in the body. loops again if user input is invalid.
            { //beganing of the else body.
                Console.WriteLine("Invalid input. Genre only choose from Fiction, Drama or Science, max 7 letters accpted only.");
            } //end of the else body.
        }

        bool found = false;

        foreach (Book b in bookList)
        {
            if (b.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(b);
                found = true;
            }
        }

        if (!found)
        {
            Console.WriteLine("No books found in that genre");
        }
    }

    public static void Inventory()
    {
        foreach (Book book in bookList)
        {
            Console.WriteLine(book); // ToString() in the Book class prints the details
        }
    }
}

public class Book
{
    //auto-implemented properties
    public string Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public string Genre { get; set; }
    public string Year { get; set; }
    public int Quantity { get; set; }
    public decimal Price { get; set; }
    

    //parameterised constructor
    public Book(string id, string title, string author, string genre, string year, int quantity, decimal price)
    {
        Id = id;
        Title = title;
        Author = author;
        Genre = genre;
        Year = year;
        Quantity = quantity;
        Price = price;
        
    }

    //ToString() method
    public override string ToString()
    {
        return string.Format("\nBook Id:    {0}\nTitle:      {1}\nAuthor:     {2}\nGenre:      {3}\nYear:       {4}\nQuantity:   {5}\nPrice:      {6}", Id,  Title,  Author,  Genre,  Year,  Quantity,  Price);
    }
}

public class Users
{
    public static void Customer()
    {

    }
}