using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1
{
    public class Librarian
    {
        private int _id;
        private string _fullName;
        private DateTime _hireDate;
        private string _position;

        public int Id
        {
            get { return _id; }
            private set { _id = value; }
        }

        public string FullName
        {
            get { return _fullName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Full name cannot be empty.");
                _fullName = value;
            }
        }

        public DateTime HireDate
        {
            get { return _hireDate; }
            set
            {
                if (value > DateTime.Now)
                    throw new ArgumentException("Hire date cannot be in the future.");
                _hireDate = value;
            }
        }

        public string Position
        {
            get { return _position; }
            set { _position = value; }
        }

        public Librarian(int id, string fullName, DateTime hireDate, string position)
        {
            Id = id;
            FullName = fullName;
            HireDate = hireDate;
            Position = position;
        }
    }
}
