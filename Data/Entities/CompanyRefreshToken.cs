using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Entities
{
    public class CompanyRefreshToken
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string RefreshToken { get; set; }
        public bool IsActive { get; set; }

        public virtual Company Company { get; set; }
    }
}
