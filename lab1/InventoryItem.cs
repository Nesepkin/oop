using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1
{

    public class InventoryItem
    {
        private int _id;
        private int _bookId;
        private int _branchId;
        private DateTime _acquisitionDate;
        private BookStatus _status;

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

        public int BranchId
        {
            get { return _branchId; }
            private set { _branchId = value; }
        }

        public DateTime AcquisitionDate
        {
            get { return _acquisitionDate; }
            private set { _acquisitionDate = value; }
        }

        public BookStatus Status
        {
            get { return _status; }
            private set { _status = value; }
        }

        public InventoryItem(int id, int bookId, int branchId, DateTime acquisitionDate)
        {
            Id = id;
            BookId = bookId;
            BranchId = branchId;
            AcquisitionDate = acquisitionDate;
            Status = BookStatus.Available;
        }

        public void ChangeStatus(BookStatus newStatus)
        {
            // Можно добавить бизнес-логику, например запрет на Loaned, если уже Lost
            _status = newStatus;
        }
    }
}
