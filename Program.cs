using System.Drawing;

namespace c_basics_session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question1
            //Add a private string password = "secret"; field to a Book class. Try to print it from Main
            // (outside the class). What happens, and why?

            //Book book = new Book();
            //Console.WriteLine(book.password);

            // error, because the field "password is in accessible in the Main,
            // due to the Access Modifier "private" that make it accessible only in its class

            #endregion

            #region question2
            //Add an internal int copiesInStock = 5; field to Book. Print it from Main. Does it compile?
            // Why ?
            //Book book = new Book();
            // Console.WriteLine(book.copiesInStock);

            // yes it compiles, because the Access Modifier "internal " Make it accessible Over the one "Local" project 

            #endregion

            #region question3
            //Add a public string Title; field to Book. Set it and print it from Main.
            //Book book = new Book();
            //Console.WriteLine(book.Title);
            #endregion

            #region question4
            //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book,
            //assign it Genre.Science, and print it.

            //Book book = new Book();
            //Console.WriteLine(book.genre);

            #endregion

            #region question5
            //Using the Genre enum above, print the underlying int value of
            // Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int
            // 1.Fiction
            //Genre genre = Genre.Fiction;
            //int genreFiction =  (int) genre;
            //Console.WriteLine(genreFiction);
            //Console.WriteLine("--------------------");


            ////2.NonFiction
            //genre = Genre.NonFiction;
            //int genreNonFiction =  (int) genre;
            //Console.WriteLine(genreNonFiction);
            //Console.WriteLine("--------------------");

            ////3.Science
            // genre = Genre.Science;
            //int genreScience =  (int) genre;
            //Console.WriteLine(genreScience);

            #endregion

            #region question6
            //Given int genreNumber = 1;, cast it into a Genre value and print the result.
            //int genreNumber = 1;
            //Genre genreValue = new Genre();
            //genreValue = (Genre) genreNumber;
            //Console.WriteLine(genreValue);
            #endregion

            #region question7
            //Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.

            //Genre genre = Genre.Fiction;
            //string stringGenre = genre.ToString();
            //Console.WriteLine(stringGenre);
            #endregion

            #region question8
            //Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and
            //print the result.

            //string genreText = "Science";
            //Genre genre = (Genre) Enum.Parse(typeof(Genre), genreText);

            //Console.WriteLine(genre);

            #endregion

            #region question9
            //            Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to
            //attempt the conversion. Print "Unknown genre" if it fails.

            //string genreText = "Mystery";
            
            //bool res =  Enum.TryParse(genreText, out Genre genre);

            //if (!res)
            //{
            //    Console.WriteLine("Unknown genre");
            //}


            #endregion



        }
    }
}
