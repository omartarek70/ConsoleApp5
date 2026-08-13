using System;

namespace ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Q1();
            Q2();
            Q3();
            Q4();
            Q5();
            Q6();
            Q7();
            Q8();
            Q9();
        }

        #region Q1 - Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why?
        static void Q1()
        {
            Console.WriteLine("---- Q1 ----");
            Book book = new Book();

           

            Console.WriteLine("Cannot access book.password directly from Main (private) — " +
                               "compile-time error CS0122.");
            Console.WriteLine("Proof it exists (read from inside the class instead): " +
                               book.GetPasswordFromInsideClass());
        }
        #endregion

        #region Q2 - Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile? Why?
        static void Q2()
        {
            Console.WriteLine("---- Q2 ----");
            Book book = new Book();

        
            Console.WriteLine(book.copiesInStock);
        }
        #endregion

        #region Q3 - Add a public string Title; field to Book. Set it and print it from Main.
        static void Q3()
        {
            Console.WriteLine("---- Q3 ----");
            Book book = new Book();
            book.Title = "Clean Code";
            Console.WriteLine(book.Title);
        }
        #endregion

        #region Q4 - Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book, assign it Genre.Science, and print it.
        static void Q4()
        {
            Console.WriteLine("---- Q4 ----");
            Book book = new Book();
            book.Genre = Genre.Science;
            Console.WriteLine(book.Genre); 
        }
        #endregion

        #region Q5 - Print the underlying int value of Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.
        static void Q5()
        {
            Console.WriteLine("---- Q5 ----");
            Console.WriteLine((int)Genre.Fiction);    
            Console.WriteLine((int)Genre.NonFiction); 
            Console.WriteLine((int)Genre.Science);    
        }
        #endregion

        #region Q6 - Given int genreNumber = 1;, cast it into a Genre value and print the result.
        static void Q6()
        {
            Console.WriteLine("---- Q6 ----");
            int genreNumber = 1;
            Genre genre = (Genre)genreNumber;
            Console.WriteLine(genre); 
        }
        #endregion

        #region Q7 - Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.
        static void Q7()
        {
            Console.WriteLine("---- Q7 ----");
            Genre genre = Genre.Fiction;
            string genreText = genre.ToString();
            Console.WriteLine(genreText); 
        }
        #endregion

        #region Q8 - Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and print the result.
        static void Q8()
        {
            Console.WriteLine("---- Q8 ----");
            string genreText = "Science";
            Genre genre = (Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(genre); 
        }
        #endregion

        #region Q9 - Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to attempt the conversion. Print "Unknown genre" if it fails.
        static void Q9()
        {
            Console.WriteLine("---- Q9 ----");
            string genreText = "Mystery";

            if (Enum.TryParse<Genre>(genreText, out Genre genre))
            {
                Console.WriteLine(genre);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }
        }
        #endregion
    }
}
