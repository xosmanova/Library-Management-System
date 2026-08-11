using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public class Member
    {
        private readonly List<Book> _borrowedBooks = new List<Book>();
        private static int _id;
        public int Id { get; private set; }
        private string _name;
        public string Name 
        {
            get 
            {
                return _name;
            }
            set 
            {
                if (string.IsNullOrWhiteSpace(value)) 
                {
                    throw new ArgumentException("Name cannot be null or empty.");
                }
                _name = value;
            }
        }
        private string _email;
        public string Email 
        {
            get 
            {
                return _email;
            }
            set 
            {
                if (string.IsNullOrWhiteSpace(value)) 
                {
                    throw new ArgumentException("Email cannot be null or empty.");
                }
                _email = value;
            }
        }
        public IReadOnlyList<Book> BorrowedBooks 
        {
            get 
            {
                return _borrowedBooks.AsReadOnly();
            }
            
        }
        public Member(string name, string email) 
        {
            Id = ++_id;
            _name = name;
            _email = email;
           
        }
        public void BorrowBook(Book book) 
        {
            if (book == null) 
            {
                throw new ArgumentNullException("Book is null");

            }
            book.Borrow();
            _borrowedBooks.Add(book);


        }
        public void ReturnBook(Book book) 
        {
            if(book == null) 
            {
                throw new ArgumentNullException("Book is null");
            }
            if(!_borrowedBooks.Contains(book)) 
            {
                throw new InvalidOperationException("This book was not borrowed by the member.");
            }
            book.Return();
            _borrowedBooks.Remove(book);
        }
        public void DiplayBorrowedBooks() 
        {
            if (_borrowedBooks.Count == 0) 
            {
                Console.WriteLine("No borrowed books.");
                return;
            }
            Console.WriteLine("Borrowed books:");
            foreach (Book book in _borrowedBooks) 
            {
                Console.WriteLine($"{book.Id}");
            }

            
        }

        
    }
}
