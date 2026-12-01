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

        Book book = new Book { Title = "Hamlet", Pages = 310 };

        Console.WriteLine(book);

        #endregion

        #region Question 2 ToString()
        Console.WriteLine(book.ToString());
        Console.WriteLine(book.Equals(book));
        Console.WriteLine(book.GetHashCode());
        Console.WriteLine(book.GetType());
        #endregion

        #region Question 3 compile-time error
        //int pages = "464"    error: cannot convert from 'string' to 'int'
        int pages = 464;
        Console.WriteLine(pages);
        #endregion

        #region Question 4 try
        try
        {
            //int result1 = 4/0; // error: division by zero
            //Console.WriteLine(result1);
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Error: Division by zero.");
        }
        finally
        {
            Console.WriteLine("Done");
        }
        #endregion

        #region Question 5 double variable

        double pagesDouble = pages;
        Console.WriteLine(pagesDouble);

        #endregion

        #region Question 6 int using a cast
        double price = 49.99;
        int priceInt = (int)price;
        Console.WriteLine(priceInt);   // 49

        #endregion

        #region Question 7 Convert class
        string pagesText = "464";
        int convertedPages = Convert.ToInt32(pagesText);
        Console.WriteLine(convertedPages);
        Console.WriteLine(convertedPages == book.Pages);
        #endregion

        #region Question 8 int.Parse()

        string yearText = "2023";
        int year = int.Parse(yearText);
        Console.WriteLine(year);

        string badText = "abc";
        if (!int.TryParse(badText, out int result))
        {
            Console.WriteLine("Invalid number");
        }

        #endregion

        #region Question 9 GetType()

        string pagesString = pages.ToString();
        Console.WriteLine(pagesString);
        Console.WriteLine(pagesString.GetType());

        #endregion

        #region Question 10 boxing and unboxing

        int copies = 100;
        object boxedCopies = copies;    
        int unboxedCopies = (int)boxedCopies; 
        Console.WriteLine(boxedCopies);
        Console.WriteLine(unboxedCopies);

        #endregion
    }


}

