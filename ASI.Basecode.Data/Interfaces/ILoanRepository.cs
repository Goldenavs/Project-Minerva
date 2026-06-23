using ASI.Basecode.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASI.Basecode.Data.Interfaces
{
    public interface ILoanRepository
    {
        IQueryable<Loan> GetLoans();
        IQueryable<Loan> GetLoansByUserId(Guid userId);
        Loan GetLoanById(Guid id);
        void AddLoan(Loan loan);
        void AddLoans(IEnumerable<Loan> loans);
        void UpdateLoan(Loan loan);
        void UpdateLoans(IEnumerable<Loan> loans);
    }
}