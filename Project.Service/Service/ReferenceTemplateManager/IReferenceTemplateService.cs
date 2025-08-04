using Project.Model.Model.ReferenceTemplateModel;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.ReferenceTemplateManager
{
    public interface IReferenceTemplateService
    {
        Task<Result<bool>> UpdateReferenceTemplateAsync(int trackingBookId, ReferenceTemplateUpdateModel referenceTemplateUpdate);
    }
}
