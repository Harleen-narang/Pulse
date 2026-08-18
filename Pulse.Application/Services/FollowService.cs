using Pulse.Application.Common;
using Pulse.Application.DTOs.Follow;
using Pulse.Application.Interfaces;
using Pulse.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Services
{
    public class FollowService:IFollowService
    {
        private readonly IUserFollowRepository _followRepository;
        private readonly IUserRepository _userRepository;
        private readonly INotificationService _notificationService;
        public FollowService(
    IUserFollowRepository followRepository,
    IUserRepository userRepository,
    INotificationService notificationService)
        {
            _followRepository = followRepository;
            _userRepository = userRepository;
            _notificationService = notificationService;
        }
        public async Task<ApiResponse<string>> FollowUserAsync(Guid followerId, Guid followingId)
        {
            if (followerId == followingId)
            {
                return ApiResponse<string>.FailureResponse("You cannot follow yourself.");
            }

            var user = await _userRepository.GetByIdAsync(followingId);

            if (user == null)
            {
                return ApiResponse<string>.FailureResponse("User not found.");
            }

            var alreadyFollowing =
                await _followRepository.IsFollowingAsync(followerId, followingId);

            if (alreadyFollowing)
            {
                return ApiResponse<string>.FailureResponse("Already following this user.");
            }

            var follow = new UserFollow
            {
                FollowerId = followerId,
                FollowingId = followingId
            };

            await _followRepository.AddAsync(follow);

            await _followRepository.SaveChangesAsync();
            await _notificationService.CreateNotificationAsync(
    followingId,
    followerId,
    null,
    "FOLLOW",
    "started following you.");
            return ApiResponse<string>.SuccessResponse(
                "Followed successfully.",
                "Success");
        }

        public async Task<ApiResponse<string>> UnfollowUserAsync(Guid followerId, Guid followingId)
        {
            if (followerId == followingId)
            {
                return ApiResponse<string>.FailureResponse("You cannot unfollow yourself.");
            }

            var user = await _userRepository.GetByIdAsync(followingId);

            if (user == null)
            {
                return ApiResponse<string>.FailureResponse("User not found.");
            }

            var follow = await _followRepository.GetFollowAsync(followerId, followingId);

            if (follow == null)
            {
                return ApiResponse<string>.FailureResponse("You are not following this user.");
            }

            await _followRepository.RemoveAsync(follow);

            await _followRepository.SaveChangesAsync();

            return ApiResponse<string>.SuccessResponse(
                "Unfollowed successfully.",
                "Success");
        }
        public async Task<ApiResponse<List<FollowerResponse>>> GetFollowersAsync(Guid userId)
        {
            var followers = await _followRepository.GetFollowersAsync(userId);

            var result = followers.Select(x => new FollowerResponse
            {
                Id = x.Follower.Id,
                FirstName = x.Follower.FirstName,
                LastName = x.Follower.LastName,
                Username = x.Follower.Username,
                ProfileImageUrl = x.Follower.ProfileImageUrl,
                IsVerified = x.Follower.IsVerified
            }).ToList();

            return ApiResponse<List<FollowerResponse>>
                .SuccessResponse(result, "Followers fetched successfully.");
        }
        public async Task<ApiResponse<List<FollowerResponse>>> GetFollowingAsync(Guid userId)
        {
            var following = await _followRepository.GetFollowingAsync(userId);

            var result = following.Select(x => new FollowerResponse
            {
                Id = x.Following.Id,
                FirstName = x.Following.FirstName,
                LastName = x.Following.LastName,
                Username = x.Following.Username,
                ProfileImageUrl = x.Following.ProfileImageUrl,
                IsVerified = x.Following.IsVerified
            }).ToList();

            return ApiResponse<List<FollowerResponse>>
                .SuccessResponse(result, "Following fetched successfully.");
        }
        public async Task<ApiResponse<bool>> IsFollowingAsync(Guid followerId, Guid followingId)
        {
            var result = await _followRepository.IsFollowingAsync(followerId, followingId);

            return ApiResponse<bool>.SuccessResponse(result, "Status fetched successfully.");
        }
        public async Task<ApiResponse<FollowCountResponse>> GetFollowCountAsync(Guid userId)
        {
            var followers = await _followRepository.GetFollowersCountAsync(userId);

            var following = await _followRepository.GetFollowingCountAsync(userId);

            var result = new FollowCountResponse
            {
                Followers = followers,
                Following = following
            };

            return ApiResponse<FollowCountResponse>
                .SuccessResponse(result, "Counts fetched successfully.");
        }

    }
}
