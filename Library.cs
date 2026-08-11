using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public class Library
    {
        private readonly List<Book> _books;
        private readonly List<Member> _members;

        public IReadOnlyList<Book> Books 
        {
            get 
            {
                return _books.AsReadOnly();
            }

        }
        public IReadOnlyList<Member> Members 
        {
            get 
            {
                return _members.AsReadOnly();
            }
        }
        public Library() 
        {
            _books = new List<Book>();
            _members = new List<Member>();
        }
        public void AddBook(Book book) 
        {
            if (book == null) 
            {
                throw new ArgumentNullException(nameof(book));
            }
            bool exists = _books.Any(x => x.ISBN == book.ISBN);
            if (exists) 
            {
                throw new InvalidOperationException("A book with the same ISBN already exists in the library.");
            }
            _books.Add(book);

        }
        public void RemoveBook(int bookId) 
        {
            Book book = GetBookById(bookId);

            if (book.IsBorrowed)
                throw new InvalidOperationException(
                    "Borrowed book cannot be removed.");

            _books.Remove(book);
        }
        public Book GetBookById(int id)
        {
            Book? book = _books.FirstOrDefault(
                x => x.Id == id);

            if (book == null)
                throw new KeyNotFoundException(
                    "Book not found.");

            return book;
        }
        public void AddMember(Member member)
        {
            if (member == null)
                throw new ArgumentNullException(nameof(member));

            bool exists = _members.Any(
                x => x.Email == member.Email);

            if (exists)
                throw new InvalidOperationException(
                    "A member with this email already exists.");

            _members.Add(member);
        }
        public void RemoveMember(int memberId) 
        {
            Member member = GetMemberById(memberId);
            if (member.BorrowedBooks.Count > 0)
                throw new InvalidOperationException(
                    "Member has borrowed books. " +
                    "Return them first.");

            _members.Remove(member);
        }
        public Member GetMemberById(int id) 
        {
            Member? member = _members.FirstOrDefault(x => x.Id == id);
            if (member == null)
            {
                throw new KeyNotFoundException("Member not found.");
            }
            return member;
        }
        public List<Book> SearchBooks(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                throw new ArgumentException(
                    "Search keyword cannot be empty.");

            return _books
                .Where(x =>
                    x.Title.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    x.Author.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    x.ISBN.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
        public void BorrowBook(int memberId, int bookId) 
        {
            Member member = GetMemberById(memberId);
            Book book = GetBookById(bookId);
            member.BorrowBook(book);
        }
        public void ReturnBook(int memberId, int bookId) 
        {
            Book book = GetBookById(bookId);
            Member member = GetMemberById(memberId);
            member.ReturnBook(book);
        }
        public List<Book> GetAvailableBooks()
        {
            return _books
                .Where(x => !x.IsBorrowed)
                .ToList();
        }

        public List<Book> GetBorrowedBooks()
        {
            return _books
                .Where(x => x.IsBorrowed)
                .ToList();
        }
        public void DisplayAllBooks()
        {
            if(_books.Count == 0)
            {
                Console.WriteLine("No books in the library.");
                return;
            }
            foreach (Book book in _books) 
            {
                book.DisplayInfo();
                Console.WriteLine("All of the books");
            }
        }
        public void DisplayAllMembers() 
        {
            if(_members.Count == 0) 
            {
                Console.WriteLine("No members in the library.");
                return;
            }
            foreach (Member member in _members) 
            {
                Console.WriteLine($"ID:{member.Id},NAME:{member.Name},EMAIL:{member.Email},Borrowed books:{member.BorrowedBooks.Count}");
            }
        }

    }
}
