using System;
using System.Collections.Generic;
using System.Text;

namespace SmartStock.Application.Settings
{
    public class JWTOptions
    {
        public string Key { get; set; }
        public string Issuer { get; set; }
        public string Audience { get; set; }
        public int DurationInDays { get; set; }
    }
}
