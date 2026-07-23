using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartStock.Application.Abstractions.Identity;
using SmartStock.Application.Abstractions.Services.Auth;
using SmartStock.Application.DTOs.Auth;
using SmartStock.Domain.Constants;
using SmartStock.Domain.Entities.Auth;
using SmartStock.Domain.Enums;
using SmartStock.Domain.Repo;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text;

namespace SmartStock.Application.Services.Auth
{
    public class SetupService(IIdentityService identityService,IUnitOfWork unitOfWork, IMapper mapper) : ISetupService
    {
        public async Task<bool> RequireSetupAsync()
        {
            var users = await identityService.GetUsers();
            var userCount = users?.Count() ?? 0;
            return userCount == 0;
        }

        public async Task<AuthResponse> TryCreateFirstAdminAsync(RegisterRequest request)
        {
            await unitOfWork.BeginTransactionAsync();
            try
            {
                var userCount = (await identityService.GetUsers())?.Count() ?? 0;
                if (userCount > 0)
                {
                    await unitOfWork.RollbackTransactionAsync();
                    throw new ValidationException("An admin account already exists. Registration is closed.");
                }

                var user = new ApplicationUser
                {
                    UserName = request.Username,
                    Email = request.Email,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    AccountStatus = AccountStatus.Active
                };

                var result = await identityService.CreateUserAsync(user, request.Password);
                if (!result.Succeeded)
                {
                    await unitOfWork.RollbackTransactionAsync();
                    var errors = string.Join("; ", result.Errors.Select(e => e.Description));
                    throw new ValidationException($"Failed to create user: {errors}");
                }

                var roleResult = await identityService.AddToRoleAsync(user, Roles.Admin);
                if (!roleResult.Succeeded)
                {
                    await unitOfWork.RollbackTransactionAsync();
                    throw new ValidationException("Failed to assign admin role to the new user.");
                }

                await unitOfWork.CommitTransactionAsync();

                var roles = await identityService.GetRolesAsync(user);
                var response = mapper.Map<AuthResponse>(user);
                response.Roles = roles;
                return response;
            }
            catch
            {
                // Catches anything unexpected (mapper, GetRolesAsync, etc.) that
                // isn't already rolled back above, so the transaction never leaks open.
                await unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }
    }
}
