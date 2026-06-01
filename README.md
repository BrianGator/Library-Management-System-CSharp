# Library Management System C# Console Application

**Website Name:** Brian McCarthy Library Management System  
**Project Name:** Library Management System C# Console Application  
**Written by Brian McCarthy**

---

## Table of Contents

- [Project Overview](#project-overview)
- [Languages Used](#languages-used)
- [Technologies Used](#technologies-used)
- [Methodologies Used](#methodologies-used)
- [Project Files](#project-files)
- [Requirements](#requirements)
- [How to Use](#how-to-use)
- [Application Features](#application-features)
- [Functions](#functions)
- [Code Examples](#code-examples)
- [How the Code Works](#how-the-code-works)
- [Testing Scenarios](#testing-scenarios)
- [Written By](#written-by)

---

## Project Overview

The **Library Management System** is a C# console application that manages a small library collection of up to five books. The application allows users to add books, remove books, display the current collection, search for books, borrow books, and check books back in.

This project was created as a practical coding exercise using C# fundamentals, including variables, arrays, conditionals, loops, helper methods, input validation, and simple state tracking.

**Written by Brian McCarthy**

---

## Languages Used

- C#
- Markdown

---

## Technologies Used

- .NET Console Application
- Visual Studio Code
- GitHub
- Git
- Command Line / Terminal

---

## Methodologies Used

This project uses several beginner-friendly software development methodologies and coding practices:

- **Procedural programming:** The application runs through a console-based menu system.
- **Modular programming:** Repeated logic is separated into helper methods.
- **Input validation:** Empty or invalid user input is checked before actions are completed.
- **Case-insensitive comparison:** Book searches and removals work regardless of capitalization.
- **Defensive programming:** The application checks for full, empty, missing, or already checked-out books before changing data.
- **Refactoring:** Repeated code was reduced by using arrays and reusable functions.
- **State tracking:** A Boolean array tracks whether each book is checked out.

**Written by Brian McCarthy**

---

## Project Files

| File | Description |
|---|---|
| `Program.cs` | Main C# source code for the Library Management System. |
| `LibraryManagementSystem.csproj` | .NET project file used to build and run the console application. |
| `.gitignore` | Excludes build folders, IDE files, logs, and operating system files from Git. |
| `README.md` | Project documentation, usage guide, requirements, and code explanation. |

---

## Requirements

To run this project, you need:

- .NET SDK installed, preferably .NET 8.0 or newer
- Visual Studio Code or Visual Studio
- A terminal or command prompt
- Git, if cloning the repository locally

Optional tools:

- GitHub Desktop
- Microsoft Copilot

**Written by Brian McCarthy**

---

## How to Use

### 1. Clone the repository

```bash
git clone https://github.com/BrianGator/Library-Management-System-CSharp.git
```

### 2. Navigate into the project folder

```bash
cd Library-Management-System-CSharp
```

### 3. Run the application

```bash
dotnet run
```

### 4. Choose an action from the menu

The program accepts the following commands:

```text
add
remove
search
borrow
checkin
display
exit
```

Example:

```text
Choose an action: add, remove, search, borrow, checkin, display, exit
Enter your choice: add
Enter the title of the book to add: The Great Gatsby
'The Great Gatsby' has been added to the library.
```

---

## Application Features

The application includes the following features:

1. **Add a Book**
   - Adds a book to the first available empty slot.
   - Prevents adding more than five books.
   - Prevents empty book titles.
   - Prevents duplicate book titles.

2. **Remove a Book**
   - Removes a book by title.
   - Uses case-insensitive matching.
   - Prevents removing books that are checked out.

3. **Display Books**
   - Displays only non-empty book slots.
   - Shows each book as either `Available` or `Checked Out`.

4. **Search for a Book**
   - Prompts the user for a book title.
   - Shows whether the book is available, checked out, or not in the collection.

5. **Borrow a Book**
   - Flags a book as checked out.
   - Tracks the number of books borrowed.
   - Limits borrowing to three books at a time.

6. **Check In a Book**
   - Removes the checked-out flag from a borrowed book.
   - Decreases the borrowed book count.
   - Prevents checking in books that are not checked out.

7. **Exit Program**
   - Ends the menu loop and closes the application.

**Written by Brian McCarthy**

---

## Functions

### `Main()`

Runs the main program loop and displays the menu options.

### `AddBook(string[] books)`

Adds a new book to the first empty slot in the library.

### `RemoveBook(string[] books, bool[] checkedOut)`

Removes a book from the library if it exists and is not checked out.

### `SearchBook(string[] books, bool[] checkedOut)`

Searches for a book by title and displays its status.

### `BorrowBook(string[] books, bool[] checkedOut, ref int borrowedCount)`

Checks out a book and increases the borrowed book count.

### `CheckInBook(string[] books, bool[] checkedOut, ref int borrowedCount)`

Checks a borrowed book back into the library.

### `DisplayBooks(string[] books, bool[] checkedOut)`

Displays all books currently stored in the library.

### `FindBookIndex(string[] books, string title)`

Finds the array index of a book using case-insensitive title matching.

### `FindEmptySlot(string[] books)`

Finds the first empty book slot.

### `IsLibraryEmpty(string[] books)`

Checks whether all book slots are empty.

**Written by Brian McCarthy**

---

## Code Examples

### Search Feature

```csharp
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
```

This method asks the user for a book title, searches the collection, and displays whether the book is available, checked out, or missing.

---

### Borrowing Limit Feature

```csharp
const int MaxBorrowedBooks = 3;
int borrowedCount = 0;
```

```csharp
if (borrowedCount >= MaxBorrowedBooks)
{
    Console.WriteLine("Borrowing limit reached. You can only borrow up to 3 books at a time.");
    return;
}
```

This logic limits the user to borrowing only three books at one time.

---

### Checked-Out Flag Feature

```csharp
bool[] checkedOut = new bool[MaxBooks];
```

```csharp
checkedOut[index] = true;
borrowedCount++;
```

```csharp
checkedOut[index] = false;
borrowedCount--;
```

The `checkedOut` array stores the checkout status of each book. If a value is `true`, the book is checked out. If it is `false`, the book is available.

**Written by Brian McCarthy**

---

## How the Code Works

The program stores book titles in a string array named `books`. The maximum number of books is controlled by the constant `MaxBooks`, which is set to `5`.

```csharp
const int MaxBooks = 5;
string[] books = new string[MaxBooks];
```

The program also stores checkout statuses in a Boolean array named `checkedOut`. Each book has a matching checkout value at the same array index.

```csharp
bool[] checkedOut = new bool[MaxBooks];
```

For example:

```text
books[0] = "The Great Gatsby"
checkedOut[0] = true
```

This means `The Great Gatsby` is currently checked out.

The program runs inside a `while (true)` loop. This keeps the menu running until the user enters `exit`.

```csharp
while (true)
{
    // Menu runs here
}
```

The user input is trimmed and converted to lowercase, which allows commands such as `Add`, `ADD`, or `add` to work correctly.

```csharp
string action = Console.ReadLine()?.Trim().ToLower();
```

The application uses helper methods to keep the code cleaner. For example, `FindBookIndex()` searches for a book and returns its position in the array. If the book is not found, it returns `-1`.

```csharp
static int FindBookIndex(string[] books, string title)
```

The borrowing limit is handled by `borrowedCount` and `MaxBorrowedBooks`. Each time a book is borrowed, `borrowedCount` increases. Each time a book is checked in, `borrowedCount` decreases.

```csharp
borrowedCount++;
borrowedCount--;
```

This makes the system simple, readable, and easy to expand later.

**Written by Brian McCarthy**

---

## Testing Scenarios

Use the following scenarios to test the application:

### Add Books

```text
add
Book A
add
Book B
add
Book C
```

Expected result: The books are added to the library.

### Search for a Book

```text
search
Book A
```

Expected result: The program says the book is available.

### Borrow Books

```text
borrow
Book A
borrow
Book B
borrow
Book C
borrow
Book D
```

Expected result: The fourth borrow attempt is blocked because the borrowing limit is three books.

### Check In a Book

```text
checkin
Book A
```

Expected result: The book is marked as available again.

### Display Books

```text
display
```

Expected result: The program displays all stored books and their statuses.

---

## Written By

**Written by Brian McCarthy**

This project was created as a C# console application final project for practicing basic programming logic, debugging, refactoring, and feature enhancement.
