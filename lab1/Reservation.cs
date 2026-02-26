using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1
{
    public class Reservation
    {
        private int _id;
        private int _bookId;
        private int _readerId;
        private DateTime _reservationDate;
        private ReservationStatus _status;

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

        public DateTime ReservationDate
        {
            get { return _reservationDate; }
            private set { _reservationDate = value; }
        }

        public ReservationStatus Status
        {
            get { return _status; }
            private set { _status = value; }
        }

        public Reservation(int id, int bookId, int readerId)
        {
            Id = id;
            BookId = bookId;
            ReaderId = readerId;
            ReservationDate = DateTime.Now;
            Status = ReservationStatus.Pending;
        }

        public void Cancel()
        {
            if (Status == ReservationStatus.Cancelled)
                throw new InvalidOperationException("Reservation already cancelled.");
            Status = ReservationStatus.Cancelled;
        }

        public void Fulfill()
        {
            if (Status != ReservationStatus.Pending)
                throw new InvalidOperationException("Only pending reservations can be fulfilled.");
            Status = ReservationStatus.Fulfilled;
        }
    }
}
