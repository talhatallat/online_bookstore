using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bookstore
{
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
            return string.Format("{0,-6}{1,-32}{2,-22}{3,-10}{4,-6}{5,5}{6,10}",
                Id, Shorten(Title, 30), Shorten(Author, 20), Genre, Year, Quantity, Price.ToString("0.00"));
        }

        public static string TableHeader()
        {
            return string.Format("{0,-6}{1,-32}{2,-22}{3,-10}{4,-6}{5,5}{6,10}",
                "ID", "Title", "Author", "Genre", "Year", "Qty", "Price")
                + "\n" + new string('-', 91);
        }

        private static string Shorten(string text, int max)
        {
            return text.Length <= max ? text : text.Substring(0, max - 2) + "..";
        }
    }
}
