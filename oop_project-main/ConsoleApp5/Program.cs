using Microsoft.VisualBasic.FileIO;
using System;
using System.Reflection;
using System.Threading.Channels;
using static System.Net.WebRequestMethods;
using System.Collections.Generic;  
using System.Linq;
namespace program
{
    abstract class Book
    {
        public string Title, Autor, ISBN;
        public int Year;
        public double Price;
        public Book(string Title, string Autor, string ISBN, int Year, double Price)
        {
            this.Title = Title; this.Autor = Autor; this.ISBN = ISBN; this.Year = Year; this.Price = Price;
        }
        public abstract void deliver(string receiver);
        public abstract void Display();
    }
    class Paper_Book : Book
    {
        public int Quantity;
        public Paper_Book(string Title, string Autor, string ISBN, int Year, int Quantity, double Price) : base(Title, Autor, ISBN, Year, Price)
        { this.Quantity = Quantity; }
        public override void deliver(string address) { if (Quantity > 0) { Quantity--; Console.WriteLine($"sent to address: {address}\n"); } else { Console.WriteLine("Out of stock!\n"); } }
        public override void Display() { Console.WriteLine($"Book type: Paper Book , Book Title: {Title}, Book Author: {Autor}" +
            $", Book Publication date: {Year}, Book quantity: {Quantity}, Book price: {Price}\n"); }
    }
    class EBook : Book
    {
        public EBook(string Title, string Autor, string ISBN, int Year, double Price) : base(Title, Autor, ISBN, Year, Price)
        { }
        public override void deliver(string email) { Console.WriteLine($"sent to Email: {email}\n"); }
        public override void Display()
        {
            Console.WriteLine($"Book type: EBook , Book Title: {Title}, Book Autor: {Autor}" +
           $", Book Publication date: {Year}, Book price: {Price}\n");
        }
    }
    class Demo_Book : Book
    {
        public Demo_Book(string Title, string Autor, string ISBN, int Year, double Price) : base(Title, Autor, ISBN, Year, Price)
        { }
        public override void deliver(string receiver) { Console.WriteLine($"The book is not for sale\n"); }
        public override void Display()
        {
            Console.WriteLine($"Book type: Demo Book , Book Title: {Title}, Book Autor: {Autor}" +
           $", Book Publication date: {Year},  Book price: {Price}\n");
        }
    }
    class Inventory
    {
        private Dictionary<string, Book> inventory = new Dictionary<string, Book>();
        public void Options()
        {
            while (true)
            {
                Console.WriteLine("1-Add a book\n" + "2-Remove outdated books that passed specific number of years\n" +
                    "3-Display books by Publication date\n" + "4-Buy a book\n" + "5-Exit\n");
                Console.WriteLine("Please Enter number of the operation: ");
                if (!int.TryParse(Console.ReadLine(), out int option))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue; 
                }
                if (option == 1) { add(); }
                else if (option == 2) { remove(); }
                else if (option == 3) { display(); }
                else if (option == 4) { buy(); }
                else if (option == 5) { break; }
                else { Console.WriteLine("Invalid option\n"); }
            }

        }
        public void add()
        {
            string Title, Autor, ISBN; int Year; double Price;
            do
            {
                Console.WriteLine("Please Enter the ISBN: ");
                ISBN = Console.ReadLine();
                if (inventory.ContainsKey(ISBN))
                {
                    Console.WriteLine("A book with this ISBN already exists ");
                    continue;
                }
                break;
            } while (true);
            Console.WriteLine("Please Enter the Title: ");
            Title = Console.ReadLine();                             
            Console.WriteLine("Please Enter the Autor: ");
            Autor = Console.ReadLine();
            do {
                Console.WriteLine("Please Enter the Year: ");
                if (!int.TryParse(Console.ReadLine(), out int y))
                {
                    Console.WriteLine("Invalid input. Please enter a number. ");
                    continue;
                }
                Year = y;
                break;
            } while (true);
            do
            {
                Console.WriteLine("Please Enter the Price");
                if (!double.TryParse(Console.ReadLine(), out double p))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }
                Price = p;
                break;
            } while (true);
            
            do
            {
                Console.WriteLine("1-Paper book\n" + "2-EBook\n" + "3-Demo book\n");
                Console.WriteLine("Please Enter number of the type of the book: ");
                if (!int.TryParse(Console.ReadLine(), out int type))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }
               
            if (type ==1)
            {
             int Quantity;
                    do
                    {
                        Console.WriteLine("Please Enter the Quantity");
                        if (!int.TryParse(Console.ReadLine(), out int q))
                        {
                            Console.WriteLine("Invalid input. Please enter a number.");
                            continue;
                        }
                        Quantity = q;
                        break;
                    } while (true);
                Paper_Book book = new Paper_Book(Title, Autor, ISBN, Year, Quantity, Price);
                    inventory[ISBN] = book;
                    Console.WriteLine("Book added.\n");
            }
            else if (type == 2)
            {
                EBook book = new EBook(Title, Autor, ISBN, Year, Price);
                    inventory[ISBN] = book;
                    Console.WriteLine("Book added.\n");
            }
            else if(type==3)
            {
                Demo_Book book = new Demo_Book(Title, Autor, ISBN, Year, Price);
                    inventory[ISBN] = book;
                    Console.WriteLine("Book added.\n");
            }
                else { Console.WriteLine("Invalid type\n"); continue; }
                break;
            } while (true);

        }

        public void remove() {
            int year;
            do
            {
                Console.WriteLine("Please  enter a year: ");
                if (!int.TryParse(Console.ReadLine(), out int y))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }
                year = y;
                break;
            } while (true);

            int removedCount = 0;
            List<string> toRemove = new List<string>();

            foreach (Book book in inventory.Values)
            {
                if (book.Year < year)
                {
                    Console.WriteLine($"Title: {book.Title} Year: {book.Year}\n");
                    toRemove.Add(book.ISBN);
                }
            }

            foreach (string key in toRemove)
            {
                removedCount++;
                inventory.Remove(key);
            }
            Console.WriteLine($"{removedCount} books published before {year} have been removed\n");
        }
        public void display()
        {
            int year ;
            do
            {
                Console.WriteLine("Please  enter a year: ");
                if (!int.TryParse(Console.ReadLine(), out int y))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }
                year = y;
                break;
            } while (true);
            foreach (Book book in inventory.Values)
            {
             if(book.Year==year)
                {
                    book.Display();
                }
            }
        }
        public void buy() {
            double Purchase = 0;
            Console.WriteLine("Please enter the book ISBN");
            string isbn=Console.ReadLine();
            bool found = false;
            if (inventory.TryGetValue(isbn, out Book book))
            {
                found = true;
                string receiver;
                if (book is Paper_Book p) { if (p.Quantity < 0) { Console.WriteLine("Out of the stock!"); return; } Console.WriteLine("Please Enter your address:"); }
                else if (book is EBook) { Console.WriteLine("Please Enter your Email:"); }
                else if (book is Demo_Book) { Console.WriteLine("the book is not for sale."); return; }
                Purchase += book.Price;
                receiver = Console.ReadLine();
                book.deliver(receiver);
            }
            
            if (!found) { Console.WriteLine("The book has not been found.\n"); return; }
            Console.WriteLine($"Total amount: {Purchase}.\n");
        }
    }





    class Project
    {
        static void Main() {
            Inventory test=new Inventory();
            test.Options();
        }
    }
}
