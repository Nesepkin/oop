using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1
{
    public class Book
    {
        private int _id;
        private string _title;
        private string _author;
        private string _isbn;
        private int _year;
        private string _publisherName;
        private string _genre;

        public int Id
        {
            get { return _id; }
            private set { _id = value; }
        }

        public string Title
        {
            get { return _title; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Title cannot be empty.");
                _title = value;
            }
        }

        public string Author
        {
            get { return _author; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Author cannot be empty.");
                _author = value;
            }
        }

        public string ISBN
        {
            get { return _isbn; }
            set { _isbn = value ?? throw new ArgumentNullException(nameof(ISBN)); }
        }

        public int Year
        {
            get { return _year; }
            set
            {
                if (value < 0 || value > DateTime.Now.Year)
                    throw new ArgumentOutOfRangeException(nameof(Year), "Year is invalid.");
                _year = value;
            }
        }

        public string PublisherName
        {
            get { return _publisherName; }
            set { _publisherName = value; }
        }

        public string Genre
        {
            get { return _genre; }
            set { _genre = value; }
        }

        public Book(int id, string title, string author, string isbn, int year, string publisherName, string genre)
        {
            Id = id;
            Title = title;
            Author = author;
            ISBN = isbn;
            Year = year;
            PublisherName = publisherName;
            Genre = genre;
        }
    }
}
