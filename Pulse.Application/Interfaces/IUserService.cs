using Pulse.Application.Common;
using Pulse.Application.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Interfaces
{
    public interface IUserService
    {
        Task<ApiResponse<UserProfileResponse>> GetMyProfileAsync(Guid userId);
        Task<ApiResponse<string>> UpdateProfileAsync(Guid userId, UpdateProfileRequest request);
        Task<ApiResponse<List<UserSearchResponse>>> SearchUsersAsync(string keyword);
        Task<ApiResponse<UserProfileResponse>> GetUserProfileAsync(Guid id);
    }
}
