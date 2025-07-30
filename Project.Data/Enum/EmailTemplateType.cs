using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Data.Enum
{
    public enum EmailTemplateType
    {
        ORGANIZATION_INVITATION = 1,
        PASSWORD_RESET = 2,
        WELCOME_EMAIL = 3,
        DOCUMENT_SHARED = 4,
        DOCUMENT_APPROVED = 5,
        DOCUMENT_REJECTED = 6,
        SYSTEM_NOTIFICATION = 7,
        CUSTOM = 99
    }
}
