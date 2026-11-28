using Microsoft.VisualBasic;
using System.Drawing;

namespace Assignment4_Roote
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question1
            //Add a private string password = "secret"; field to a Book class. Try to print it from Main
            //(outside the class). What happens, and why?
            Book book = new Book();
            //Console.WriteLine(book.Password);  //This will give an error because the password field is private and cannot be accessed outside the Book class.
            #endregion


            #region Question2
            //Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile? 
            // Why ?

            Console.WriteLine(book.copiesInStock);

            #endregion

            #region Question3
            //Add a public string Title; field to Book. Set it and print it from Main

            Console.WriteLine(book.Title);
            #endregion

            #region Question4
            //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book, 
            //assign it Genre.Science, and print it.

            book.BookGenre = Genre.Science;

            Console.WriteLine(book.BookGenre);

            #endregion


            #region Question5
            //Using the Genre enum above, print the underlying int value of 
            //Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.

            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);


            #endregion



            #region Question6
            //Given int genreNumber = 1;, cast it into a Genre value and print the result.

            int genreNumber = 1;
            Genre genre = (Genre)genreNumber;
            Console.WriteLine(genre);

            #endregion

            #region Question7
            //Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.

            Genre genre2 = Genre.Fiction;
            string result = genre2.ToString();
            Console.WriteLine(result);

            #endregion


            #region Question8
            //Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and 
            //print the result.

            string genreText = "Science";
            Genre genre3 = (Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(genre3);

            #endregion


            #region Question9
            //Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to 
            //attempt the conversion.Print "Unknown genre" if it fails.

            string genreText2 = "Mystery";
            if (Enum.TryParse(genreText2, out Genre genre4))
            {
                Console.WriteLine(genre4);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }

            #endregion

        }
    }
}
