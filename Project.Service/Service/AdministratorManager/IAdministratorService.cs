using Project.Data.Enum;
using Project.Model.Model.AdministratorModel;
using Project.Model.Model.TrackingBookModel;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.AdministratorManager
{
    public interface IAdministratorService
    {
        Task<Result<AdministratorViewModel>> AddAdministratorAsync(AdministratorAddModel administratorAdd);
        Task<Result<List<AdministratorListModel>>> GetAllTrackingBookByAdministratorIdAsync(int asministratorId);
        Task<Result<bool>> DeleteAdministratorAsync(int asministratorId, int trackingBookId);
    }
}
