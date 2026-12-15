using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace bookstore // namespace bookstore contains all the classes related to the bookstore application
{ // beganing of the namespace body.
    public class Inventory // class Inventory has access modifier public, so that it can be accessed from other classes in the bookstore namespace. It contains methods to load books from a CSV file, find books by id or genre, and browse the catalogue of books available in the bookstore.
    { // beganing of the Inventory class body.

        public static List<Book> BookList = new List<Book>(); // List to store the book objects, modified to be static so that it can be accessed without creating an instance of the Inventory class.

        public static void LoadBooks() // method to load books from a CSV file into the BookList
        { // beganing of the LoadBooks method body.
            string path = @"C:\Users\D18124645\OneDrive - Dublin Business School (DBS)\Documents\Introduction to Programming\CA2\bookstore\books.csv"; // path to the CSV file containing the book data

            try // beganing of the try block to handle exceptions that may occur while reading the file.
            { // beganing of the try block body.
                using (var reader = new StreamReader(path)) // using statement to ensure that the StreamReader is disposed of properly after use, StreamReader is used to read the contents of the CSV file line by line.
                { // beganing of the using statement body.
                    reader.ReadLine(); // read the first line of the CSV file (header) and discard it, as it contains column names and not actual book data.

                    while (!reader.EndOfStream) // while loop to read each line of the CSV file until the end of the file is reached.
                    { // beganing of the while loop body.
                        var values = reader.ReadLine().Split(','); // read the next line of the CSV file, split it by commas, and store the resulting values in an array called values. Each value corresponds to a property of the Book class (Id, Title, Author, Genre, Year, Quantity, Price).
                        // create a new Book object using the values from the CSV file, trimming any extra quotes from the Id value, and parsing the Quantity and Price values to their respective data types (int and decimal).
                        Book book = new Book(values[0].Trim('"'), values[1], values[2], values[3], values[4], int.Parse(values[5]), decimal.Parse(values[6]));
                        BookList.Add(book); // store the book in the list
                    } // end of the while loop body.
                } // end of the using statement body.
            } // end of the try block body.
            catch (FileNotFoundException) // catch block to handle the case where the CSV file is not found at the specified path
            { // beganing of the catch block body.
                Console.WriteLine($"\nError: the file was not found at {path}"); // print out the error message on the console and the path to the file
            } // end of the catch block body.
            catch (DirectoryNotFoundException) // catch block to handle the case where the directory in the file path does not exist
            { // beganing of the catch block body.
                Console.WriteLine("\nError: the folder in the file path does not exist."); // print out the error message on the console
            }// end of the catch block body.
            catch (IOException ex) // catch block to handle other I/O exceptions that may occur while reading the file
            { // beganing of the catch block body.
                Console.WriteLine($"\nError: could not read the file. {ex.Message}"); // print out the error message on the console and the exception message
            } // end of the catch block body.
            catch (FormatException) // catch block to handle the case where a number in the CSV file is not valid (e.g., Quantity or Price cannot be parsed to int or decimal)
            { // beganing of the catch block body.
                Console.WriteLine("\nError: a number in books.csv is not valid (check Quantity and Price).");
            } // end of the catch block body.
            catch (IndexOutOfRangeException) // catch block to handle the case where a line in the CSV file does not have enough values (e.g., missing columns)
            { // beganing of the catch block body.
                Console.WriteLine("\nError: a line in books.csv is missing columns. Each line needs 8 values.");
            } // end of the catch block body.
            catch (Exception ex) // catch block to handle any other exceptions that may occur while reading the file
            { // beganing of the catch block body.
                Console.WriteLine($"\nError: an unexpected error occurred. {ex.Message}"); // print out the error message on the console and the exception message
            } // end of the catch block body.
        } // end of the LoadBooks method body.

        public static void FindById() // Looks through the list and returns the matching book, or null if none match
        { // beganing of the FindById method body. 
            Console.Write("\nEnter book id: "); // print out the text on the console
            string id = Console.ReadLine(); // read the user input from the console and assign it to the variable id

            bool found = false; // beganing of the boolean variable found, which is used to check if the book is found or not.

            foreach (Book b in BookList) // iterate through each book in the list
            { // beganing of the foreach loop body.
                if (b.Id == id) // if the book id matches the user input, executes the instruction in the body.
                { //beganing of the if body.
                    Console.WriteLine("\nBook found by Book ID {0}: ", b.Id); // print out the text on the console and the book id in Book object b
                    Console.WriteLine(b); // ToString() in the Book class prints the details of the book
                    found = true; // set found to true if the book is found
                    break; // stop searching once the book is found
                } // end of the if body.
            } // end of the foreach loop body.

            if (!found) // if the book is not found, executes the instruction in the body.
            { // beganing of the if body.
                Console.WriteLine("Book not found"); // print out the text on the console
            } // end of the if body.
        } // end of the FindById method body.

        public static void FindByGenre() // method to find books by genre
        { // beganing of the FindByGenre method body.
            string genre; // global variable to store the user input for genre

            while (true) // while loop to validate the user input for genre
            { //beganing of the while loop body.
                Console.Write("\nEnter genre (Fiction, Drama or Science): "); // print out the text on the console
                genre = Console.ReadLine(); // read the user input from the console and assign it to the variable genre
                if ((!string.IsNullOrWhiteSpace(genre)) && (genre.All(char.IsLetterOrDigit)) && (genre.Length <= 7) && (genre == "Fiction" || genre == "fiction") || (genre == "Science" || genre == "science") || (genre == "Drama" || genre == "drama")) // won't accept user input with null, spaces, sepecial characters, anything above 6 characters, and other then green, yellow, brown
                { //start of the if body.
                    break; // and then exit the validation loop
                } //end of the else body.
                else // if conditions are not met, executes the instrcution in the body. loops again if user input is invalid.
                { //beganing of the else body.
                    Console.WriteLine("Invalid input. Genre only choose from Fiction, Drama or Science, max 7 letters accpted only.");
                } //end of the else body.
            } // end of the while loop body.

            bool found = false; // beganing of the boolean variable called found, used to check if the book is found or not.

            foreach (Book b in BookList) // iterate through each book in the list 
            { //beganing of the foreach loop body. 
                if (b.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase)) // if the book genre matches the user input, ignoring case, executes the instruction in the body.
                { // beganing of the if body.
                    if (!found) // if the book is found, executes the instruction in the body.
                    { // beganing of the if body.
                        Console.WriteLine(); // print out a new line on the console
                        Console.WriteLine(Book.TableHeader()); // print out the table header for displaying books on the console, which is defined in the Book class
                    } // end of the if body.
                    Console.WriteLine(b); // ToString() in the Book class prints the details of the book
                    found = true; // set found to true if the book is found
                } // end of the if body.
            } // end of the foreach loop body.

            if (!found) // if the book is not found, executes the instruction in the body.
            { // beganing of the if body.
                Console.WriteLine("No books found in that genre"); // print out the text on the console
            } // end of the if body.
        } // end of the FindByGenre method body.

        public static void BrowseCatalogue() // method to display the catalogue of books available in the bookstore
        { // beganing of the BrowseCatalogue method body.
            Console.WriteLine(); // print out a new line on the console
            Console.WriteLine(Book.TableHeader()); // print out the table header for displaying books on the console, which is defined in the Book class

            foreach (Book book in BookList) // iterate through each book in the list, by using the foreach loop, which is used to iterate through a collection of items, in this case, the BookList. The loop variable book represents each individual book object in the list.
            { // beganing of the foreach loop body.
                Console.WriteLine(book); // ToString() in the Book class prints the details
            } // end of the foreach loop body.
        } // end of the BrowseCatalogue method body.
    } // end of the Inventory class body.
} // end of the namespace bookstore body.
