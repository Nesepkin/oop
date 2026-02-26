using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab1
{
    public enum BookStatus
    {
        Available,
        Loaned,
        Damaged,
        Lost
    }

    public enum LoanStatus
    {
        Active,
        Returned,
        Overdue
    }

    public enum ReservationStatus
    {
        Pending,
        Fulfilled,
        Cancelled
    }
   
}
