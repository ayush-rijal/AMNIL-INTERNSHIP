
using System;

/// <summary>
/// This is Book class which contains Title,Author,ISBN,Year and Genre
/// </summary>
class Book
{
    //public AutoImplemented properties
    public string? Title { get; set; }
    public string? Author { get; set; }

    public int ISBN { get; set; }
    public int Year { get; set; }
    public string? Genre { get; set; }

    //private field and properties
    private bool borrowed;

    public bool Borrowed
    {
        set
        {
            this.borrowed = value;

        }
        get
        {
            return this.borrowed;
        }
    }
    
    //Constructor
    public Book(string Title, string Author, int ISBN, int YEAR,string Genre)
    {
        this.Title = Title;
        this.Author = Author;
        this.ISBN = ISBN;
        this.Year = YEAR;
        this.Genre = Genre;

    }

  

    public void Borrow()
    {
        if (borrowed)
        {
            Console.WriteLine($"{Title} is already borrowed");
        }
        else
        {
            borrowed = true;
            Console.WriteLine($"{Title} is borrowed successfully");

        }
        
    }

    public void GetInfo()
    {
        Console.WriteLine($"Book : {Title}\nAuthor :{Author}\nISBN:{ISBN}\nYear:{Year}\nGenre:{Genre} ");
    }

    public void Return()
    {
        if (borrowed == false)
        {
            Console.WriteLine("Return is not possible as you have not borrowed yet all");
        }
        else
        {
            Console.WriteLine($"{Title} is returned successfully");
            borrowed = false;

        }

    }
}
/// <summary>
/// Program class which contains Main method and ReadBorrow method.
/// </summary>
/// 
class Program
{
    static void Main()
    {

        Book book = new Book("The Art of War", "SunZu", 123235456,1660, "war");
        book.GetInfo();

        do
        {
        ReadBorrow("\n Do you want to borrow  the book (yes/no/exit)\n", out string? response);     
        if (response?.ToUpper() == "YES")
        {
        book.Borrow();
            
        }
        else if(response?.ToUpper() == "NO")
        {
            Console.WriteLine("You did not borrow the book");
        }

         else
            {
                break;
            }
           
         book.Return();

        } while (true);
       
    }
    static void ReadBorrow(string message, out string? response) {
        {
            Console.WriteLine(message);
            
            do
            {
                response = Console.ReadLine();

            } while (string.IsNullOrWhiteSpace(response));
            
        } }

}


