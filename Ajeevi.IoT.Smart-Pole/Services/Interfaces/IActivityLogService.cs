using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.Services.Interfaces
{
    public interface IActivityLogService
    {
        Task<tbl_Activity_Log> LogLoginAsync(ActivityLogDto log);
        Task<tbl_Activity_Log1> AnyActivityLogs(ActivityLogDto1 log);
        Task<PagedResponse<tbl_Activity_Log1>> GetAllActivityLogsAsync(int pageNumber, int pageSize);
        Task<PagedResponse<tbl_Activity_Log>> GetActivityLogsAsync(int pageNumber, int pageSize, string role, long userId);
        Task<bool> RemoveAllActivitiesAsync(string role);
    }
}
