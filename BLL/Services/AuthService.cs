using BLL.Contracts.Auth;
using BLL.Interfaces;
using Infrastructure.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Jwt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _repo;
        private readonly JwtTokenGenerator _jwt;
        private readonly IRefreshTokenRepository _refreshRepo;

        public AuthService(IUserRepository repo, JwtTokenGenerator jwt, IRefreshTokenRepository refreshRepo)
        {
            _repo = repo;
            _jwt = jwt;
            _refreshRepo = refreshRepo;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request)
        {
            var user = await _repo.GetByUsernameAsync(request.Username);
            if (user == null)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "Invalid username"
                };
            }

            if (!BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = "Invalid password"
                };
            }

            // Generate Access Token
            var accessToken = _jwt.GenerateToken(user);

            // Generate Refresh Token
            var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var refreshTokenEntity = new RefreshToken
            {
                UserId = user.Id,
                Token = refreshToken,
                Expires = DateTime.Now.AddDays(7),
                Created = DateTime.Now
            };

            // Save Refresh Token in DB
            await _refreshRepo.SaveAsync(refreshTokenEntity);

            return new LoginResponse
            {
                Success = true,
                Message = "Login successful",
                Username = user.Username,
                AccessToken = accessToken,
                RefreshToken = refreshToken
            };
        }

        //refresh token method
        public async Task<AuthResponse> RefreshTokenAsync(string refreshToken)
        {
            var tokenEntity = await _refreshRepo.GetAsync(refreshToken);
            if (tokenEntity == null)
            {
                return new AuthResponse
                {
                    Success = false,
                    Message = "Invalid refresh token"
                };
            }

            if (tokenEntity.Expires < DateTime.Now)
            {
                return new AuthResponse
                {
                    Success = false,
                    Message = "Refresh token expired"
                };
            }

            // Get the user
            var user = await _repo.GetByIdAsync(tokenEntity.UserId);

            // Revoke the old refresh token
            tokenEntity.Revoked = DateTime.Now;
            await _refreshRepo.RevokeAsync(tokenEntity);

            // Generate new tokens
            var newAccessToken = _jwt.GenerateToken(user);
            var newRefreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

            // Save new refresh token
            var newTokenEntity = new RefreshToken
            {
                UserId = user.Id,
                Token = newRefreshToken,
                Expires = DateTime.Now.AddDays(7),
                Created = DateTime.Now
            };

            await _refreshRepo.SaveAsync(newTokenEntity);

            return new AuthResponse
            {
                Success = true,
                Message = "Token refreshed successfully",
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            };
        }
    }
}