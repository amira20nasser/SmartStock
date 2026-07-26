using System;
using System.Collections.Generic;
using System.Text;

namespace SmartStock.Domain.Constants
{
    public class Roles
    {
        public const string User = "User";
        public const string Admin = "Admin";
        public const string WarehouseManager = "WarehouseManager";
        public const string WarehouseStaff = "WarehouseStaff";

        public static readonly IReadOnlySet<string> All = new HashSet<string>(StringComparer.Ordinal)
        {
            Admin,
            WarehouseManager,
            WarehouseStaff,
            User
        };
    }
}
