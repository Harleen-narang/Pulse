using Pulse.Application.Common;
using Pulse.Application.DTOs.Auth;
using Pulse.Application.Interfaces;
using Pulse.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pulse.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IRefreshTokenService _refreshTokenService;
        public AuthService(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IJwtTokenService jwtTokenService,
    IRefreshTokenRepository refreshTokenRepository,
    IRefreshTokenService refreshTokenService)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _jwtTokenService = jwtTokenService; 
            _refreshTokenRepository = refreshTokenRepository;
            _refreshTokenService = refreshTokenService;
        }

        public async Task<ApiResponse<RegisterResponse>> RegisterAsync(RegisterRequest request)
        {
            var existingEmail = await _userRepository.GetByEmailAsync(request.Email);

            if (existingEmail != null)
            {
                return ApiResponse<RegisterResponse>.FailureResponse("Email already exists.");
            }

            var existingUsername = await _userRepository.GetByUsernameAsync(request.Username);

            if (existingUsername != null)
            {
                return ApiResponse<RegisterResponse>.FailureResponse("Username already exists.");
            }

            if (request.Password != request.ConfirmPassword)
            {
                return ApiResponse<RegisterResponse>.FailureResponse("Passwords do not match.");
            }

            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Username = request.Username,
                Email = request.Email,
                PasswordHash = _passwordHasher.Hash(request.Password)
            };

            await _userRepository.AddAsync(user);

            await _userRepository.SaveChangesAsync();

            var response = new RegisterResponse
            {
                UserId = user.Id,
                Username = user.Username,
                Email = user.Email,
                Message = "Registration Successful"
            };

            return ApiResponse<RegisterResponse>.SuccessResponse(response, "User Registered Successfully");
        }

        public async Task<ApiResponse<LoginResponse>> LoginAsync(LoginRequest request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);

            if (user == null)
            {
                return ApiResponse<LoginResponse>.FailureResponse("Invalid email or password.");
            }

            bool isPasswordValid = _passwordHasher.Verify(user.PasswordHash, request.Password);

            if (!isPasswordValid)
            {
                return ApiResponse<LoginResponse>.FailureResponse("Invalid email or password.");
            }
            var token = _jwtTokenService.GenerateToken(user);
            var refreshToken = _refreshTokenService.GenerateRefreshToken();
            var refreshTokenEntity = new RefreshToken
            {
                Id = Guid.NewGuid(),
                Token = refreshToken,
                UserId = user.Id,
                Created = DateTime.UtcNow,
                Expires = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            };
            await _refreshTokenRepository.AddAsync(refreshTokenEntity);
            await _refreshTokenRepository.SaveChangesAsync();
            var response = new LoginResponse
            {
                UserId = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Username = user.Username,
                Email = user.Email,
                Token = token,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(60),
                Message = "Login Successful"
            };


            return ApiResponse<LoginResponse>.SuccessResponse(response, "Login Successful");
        }

        public async Task<ApiResponse<LoginResponse>> RefreshTokenAsync(RefreshTokenRequest request)
        {
            var storedToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken);

            if (storedToken == null)
            {
                return ApiResponse<LoginResponse>.FailureResponse("Invalid refresh token.");
            }

            if (storedToken.IsRevoked)
            {
                return ApiResponse<LoginResponse>.FailureResponse("Refresh token has been revoked.");
            }

            if (storedToken.Expires <= DateTime.UtcNow)
            {
                return ApiResponse<LoginResponse>.FailureResponse("Refresh token has expired.");
            }

            // Revoke old token
            storedToken.IsRevoked = true;
            storedToken.Revoked = DateTime.UtcNow;

            await _refreshTokenRepository.UpdateAsync(storedToken);

            // Generate new JWT
            var accessToken = _jwtTokenService.GenerateToken(storedToken.User);

            // Generate new Refresh Token
            var newRefreshToken = _refreshTokenService.GenerateRefreshToken();

            var refreshTokenEntity = new RefreshToken
            {
                Id = Guid.NewGuid(),
                Token = newRefreshToken,
                UserId = storedToken.UserId,
                Created = DateTime.UtcNow,
                Expires = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            };

            await _refreshTokenRepository.AddAsync(refreshTokenEntity);

            await _refreshTokenRepository.SaveChangesAsync();

            var response = new LoginResponse
            {
                UserId = storedToken.User.Id,
                FirstName = storedToken.User.FirstName,
                LastName = storedToken.User.LastName,
                Username = storedToken.User.Username,
                Email = storedToken.User.Email,
                Token = accessToken,
                RefreshToken = newRefreshToken,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                Message = "Token refreshed successfully."
            };

            return ApiResponse<LoginResponse>.SuccessResponse(response, "Token refreshed successfully.");
        }

        public async Task<ApiResponse<string>> LogoutAsync(LogoutRequest request)
        {
            var refreshToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken);

            if (refreshToken == null)
            {
                return ApiResponse<string>.FailureResponse("Invalid refresh token.");
            }

            if (refreshToken.IsRevoked)
            {
                return ApiResponse<string>.FailureResponse("Refresh token already revoked.");
            }

            refreshToken.IsRevoked = true;
            refreshToken.Revoked = DateTime.UtcNow;

            await _refreshTokenRepository.UpdateAsync(refreshToken);
            await _refreshTokenRepository.SaveChangesAsync();

            return ApiResponse<string>.SuccessResponse("Logged out successfully.", "Logout Successful");
        }
    }
}
