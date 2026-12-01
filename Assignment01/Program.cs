using System;

//object obj = new Book { Title = "Hamlet", Pages = 310 };
//Console.WriteLine(obj);

public class Book
{
    public string Title { get; set; }
    public int Pages { get; set; }
    public override string ToString()
    {
        return $"{Title} ({Pages} pages)";
    }

}

class B1
{
    static void Main()
    {
        #region Question 1 Book class
        // Create a Book class with a Title (string) and Pages (int). Create a Book object and store it in a variable of type object. Print it.

        Book book = new Book { Title = "Hamlet", Pages = 310 };

        Console.WriteLine(book);

        #endregion

        //#region Question 2 ToString()
        //// Using the Book class above, print the result of calling ToString(), Equals() (compare book with itself), GetHashCode(), and GetType() on book.

        //Console.WriteLine(book.ToString());
        //Console.WriteLine(book.Equals(book));
        //Console.WriteLine(book.GetHashCode());
        //Console.WriteLine(book.GetType());
        //#endregion

        //#region Question 3 compile-time error
        //// Look at the line below. Is it a compile-time error, a runtime error, or a logical error? Fix it.

        ////int pages = "464"    error: cannot convert from 'string' to 'int'
        //int pages = 464;
        //Console.WriteLine(pages);
        //#endregion

        //#region Question 4 try
        //// Write code that divides 10 by 0 inside a try block, catches the exception, prints "Cannot divide by zero", and then prints "Done" in a finally block.

        //try
        //{
        //    //int result1 = 4/0; // error: division by zero
        //    //Console.WriteLine(result1);
        //}
        //catch (DivideByZeroException)
        //{
        //    Console.WriteLine("Error: Division by zero.");
        //}
        //finally
        //{
        //    Console.WriteLine("Done");
        //}
        //#endregion

        //#region Question 5 double variable
        //// Declare an int pages = 300; then store it in a double variable without using a cast


        //double pagesDouble = pages;
        //Console.WriteLine(pagesDouble);

        //#endregion

        //#region Question 6 int using a cast
        //// Declare a double price = 49.99; then convert it into an int using a cast.

        //double price = 49.99;
        //int priceInt = (int)price;
        //Console.WriteLine(priceInt);   // 49

        //#endregion

        //#region Question 7 Convert class
        //// Given string pagesText = "464";, convert it into an int using the Convert class.

        //string pagesText = "464";
        //int convertedPages = Convert.ToInt32(pagesText);
        //Console.WriteLine(convertedPages);
        //Console.WriteLine(convertedPages == book.Pages);
        //#endregion

        //#region Question 8 int.Parse()
        //// Given string yearText = "2023";, convert it using int.Parse(). Then given string badText = "abc";, use int.TryParse() to safely try converting it, and print "Invalid number" if it fails.

        //string yearText = "2023";
        //int year = int.Parse(yearText);
        //Console.WriteLine(year);

        //string badText = "abc";
        //if (!int.TryParse(badText, out int result))
        //{
        //    Console.WriteLine("Invalid number");
        //}

        //#endregion

        //#region Question 9 GetType()
        //// Given int pages = 464;, convert it into a string using ToString() and print its type using GetType() to prove it's now a string.

        //string pagesString = pages.ToString();
        //Console.WriteLine(pagesString);
        //Console.WriteLine(pagesString.GetType());

        //#endregion

        //#region Question 10 boxing and unboxing
        //// Declare int copies = 100;. Box it into an object variable, then unbox it back into a new int variable, and print both.

        //int copies = 100;
        //object boxedCopies = copies;    
        //int unboxedCopies = (int)boxedCopies; 
        //Console.WriteLine(boxedCopies);
        //Console.WriteLine(unboxedCopies);

        //#endregion
    }


}

