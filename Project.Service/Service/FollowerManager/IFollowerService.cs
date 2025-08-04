using Project.Model.Model.FollowerModel;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.FollowerManager
{
    public interface IFollowerService
    {
        Task<Result<FollowerViewModel>> AddFollowerAsync(FollowerAddModel followerId);
        Task<Result<List<FollowerListModel>>> GetAllTrackingBookByFollowerIdAsync(int followerId);
        Task<Result<bool>> DeleteFollowerAsync(int followerId, int trackingBookId);
    }
}
