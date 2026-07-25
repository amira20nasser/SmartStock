using SmartStock.Application.Abstractions;
using SmartStock.Domain.Constants;
using SmartStock.Domain.Enums;
using SmartStock.Domain.Repo;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartStock.Application.Services
{
    public class UserApprovalService(IUnitOfWork unitOfWork) : IUserApprovalService
    {
     

        public Task GetPendingUsers()
        {
            throw new NotImplementedException();
        }

        public Task UpdateStatus(int userId, AccountStatus accountStatus, string? reason = null)
        {
            throw new NotImplementedException();
        }
    }
}
