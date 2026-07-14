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
    public class FineRepository: BaseRepository, IFineRepository
    {
        public FineRepository(IUnitOfWork unitOfWork) : base(unitOfWork) 
        {

        }

        public IQueryable<Fine> GetFines() 
        {
            return this.GetDbSet<Fine>();
        }

        public IQueryable<Fine> GetFinesByLoanId(Guid loanId) 
        {
            return this.GetDbSet<Fine>().Where(x => x.LoanId == loanId);
        }

        public Fine GetFineById(Guid id) 
        {
            return this.GetDbSet<Fine>().FirstOrDefault(x => x.Id == id);
        }
        
        public void AddFine(Fine fine) 
        {
            this.GetDbSet<Fine>().Add(fine);
            this.UnitOfWork.SaveChanges();
        }
        
        public void AddFines(IEnumerable<Fine> fines) 
        {
            this.GetDbSet<Fine>().AddRange(fines);
            this.UnitOfWork.SaveChanges();
        }

        public void UpdateFine(Fine fine) 
        {
            this.GetDbSet<Fine>().Update(fine);
            this.UnitOfWork.SaveChanges();
        }

        public void UpdateFines(IEnumerable<Fine> fines) 
        {
            this.GetDbSet<Fine>().UpdateRange(fines);
            this.UnitOfWork.SaveChanges();
        }
    }
}