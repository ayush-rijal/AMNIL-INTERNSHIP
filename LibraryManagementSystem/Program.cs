//Build a "Library Management System" with OOP principles: 
//o Classes: Book, Member, Library, Transaction 
//o Features: Add / remove books, member registration, book lending 
//o Use inheritance, interfaces, and collections 
//o Include proper exception handling and validation 
//o Demonstrate polymorphism with different member types



using System;
using System.Collections.Generic;

namespace LibraryManagementSystem
{
    /// <summary>
    /// LibraryProgram internal class that contains class Book,Member,transaction
    /// </summary>
    internal class LibraryProgram
    {
        /// <summary>
        /// Book class containing respective fields and borrow and return methods
        /// </summary>
        class Book
        {
            public int BookID { get; set; }
            public string Title { get; set; }
            public string Author { get; set; }
            public bool IsBorrowed { get; set; }

            public Book(int bookID, string title, string author)
            {
                BookID = bookID;
                Title = title;
                Author = author;
                IsBorrowed = false; // initially available
            }

            public void Borrow()
            {
                if (IsBorrowed)
                {
                    throw new InvalidOperationException($"Book '{Title}' is already issued.");
                }
                IsBorrowed = true;
            }

            public void Return()
            {
                if (!IsBorrowed)
                {
                    throw new InvalidOperationException($"Book '{Title}' was not issued.\n");
                }
                IsBorrowed = false;
            }
        }

        /// <summary>
        /// Abstract class named memeber that has 3 derived class student,faculty and guest
        /// </summary>
        abstract class Member
        {
            public int MemberID { get; set; }
            public string Name { get; set; }

            // keeps track of borrowed books
            public List<Book> BorrowedBooks { get; private set; } = new List<Book>();

            //readonly abstract property it must be overridden in derived classes.
            public abstract int MaxBooksAllowed { get; }
            public abstract decimal FinePerDay { get; }

            ///parameterized constructor
            public Member(int memberID, string name)
            {
                MemberID = memberID;
                Name = name;
            }

            //Function with borrowbook logic
            public void BorrowBook(Book book)
            {
                if (BorrowedBooks.Count >= MaxBooksAllowed)
                {
                    throw new InvalidOperationException($"{Name} has reached the borrowing limit of {MaxBooksAllowed} books.\n");
                }

                if (book.IsBorrowed)
                {
                    throw new InvalidOperationException($"Book '{book.Title}' is already issued to someone else.\n");
                }

                book.Borrow();
                BorrowedBooks.Add(book);
                Console.WriteLine($"{Name} borrowed '{book.Title}'.");
            }

            //Method with return book logic
            public void ReturnBook(Book book, int daysLate)
            {
                if (!BorrowedBooks.Contains(book))
                {
                    throw new InvalidOperationException($"{Name} cannot return '{book.Title}' because it wasn’t borrowed.\n");
                }

                book.Return();
                BorrowedBooks.Remove(book);

                decimal fine = CalculateFine(daysLate);
                if (fine > 0)
                {
                    Console.WriteLine($"{Name} returned '{book.Title}' late. Fine: Rs. {fine}\n");
                }
                else
                {
                    Console.WriteLine($"{Name} returned '{book.Title}' on time. No fine.\n");
                }
            }

            // Polymorphic method that has fine calculation implmentatiion  to be overriden by members
            public virtual decimal CalculateFine(int daysLate)
            {
                if (daysLate <= 0)
                    return 0;
                return daysLate * FinePerDay;
            }
        }

        // Student Member - can borrow up to 3 books, fine = Rs. 10/day
        class StudentMember : Member
        {
            public override int MaxBooksAllowed => 3;
            public override decimal FinePerDay => 10;

            public StudentMember(int id, string name) : base(id, name) { }

            // Optional: can override CalculateFine if you want different logic
            public override decimal CalculateFine(int daysLate)
            {
                return base.CalculateFine(daysLate); // same as parent for now
            }
        }

        // Faculty Member - can borrow up to 10 books, fine = Rs. 5/day
        class FacultyMember : Member
        {
            public override int MaxBooksAllowed => 10;
            public override decimal FinePerDay => 5;

            public FacultyMember(int id, string name) : base(id, name) { }

            public override decimal CalculateFine(int daysLate)
            {
                // maybe faculty gets 2 days grace period
                if (daysLate <= 2)
                    return 0;
                return (daysLate - 2) * FinePerDay;
            }
        }

        // Guest Member - can borrow only 1 book, fine = Rs. 20/day
        class GuestMember : Member
        {
            public override int MaxBooksAllowed => 1;
            public override decimal FinePerDay => 20;

            public GuestMember(int id, string name) : base(id, name) { }
        }

        /// <summary>
        /// transaction class that shows the transaction details 
        /// </summary>
        class Transaction
        {
            public int TransactionID { get; set; }
            public int MemberID { get; set; }
            public int BookID { get; set; }
            public string Action { get; set; } // "Borrowed" or "Returned" status
            public DateTime Date { get; set; }


            public Transaction(int id, int memberId, int bookId, string action)
            {
                TransactionID = id;
                MemberID = memberId;
                BookID = bookId;
                Action = action;
                Date = DateTime.Now;
            }
        }

