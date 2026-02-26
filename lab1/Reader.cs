using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1
{
    public class Reader
    {
        private int _id;
        private string _fullName;
        private DateTime _birthDate;
        private string _address;
        private string _phone;
        private string _email;
        private DateTime _registrationDate;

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

        public DateTime BirthDate
        {
            get { return _birthDate; }
            set
            {
                if (value > DateTime.Now)
                    throw new ArgumentException("Birth date cannot be in the future.");
                _birthDate = value;
            }
        }

        public string Address
        {
            get { return _address; }
            set { _address = value; }
        }

        public string Phone
        {
            get { return _phone; }
            set { _phone = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public DateTime RegistrationDate
        {
            get { return _registrationDate; }
            private set { _registrationDate = value; }
        }

        public Reader(int id, string fullName, DateTime birthDate, string address, string phone, string email)
        {
            Id = id;
            FullName = fullName;
            BirthDate = birthDate;
            Address = address;
            Phone = phone;
            Email = email;
            RegistrationDate = DateTime.Now;
        }
    }
}
