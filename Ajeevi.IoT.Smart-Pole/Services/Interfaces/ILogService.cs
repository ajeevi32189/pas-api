using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.Services.Interfaces
{
    public interface ILogService
    {
        Task<PagedResponse<dynamic>> GetLogListAsync(int pageNumber, int pageSize, long? vmd_id, string? search);
    }
}
