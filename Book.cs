using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public class Book : LibraryItem
    {
        private string _author;
        public string Author 
        {
            get 
            {
                return _author;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Author cannot be null or empty.");
                }
                _author = value;
            }
        }
        
        private string _isbn;
        public string ISBN
        {
            get 
            {
                return _isbn;
            }
            set 
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("ISBN cannot be null or empty.");
                }
                _isbn = value;
            }
        }
        
        private int _pageCount;
        public int PageCount 
        {
            get
            {
               return _pageCount;
            } 
            set
            {
                if (value > 0) 
                {
                    _pageCount = value;
                }
                else
                {
                    throw new ArgumentException("Page count must be greater than zero.");
                }

            }
        }

        public bool IsBorrowed { get; private set; } = false;

        public Book(string title, string author, string isbn, int pageCount) : base(title)
        {
            _author = author;
            _isbn = isbn;
            _pageCount = pageCount;
            IsBorrowed = false;
        }
        public void Borrow()
        {
            if(IsBorrowed)
            {
                throw new InvalidOperationException("This book is already borrowed.");
            }
            IsBorrowed = true;
        }
        public void Return() 
        {
            if(!IsBorrowed)
            {
                throw new InvalidOperationException("This book is not borrowed.");
            }
            IsBorrowed = false;
        }
        public override void DisplayInfo()
        {
            Console.WriteLine($"ID:{Id},Title:{Title},Author:{Author},ISBN:{ISBN},PageCount:{PageCount},IsBorrowed:{IsBorrowed}");
            
        }


    }
}
