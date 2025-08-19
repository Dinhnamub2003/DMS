using Project.Model.Model.StamModel;
using Project.Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project.Service.Service.FileUploadManager
{
    public interface IStampFileService
    {
        Task<Result<bool>> StampTextAndOverwriteAsync(StampRequest req);
    }
}
