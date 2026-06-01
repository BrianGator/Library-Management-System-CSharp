// ================================================================
// Project: Library Management System Console Application
// Website Name: Brian McCarthy Library Management System
// Description: C# console application for managing a small library.
// Written by Brian McCarthy
// ================================================================

using System;

class LibraryManager
{
    const int MaxBooks = 5;
    const int MaxBorrowedBooks = 3;

    static void Main()
    {
        string[] books = new string[MaxBooks];
        bool[] checkedOut = new bool[MaxBooks];
        int borrowedCount = 0;

        while (true)
        {
            Console.WriteLine("\nLibrary Management System");
            Console.WriteLine("Choose an action: add, remove, search, borrow, checkin, display, exit");
            Console.Write("Enter your choice: ");

            string action = Console.ReadLine()?.Trim().ToLower();

            if (action == "add")
            {
                AddBook(books);
            }
            else if (action == "remove")
            {
                RemoveBook(books, checkedOut);
            }
            else if (action == "search")
            {
                SearchBook(books, checkedOut);
            }
            else if (action == "borrow")
            {
                BorrowBook(books, checkedOut, ref borrowedCount);
            }
            else if (action == "checkin")
            {
                CheckInBook(books, checkedOut, ref borrowedCount);
            }
            else if (action == "display")
            {
                DisplayBooks(books, checkedOut);
            }
            else if (action == "exit")
            {
                Console.WriteLine("Exiting the Library Management System. Goodbye!");
                break;
            }
            else
            {
                Console.WriteLine("Invalid action. Please type add, remove, search, borrow, checkin, display, or exit.");
            }
        }
    }

    static void AddBook(string[] books)
    {
        int emptySlot = FindEmptySlot(books);

        if (emptySlot == -1)
        {
            Console.WriteLine("The library is full. No more books can be added.");
            return;
        }

        Console.Write("Enter the title of the book to add: ");
        string newBook = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(newBook))
        {
            Console.WriteLine("Book title cannot be empty.");
            return;
        }

        if (FindBookIndex(books, newBook) != -1)
        {
            Console.WriteLine("That book already exists in the library.");
            return;
        }

        books[emptySlot] = newBook;
        Console.WriteLine($"'{newBook}' has been added to the library.");
    }

    static void RemoveBook(string[] books, bool[] checkedOut)
    {
        if (IsLibraryEmpty(books))
        {
            Console.WriteLine("The library is empty. No books can be removed.");
            return;
        }

        Console.Write("Enter the title of the book to remove: ");
        string title = Console.ReadLine()?.Trim();

        int index = FindBookIndex(books, title);

        if (index == -1)
        {
            Console.WriteLine("Book not found.");
            return;
        }

        if (checkedOut[index])
        {
            Console.WriteLine("This book is currently checked out and cannot be removed until it is checked in.");
            return;
        }

        Console.WriteLine($"'{books[index]}' has been removed from the library.");
        books[index] = "";
        checkedOut[index] = false;
    }

    static void SearchBook(string[] books, bool[] checkedOut)
    {
        Console.Write("Enter the title of the book to search for: ");
        string title = Console.ReadLine()?.Trim();

        int index = FindBookIndex(books, title);

        if (index == -1)
        {
            Console.WriteLine("The book is not in the collection.");
        }
        else if (checkedOut[index])
        {
            Console.WriteLine($"'{books[index]}' is in the collection, but it is currently checked out.");
        }
        else
        {
            Console.WriteLine($"'{books[index]}' is available in the library.");
        }
    }

    static void BorrowBook(string[] books, bool[] checkedOut, ref int borrowedCount)
    {
        if (IsLibraryEmpty(books))
        {
            Console.WriteLine("The library is empty. No books are available to borrow.");
            return;
        }

        if (borrowedCount >= MaxBorrowedBooks)
        {
            Console.WriteLine("Borrowing limit reached. You can only borrow up to 3 books at a time.");
            return;
        }

        Console.Write("Enter the title of the book to borrow: ");
        string title = Console.ReadLine()?.Trim();

        int index = FindBookIndex(books, title);

        if (index == -1)
        {
            Console.WriteLine("Book not found.");
            return;
        }

        if (checkedOut[index])
        {
            Console.WriteLine("This book is already checked out.");
            return;
        }

        checkedOut[index] = true;
        borrowedCount++;

        Console.WriteLine($"'{books[index]}' has been checked out.");
        Console.WriteLine($"You have borrowed {borrowedCount} out of {MaxBorrowedBooks} allowed books.");
    }

    static void CheckInBook(string[] books, bool[] checkedOut, ref int borrowedCount)
    {
        Console.Write("Enter the title of the book to check in: ");
        string title = Console.ReadLine()?.Trim();

        int index = FindBookIndex(books, title);

        if (index == -1)
        {
            Console.WriteLine("Book not found.");
            return;
        }

        if (!checkedOut[index])
        {
            Console.WriteLine("This book is not currently checked out.");
            return;
        }

        checkedOut[index] = false;

        if (borrowedCount > 0)
        {
            borrowedCount--;
        }

        Console.WriteLine($"'{books[index]}' has been checked in.");
        Console.WriteLine($"You now have {borrowedCount} checked out book(s).");
    }

    static void DisplayBooks(string[] books, bool[] checkedOut)
    {
        if (IsLibraryEmpty(books))
        {
            Console.WriteLine("No books are currently in the library.");
            return;
        }

        Console.WriteLine("\nBooks in the library:");

        for (int i = 0; i < books.Length; i++)
        {
            if (!string.IsNullOrWhiteSpace(books[i]))
            {
                string status = checkedOut[i] ? "Checked Out" : "Available";
                Console.WriteLine($"{i + 1}. {books[i]} - {status}");
            }
        }
    }

    static int FindBookIndex(string[] books, string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return -1;
        }

        for (int i = 0; i < books.Length; i++)
        {
            if (!string.IsNullOrWhiteSpace(books[i]) &&
                books[i].Equals(title, StringComparison.OrdinalIgnoreCase))
            {
                return i;
            }
        }

        return -1;
    }

    static int FindEmptySlot(string[] books)
    {
        for (int i = 0; i < books.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(books[i]))
            {
                return i;
            }
        }

        return -1;
    }

    static bool IsLibraryEmpty(string[] books)
    {
        for (int i = 0; i < books.Length; i++)
        {
            if (!string.IsNullOrWhiteSpace(books[i]))
            {
                return false;
            }
        }

        return true;
    }
}

// Written by Brian McCarthy
