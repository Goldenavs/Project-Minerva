using ASI.Basecode.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Data.Interfaces
{
    public interface IFineRepository
    {
        IQueryable<Fine> GetFines();
        IQueryable<Fine> GetFinesByLoanId(Guid loanId);
        Fine GetFineById(Guid id);
        void AddFine(Fine fine);
        void AddFines(IEnumerable<Fine> fines);
        void UpdateFines(IEnumerable<Fine> fines);
        void UpdateFine(Fine fine);
    }
}