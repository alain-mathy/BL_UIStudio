using System;
using System.Collections.Generic;
using System.Text;

namespace BL_UIStudio.Shared.Interfaces
{
    public interface ILivePreviewClient
    {
        Task<Guid> PreparePreviewAsync(string razorCode);
    }
}
