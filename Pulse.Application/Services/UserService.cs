using Pulse.Application.Common;
using Pulse.Application.DTOs.Users;
using Pulse.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserFollowRepository _followRepository;
        private readonly IPostRepository _postRepository;

        public UserService(IUserRepository userRepository, IUserFollowRepository followRepository,
    IPostRepository postRepository)
        {
            _userRepository = userRepository;
            _followRepository = followRepository;
            _postRepository = postRepository;
        }

        public async Task<ApiResponse<UserProfileResponse>> GetMyProfileAsync(Guid userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
            {
                return ApiResponse<UserProfileResponse>.FailureResponse("User not found.");
            }

            var response = new UserProfileResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Username = user.Username,
                Email = user.Email,
                Bio = user.Bio,
                ProfileImageUrl = user.ProfileImageUrl,
                CoverImageUrl = user.CoverImageUrl,
                DateOfBirth = user.DateOfBirth,
                Gender = user.Gender,
                IsVerified = user.IsVerified,
                IsPrivate = user.IsPrivate,
                IsActive = user.IsActive,
                LastSeen = user.LastSeen
            };

            return ApiResponse<UserProfileResponse>.SuccessResponse(response, "Profile fetched successfully.");
        }
        public async Task<ApiResponse<string>> UpdateProfileAsync(Guid userId, UpdateProfileRequest request)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
            {
                return ApiResponse<string>.FailureResponse("User not found.");
            }

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.Bio = request.Bio;
            user.DateOfBirth = request.DateOfBirth;
            user.Gender = request.Gender;
            user.IsPrivate = request.IsPrivate;
            user.LastSeen = DateTime.UtcNow;

            await _userRepository.UpdateAsync(user);
            await _userRepository.SaveChangesAsync();

            return ApiResponse<string>.SuccessResponse(
                "Profile updated successfully.",
                "Success");
        }
        public async Task<ApiResponse<List<UserSearchResponse>>> SearchUsersAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return ApiResponse<List<UserSearchResponse>>.FailureResponse("Keyword is required.");
            }
            var users = await _userRepository.SearchUsersAsync(keyword);

            var result = users.Select(x => new UserSearchResponse
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Username = x.Username,
                ProfileImageUrl = x.ProfileImageUrl,
                IsVerified = x.IsVerified
            }).ToList();

            return ApiResponse<List<UserSearchResponse>>.SuccessResponse(
                result,
                "Users fetched successfully.");
        }
        public async Task<ApiResponse<UserProfileResponse>> GetUserProfileAsync(Guid id)
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
            {
                return ApiResponse<UserProfileResponse>
                    .FailureResponse("User not found.");
            }
            var followersCount = await _followRepository.GetFollowersCountAsync(user.Id);

            var followingCount = await _followRepository.GetFollowingCountAsync(user.Id);

            var postsCount = await _postRepository.GetPostsCountAsync(user.Id);

            var result = new UserProfileResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Username = user.Username,
                Bio = user.Bio,
                ProfileImageUrl = user.ProfileImageUrl,
                CoverImageUrl = user.CoverImageUrl,
                IsVerified = user.IsVerified,
                IsPrivate = user.IsPrivate,
                LastSeen = user.LastSeen,
                PostsCount = postsCount,
                FollowersCount = followersCount,
                FollowingCount = followingCount
            };


            return ApiResponse<UserProfileResponse>
                .SuccessResponse(result, "Profile fetched successfully.");
        }
    }
}
