using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace bookstore
{
    public class Inventory
    {
        public static List<Book> BookList = new List<Book>();

        public static void LoadBooks()
        {
            string path = @"C:\Users\D18124645\OneDrive - Dublin Business School (DBS)\Documents\Introduction to Programming\CA2\bookstore\books.csv";

            try
            {
                using (var reader = new StreamReader(path))
                {
                    reader.ReadLine(); // skip the header row

                    while (!reader.EndOfStream)
                    {
                        var values = reader.ReadLine().Split(',');

                        Book book = new Book(values[0].Trim('"'), values[1], values[2], values[3], values[4], int.Parse(values[5]), decimal.Parse(values[6]));
                        BookList.Add(book); // store the book in the list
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

        public static void FindById() // Looks through the list and returns the matching book, or null if none match
        {
            Console.Write("\nEnter book id: ");
            string id = Console.ReadLine();

            bool found = false;

            foreach (Book b in BookList)
            {
                if (b.Id == id)
                {
                    Console.WriteLine("\nBook found by Book ID {0}: ", b.Id);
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
                if ((!string.IsNullOrWhiteSpace(genre)) && (genre.All(char.IsLetterOrDigit)) && (genre.Length <= 7) && (genre == "Fiction" || genre == "fiction") || (genre == "Science" || genre == "science") || (genre == "Drama" || genre == "drama")) // won't accept user input with null, spaces, sepecial characters, anything above 6 characters, and other then green, yellow, brown
                { //start of the if body.
                    break; // and then exit the validation loop
                } //end of the else body.
                else // if conditions are not met, executes the instrcution in the body. loops again if user input is invalid.
                { //beganing of the else body.
                    Console.WriteLine("Invalid input. Genre only choose from Fiction, Drama or Science, max 7 letters accpted only.");
                } //end of the else body.
            }

            bool found = false;

            foreach (Book b in BookList)
            {
                if (b.Genre.Equals(genre, StringComparison.OrdinalIgnoreCase))
                {
                    if (!found)
                    {
                        Console.WriteLine();
                        Console.WriteLine(Book.TableHeader());
                    }
                    Console.WriteLine(b);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("No books found in that genre");
            }
        }

        public static void BrowseCatalogue()
        {
            Console.WriteLine();
            Console.WriteLine(Book.TableHeader());

            foreach (Book book in BookList)
            {
                Console.WriteLine(book); // ToString() in the Book class prints the details
            }
        }
    }
}
