using Ajeevi.IoT.Smart_Pole.Data;
using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Models;
using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Ajeevi.IoT.Smart_Pole.Services
{
    public class ScheduleService : IScheduleService
    {
        private readonly ApplicationDBContext _context;
        private readonly ILogger<CronjobService> _logger;

        public ScheduleService(ApplicationDBContext context, ILogger<CronjobService> logger)
        {
            _context = context;
            _logger = logger;

        }

        public async Task<tbl_Schedule> AddScheduleAsync(ScheduleDto scheduleDto, string role, long userId)
        {
            try
            {
                if (role != "ADMIN" && role != "MASTER")
                {
                    throw new UnauthorizedAccessException("Permission Denied");
                }

                var schedule = new tbl_Schedule
                {
                    Id = Tools.GenerateId(),
                    Name = scheduleDto.Name,
                    //VMD_Id = scheduleDto.VMD_Id,
                    TempId = scheduleDto.TempId,

                    // Professional Fields
                    StartDateTime = scheduleDto.StartDateTime,
                    EndDateTime = scheduleDto.EndDateTime,
                    IsStarted = false,
                    IsCompleted = false,

                    Status = scheduleDto.Status,
                    ReDate = DateTime.UtcNow,
                    CreatedBy = userId
                };

                _context.tbl_Schedules.Add(schedule);
                foreach (var deviceId in scheduleDto.DeviceIds)
                {
                    var map = new tbl_Schedule_Device
                    {
                        Id = Tools.GenerateId(),
                        ScheduleId = schedule.Id,
                        DeviceId = deviceId
                    };

                    _context.tbl_Schedule_Devices.Add(map);
                }
                await _context.SaveChangesAsync();

                return schedule;
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding schedule: " + ex.ToString());
            }
        }

        //public async Task<List<tbl_Schedule>> GetSchedulesAsync()
        //{
        //    try
        //    {
        //        return await _context.tbl_Schedules.ToListAsync();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error retrieving schedules: " + ex.ToString());
        //    }
        //}

        public async Task<List<tbl_Schedule>> GetSchedulesAsync(string role, long userId)
        {
            try
            {
                if (role == "MASTER" || role == "ADMIN")
                {
                    return await _context.tbl_Schedules.ToListAsync();
                }

                return await _context.tbl_Schedules
                    .Where(x => x.CreatedBy == userId)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving schedules: " + ex.ToString());
            }
        }

        public async Task<tbl_Schedule?> GetScheduleByIdAsync(long id)
        {
            try
            {
                return await _context.tbl_Schedules.FindAsync(id);
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving schedule by Id: " + ex.ToString());
            }
        }

        public async Task UpdateScheduleAsync(long id, ScheduleDto scheduleDto, string role)
        {
            try
            {
                if (role != "ADMIN" && role != "MASTER")
                {
                    throw new UnauthorizedAccessException("Permission Denied");
                }

                var schedule = await GetScheduleByIdAsync(id);

                if (schedule == null)
                {
                    throw new Exception($"Schedule Id {id} not correct");
                }

                schedule.Name = scheduleDto.Name;
                //schedule.VMD_Id = scheduleDto.VMD_Id;
                schedule.TempId = scheduleDto.TempId;

                // Professional Fields Update
                schedule.StartDateTime = scheduleDto.StartDateTime;
                schedule.EndDateTime = scheduleDto.EndDateTime;

                // Reset execution flags on update
                schedule.IsStarted = false;
                schedule.IsCompleted = false;

                schedule.Status = scheduleDto.Status;
                schedule.ReDate = DateTime.UtcNow;

                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating schedule: " + ex.ToString());
            }
        }

        public async Task DeleteScheduleAsync(long id, string role)
        {
            try
            {
                if (role != "ADMIN" && role != "MASTER")
                {
                    throw new UnauthorizedAccessException("Permission Denied");
                }

                var schedule = await GetScheduleByIdAsync(id);

                if (schedule == null)
                {
                    throw new Exception($"Schedule Id {id} not correct");
                }

                _context.tbl_Schedules.Remove(schedule);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting schedule: " + ex.ToString());
            }
        }
    }
}