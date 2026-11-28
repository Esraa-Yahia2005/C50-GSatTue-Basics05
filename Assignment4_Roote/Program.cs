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





        }
    }
}
