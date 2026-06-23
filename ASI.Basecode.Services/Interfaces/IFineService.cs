using System;
using System.Collections.Generic;
using ASI.Basecode.Services.ServiceModels;
using static ASI.Basecode.Resources.Constants.Enums;

namespace ASI.Basecode.Services.Interfaces
{
    public interface IFineService
    {
        List<FineViewModel> GetFinesByUserId(Guid userId, FineStatus? status = null);
        FineViewModel GetFineDetails(Guid fineId);
        void CreateFine(FineViewModel model);
        void UpdateFine(FineViewModel model);
    }
}