using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgroExport.Domain.Entities
{
    public class PasswordResetCode
    {
        public int Id { get; set; }

        public string Email { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;

        public DateTime Expiration { get; set; }

        public bool Verified { get; set; } = false;

        public bool Used { get; set; } = false;
    }
}
