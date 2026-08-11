namespace Library_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            Library library = new Library();
            Book book1 = new Book("Clean Code","Robert Martin","111",400);
            Book book2 = new Book("The Hobbit","J.R.R. Tolkien","222",310);
            Book book3 = new Book("C# in Depth","Jon Skeet","333",900);
            Member member1 = new Member("Xumar","xumar@gmail.com");
            Member member2 = new Member("Nigar","no@gmail.com");
            library.AddBook(book1);
            library.AddBook(book2);
            library.AddBook(book3);
            library.AddMember(member1);
            library.AddMember(member2);
            library.DisplayAllBooks();
            library.DisplayAllMembers();
            library.BorrowBook(member1.Id, book1.Id);
            member1.DiplayBorrowedBooks();
            List<Book> availableBooks = library.GetAvailableBooks();
            foreach (Book book in availableBooks)
            {
                Console.WriteLine($"Available Book: {book.Title} by {book.Author}");
            }
            List<Book> borrowedBooks = library.GetBorrowedBooks();
            foreach (Book book in borrowedBooks)
            {
                Console.WriteLine($"Borrowed Book: {book.Title} by {book.Author}");
            }
            library.ReturnBook(member1.Id, book1.Id);
            List<Book> result = library.SearchBooks("Clean Code");
            foreach (Book book in result)
            {
                Console.WriteLine($"Search Result: {book.Title} by {book.Author}");
            }
            try
            {
                library.GetBookById(999);
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine(
                    $"Error: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Program execution completed.");
            }




        }
    }
}
