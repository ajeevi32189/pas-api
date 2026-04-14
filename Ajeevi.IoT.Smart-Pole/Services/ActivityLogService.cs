using Ajeevi.IoT.Smart_Pole.Data;
using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Models;
using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.Services
{
    public class ActivityLogService : IActivityLogService
    {
        private readonly ApplicationDBContext _context;
        public ActivityLogService(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<tbl_Activity_Log1> AnyActivityLogs(ActivityLogDto1 log)
        {
            try
            {
                var activityLog = new tbl_Activity_Log1
                {
                    Id = Tools.GenerateId(),
                    UserId = log.UserId,
                    UserName = log.UserName,
                    ActionType = log.ActionType,
                    Description = log.Description,
                    OldValues = log.OldValues,
                    NewValues = log.NewValues,
                    AffectedColumns = log.AffectedColumns,
                    IpAddress = log.IpAddress,
                    UserAgent = log.UserAgent,
                    Latitude = log.Latitude,
                    Longitude = log.Longitude,
                    ModuleName = log.ModuleName,
                    CreatedAt = log.CreatedAt
                };
                await _context.tbl_Activity_Logs1.AddAsync(activityLog);
                await _context.SaveChangesAsync();
                return activityLog;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error logging activity: {ex.Message}");
                throw;
            }
        }

        public async Task<PagedResponse<tbl_Activity_Log>> GetActivityLogsAsync(int pageNumber, int pageSize, string role, long userId)
        {
            var logs = await _context.tbl_Activity_Logs
                .OrderByDescending(log => log.LoginTime)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
            var totalRecords = await _context.tbl_Activity_Logs.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            return new PagedResponse<tbl_Activity_Log>
            {
                TotalRecords = totalRecords,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = totalPages,
                Data = logs
            };
        }

        public async Task<PagedResponse<tbl_Activity_Log1>> GetAllActivityLogsAsync(int pageNumber, int pageSize)
        {
            try
            {
                var logs = await _context.tbl_Activity_Logs1
                    .OrderByDescending(log => log.CreatedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                var totalRecords = await _context.tbl_Activity_Logs1.CountAsync();
                var totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
                return new PagedResponse<tbl_Activity_Log1>
                {
                    TotalRecords = totalRecords,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalPages = totalPages,
                    Data = logs
                };
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public async Task<tbl_Activity_Log> LogLoginAsync(ActivityLogDto log)
        {
            try
            {
                var activityLog = new tbl_Activity_Log
                {
                    Id = Tools.GenerateId(),
                    UserId = log.UserId,
                    Username = log.Username,
                    LoginStatus = log.LoginStatus,
                    FailureReason = log.FailureReason,
                    LoginTime = log.LoginTime,
                    LogoutTime = log.LogoutTime,
                    IpAddress = log.IpAddress,
                    Latitude = log.Latitude,
                    Longitude = log.Longitude,
                };
                await _context.tbl_Activity_Logs.AddAsync(activityLog);
                await _context.SaveChangesAsync();
                return activityLog;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error logging activity: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> RemoveAllActivitiesAsync(string role)
        {
            try
            {
                if (role != "MASTER" && role != "ADMIN")
                {
                    throw new UnauthorizedAccessException("Permission Denied.");
                }
                _context.tbl_Activity_Logs.RemoveRange(_context.tbl_Activity_Logs);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}