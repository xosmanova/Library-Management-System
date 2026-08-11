using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System
{
    public abstract class LibraryItem
    {
        private static int _id;
        public int Id { get; private set; }
        private string _title;
        public string Title 
        {
            get 
            {
                return _title;
            }
            set 
            {
                if (string.IsNullOrWhiteSpace(value)) 
                {
                    throw new ArgumentException("Title cannot be null or empty.");
                }
                _title = value;
            }
        }

        public LibraryItem(string title)
        {
            Id = ++_id;
            _title = title;
        }
        public abstract void DisplayInfo();
    }
}
