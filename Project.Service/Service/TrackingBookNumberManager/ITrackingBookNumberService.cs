using Project.Data.Enum;
using Project.Model.Model.TrackingBookNumberModel;
using Project.Shared.Common;
using System.Threading.Tasks;

namespace Project.Service.Service.TrackingBookNumberManager
{
	public interface ITrackingBookNumberService
	{
		Task<Result<TrackingBookNumberViewModel>> GetByIdAsync(int id);
		
		Task<Result<int>> AutoExpireAsync();
		Task<Result<int>> ReassignMinExpiredNumberAsync(int trackingBookId, int newUserId);
		Task<Result<bool>> CheckNumberExistsAsync(int userId, int trackingBookId, int number);
	}
}


