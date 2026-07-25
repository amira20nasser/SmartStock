using SmartStock.Domain.Constants;
using SmartStock.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartStock.Application.Abstractions
{
    public interface IUserApprovalService
    {
        Task GetPendingUsers();
        Task UpdateStatus(int userId, AccountStatus accountStatus, string? reason = null);
    }
}
