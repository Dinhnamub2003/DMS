using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project.Model.Model.AuthModel;
using Project.Shared.Common;

namespace Project.Service.Service.Auth
{
    public interface IAuthApiService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request);
        Task<bool> SyncUserDataAsync(UserDataFromAuth userData, string plainPassword = null);
    }
}