        /// <summary>
        /// Library class that contains list of book,memeber and transaction
        /// it also contains method like addBook,removebook,registermemeber,lendbook,returnbook
        /// </summary>
        class Library
        {
            public List<Book> Books = new List<Book>();
            public List<Member> Members = new List<Member>();

            //add transaction list
            public List<Transaction> Transactions = new List<Transaction>();
            private int transactionCounter = 1;


            // Add book

            public void AddBook(Book book)
            {
                Books.Add(book);
                Console.WriteLine($"Book '{book.Title}' added.");
            }

            // Register member
            public void RegisterMember(Member member)
            {
                Members.Add(member);
                Console.WriteLine($"{member.Name} registered.");
            }

            // Borrow book
            public void LendBook(Member member, Book book)
            {
                try
                {
                    member.BorrowBook(book);
                    Transactions.Add(new Transaction(transactionCounter++, member.MemberID, book.BookID, "Borrowed")); // record transaction


                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            // Return book
            public void ReturnBook(Member member, Book book, int daysLate)
            {
                try
                {
                    member.ReturnBook(book, daysLate);
                    Transactions.Add(new Transaction(transactionCounter++, member.MemberID, book.BookID, "Returned")); // record transaction
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }

            /// <summary>
            /// Method that show all the transaction including transaction id,member id and book id and corresponding date of transaction
            /// </summary>
            public void ShowAllTransactions()
            {
                Console.WriteLine("\n=== Transactions ===");
                foreach (var t in Transactions)
                {
                    Console.WriteLine($"Transaction {t.TransactionID}: Member {t.MemberID}, Book {t.BookID}, {t.Action}, Date: {t.Date}");
                }
            }
        }

        /// <summary>
        /// Main method to invoke the library objects and call the necessary add,remove,lend and return book and reister members and invoke corresponding functions.
        /// </summary>
        /// <param name="args"></param>
        static void Main(string[] args)
        {
            Library library = new Library();



            ///Add the list of books
            Console.WriteLine("=== Add Books ===");
            int numBooks;
            Console.Write("How many books to add? ");
            while (!int.TryParse(Console.ReadLine(), out numBooks) || numBooks < 0)
            {
                Console.Write("Invalid number. Enter again: ");
            }

            for (int i = 0; i < numBooks; i++)
            {
                Console.WriteLine($"\nBook Details:");

                int id;
                Console.Write("Book ID: ");
                while (!int.TryParse(Console.ReadLine(), out id) || id <= 0)
                {
                    Console.Write("Invalid ID. Enter again: ");
                }

                Console.Write("Title: ");
                string title = Console.ReadLine() ?? "";

                Console.Write("Author: ");
                string author = Console.ReadLine() ?? "";

                library.AddBook(new Book(id, title, author));
            }



            ///Register the memebers according to the memeber type(student/faculty/guest)
            Console.WriteLine("\n=== Register Members ===");
            int numMembers;
            Console.Write("How many members to register? ");
            while (!int.TryParse(Console.ReadLine(), out numMembers) || numMembers < 0)
            {
                Console.Write("Invalid number. Enter again: ");
            }

            for (int i = 0; i < numMembers; i++)
            {
                Console.WriteLine($"\nMember {i + 1}:");
                Console.Write("Name: ");
                string name = Console.ReadLine() ?? "";

                Console.Write("Member Type (Student/Faculty/Guest): ");
                string type = (Console.ReadLine() ?? "student").ToLower();

                Member member;
                switch (type)
                {
                    case "faculty":
                        member = new FacultyMember(i + 1, name);
                        break;
                    case "guest":
                        member = new GuestMember(i + 1, name);
                        break;
                    default:
                        member = new StudentMember(i + 1, name);
                        break;
                }

                library.RegisterMember(member);
            }

            ///Memebers who will borrow the books  and pass detail to lendbook function
            Console.WriteLine("\n=== Borrow Books ===");
            foreach (var member in library.Members)
            {
                Console.WriteLine($"\nBorrowing for {member.Name} (ID: {member.MemberID}):");
                int bookId;
                Console.Write("Enter Book ID to borrow (0 to skip): ");
                while (!int.TryParse(Console.ReadLine(), out bookId) || bookId < 0)
                {
                    Console.Write("Invalid input. Enter again: ");
                }

                if (bookId != 0)
                {
                    Book? book = library.Books.Find(b => b.BookID == bookId);
                    if (book != null)
                    {
                        library.LendBook(member, book);
                    }
                    else
                    {
                        Console.WriteLine("Book not found.");
                    }
                }
            }

            //return books logic and passes the details to return book method
            Console.WriteLine("\n=== Return Books ===");
            foreach (var member in library.Members)
            {
                foreach (var book in member.BorrowedBooks.ToArray()) // clone list to avoid modifying while iterating
                {
                    int daysLate;
                    Console.Write($"Enter days late for returning '{book.Title}': ");
                    while (!int.TryParse(Console.ReadLine(), out daysLate) || daysLate < 0)
                    {
                        Console.Write("Invalid input. Enter again: ");
                    }

                    library.ReturnBook(member, book, daysLate);
                }
            }

            //Show all the transactiions till happened
            library.ShowAllTransactions();
            Console.WriteLine("\nThanks so much");

        }


    }
}







































