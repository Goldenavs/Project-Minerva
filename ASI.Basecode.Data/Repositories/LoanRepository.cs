using ASI.Basecode.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Basecode.Data.Repositories;
using ASI.Basecode.Data.Interfaces;

namespace ASI.Basecode.Data.Repositories
{
    public class LoanRepository: BaseRepository, ILoanRepository
    {
        public LoanRepository(IUnitOfWork unitOfWork) : base(unitOfWork) 
        {

        }

        public IQueryable<Loan> GetLoans() 
        {
            return this.GetDbSet<Loan>();
        }

        public IQueryable<Loan> GetLoansByUserId(Guid userId) 
        {
            return this.GetDbSet<Loan>().Where(x => x.UserId == userId);
        }

        public Loan GetLoanById(Guid id) 
        {
            return this.GetDbSet<Loan>().FirstOrDefault(x => x.Id == id);
        }
        
        public void AddLoan(Loan loan) 
        {
            this.GetDbSet<Loan>().Add(loan);
            this.UnitOfWork.SaveChanges();
        }
        
        public void AddLoans(IEnumerable<Loan> loans) 
        {
            this.GetDbSet<Loan>().AddRange(loans);
            this.UnitOfWork.SaveChanges();
        }

        public void UpdateLoan(Loan loan) 
        {
            this.GetDbSet<Loan>().Update(loan);
            this.UnitOfWork.SaveChanges();
        }

        public void UpdateLoans(IEnumerable<Loan> loans) 
        {
            this.GetDbSet<Loan>().UpdateRange(loans);
            this.UnitOfWork.SaveChanges();
        }
    }
}