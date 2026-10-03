using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ASI.Basecode.Services.ServiceModels;
using static ASI.Basecode.Resources.Constants.Enums;

namespace ASI.Basecode.Services.Interfaces
{
    public interface IFineService
    {
        List<FineViewModel> GetFinesByUserId(Guid userId, FineStatus? status = null);
        decimal GetTotalUnpaidAmount(Guid userId);
        (List<FineViewModel> Fines, int TotalCount) GetFinesByUserIdPaginated(Guid userId, FineStatus status, int page, int pageSize);
        List<FineViewModel> GetFinesByLoanId(Guid loanId);
        FineViewModel GetFineDetails(Guid fineId);
        void CreateFine(FineViewModel model);
        void UpdateFine(FineViewModel model);
        Task<ClearFinesResult> ClearFines(Guid userId);
    }
}