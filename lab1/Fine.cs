using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1
{
    public class Fine
    {
        private int _id;
        private int _readerId;
        private decimal _amount;
        private DateTime _issueDate;
        private DateTime? _paidDate;
        private string _reason;

        public int Id
        {
            get { return _id; }
            private set { _id = value; }
        }

        public int ReaderId
        {
            get { return _readerId; }
            private set { _readerId = value; }
        }

        public decimal Amount
        {
            get { return _amount; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Amount cannot be negative.");
                _amount = value;
            }
        }

        public DateTime IssueDate
        {
            get { return _issueDate; }
            private set { _issueDate = value; }
        }

        public DateTime? PaidDate
        {
            get { return _paidDate; }
            private set { _paidDate = value; }
        }

        public string Reason
        {
            get { return _reason; }
            set { _reason = value; }
        }

        public bool IsPaid => _paidDate.HasValue;

        public Fine(int id, int readerId, decimal amount, string reason)
        {
            Id = id;
            ReaderId = readerId;
            Amount = amount;
            Reason = reason;
            IssueDate = DateTime.Now;
            PaidDate = null;
        }

        public void Pay()
        {
            if (IsPaid)
                throw new InvalidOperationException("Fine already paid.");
            PaidDate = DateTime.Now;
        }
    }
}
