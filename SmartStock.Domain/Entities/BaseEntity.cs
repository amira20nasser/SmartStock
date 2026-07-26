using System;
using System.Collections.Generic;
using System.Text;

namespace SmartStock.Domain.Entities
{
    public class BaseEntity<TKey>
    {
        public Guid Id { get; set; }
        public DateTime CreatedAtUtc { get; set; }
    }
}
