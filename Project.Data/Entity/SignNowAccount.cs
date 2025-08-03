using Microsoft.Identity.Client;
using Project.Data.Abstractions.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Entity
{
    public class SignNowAccount : EntityAuditBase<int>
    {
        public int OrganizationId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string AuthorizationCode { get; set; }
    }
}
