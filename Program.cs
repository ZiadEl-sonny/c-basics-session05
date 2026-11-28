namespace c_basics_session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question1
            //Add a private string password = "secret"; field to a Book class. Try to print it from Main
            // (outside the class). What happens, and why?

            Book book = new Book();
            Console.WriteLine(book.password);

            // error, because the field "password is in accessible in the Main,
            // due to the Access Modifier "private" that make it accessible only in its class

            #endregion

        }
    }
}
