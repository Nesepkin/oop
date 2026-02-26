using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1
{
    public class Loan
    {
        private int _id;
        private int _bookId;
        private int _readerId;
        private int _librarianId;
        private DateTime _loanDate;
        private DateTime _dueDate;
        private DateTime? _returnDate;
        private LoanStatus _status;

        public int Id
        {
            get { return _id; }
            private set { _id = value; }
        }

        public int BookId
        {
            get { return _bookId; }
            private set { _bookId = value; }
        }

        public int ReaderId
        {
            get { return _readerId; }
            private set { _readerId = value; }
        }

        public int LibrarianId
        {
            get { return _librarianId; }
            private set { _librarianId = value; }
        }

        public DateTime LoanDate
        {
            get { return _loanDate; }
            private set { _loanDate = value; }
        }

        public DateTime DueDate
        {
            get { return _dueDate; }
            private set
            {
                if (value < LoanDate)
                    throw new ArgumentException("Due date must be after loan date.");
                _dueDate = value;
            }
        }

        public DateTime? ReturnDate
        {
            get { return _returnDate; }
            private set { _returnDate = value; }
        }

        public LoanStatus Status
        {
            get { return _status; }
            private set { _status = value; }
        }

        public Loan(int id, int bookId, int readerId, int librarianId, DateTime loanDate, int loanPeriodDays)
        {
            Id = id;
            BookId = bookId;
            ReaderId = readerId;
            LibrarianId = librarianId;
            LoanDate = loanDate;
            DueDate = loanDate.AddDays(loanPeriodDays);
            ReturnDate = null;
            Status = LoanStatus.Active;
        }

        public void ReturnBook()
        {
            if (Status == LoanStatus.Returned)
                throw new InvalidOperationException("Loan already returned.");

            ReturnDate = DateTime.Now;
            Status = ReturnDate <= DueDate ? LoanStatus.Returned : LoanStatus.Overdue;
        }

        public bool IsOverdue()
        {
            return Status == LoanStatus.Active && DateTime.Now > DueDate;
        }

        public void CheckOverdue()
        {
            if (Status == LoanStatus.Active && DateTime.Now > DueDate)
                Status = LoanStatus.Overdue;
        }
    }
}
