using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.Services.Interfaces
{
    public interface IScheduleService
    {
        Task<tbl_Schedule> AddScheduleAsync(ScheduleDto scheduleDto, string role, long userId);
        Task<List<tbl_Schedule>> GetSchedulesAsync(string role, long userId);
        Task<tbl_Schedule?> GetScheduleByIdAsync(long id);
        Task UpdateScheduleAsync(long id, ScheduleDto scheduleDto, string role);
        Task DeleteScheduleAsync(long id, string role);
    }
}
