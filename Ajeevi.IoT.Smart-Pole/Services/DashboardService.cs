using Ajeevi.IoT.Smart_Pole.Data;
using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Models;
using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDBContext _applicationDBContext;

        public DashboardService(ApplicationDBContext applicationDBContext)
        {
            _applicationDBContext = applicationDBContext;
        }

        public async Task<DeviceTypeCountDto> GetDashboardByTypeAsync(string deviceType, string role, long userId)
        {
            IQueryable<DeviceDt> query =
                from d in _applicationDBContext.tbl_Devices
                join a in _applicationDBContext.tbl_Addresses
                    on d.Id equals a.ModuleId
                where d.DeviceType == deviceType && d.Status == true && a.Status == true
                select new DeviceDt
                {
                    Id = d.Id,
                    Name = d.Name,
                    DeviceCode = d.DeviceCode ?? string.Empty,
                    Template = d.Template,
                    MACAddress = d.MACAddress,
                    IMEI = d.IMEI ?? string.Empty,
                    Brightness = d.Brightness ?? 0,
                    IPAddress = d.IPAddress ?? string.Empty,
                    DeviceStatus = d.DeviceStatus ?? string.Empty,
                    DeviceType = d.DeviceType ?? string.Empty,
                    LastUpdate = d.LastUpdate ?? DateTime.Now,
                    DeviceId = d.DeviceId ?? 0,
                    Status = d.Status,
                    RegDate = d.RegDate,
                    ModuleId = a.ModuleId,
                    Address = a.Address ?? string.Empty,
                    State = a.State ?? string.Empty,
                    City = a.City ?? string.Empty,
                    PinCode = a.PinCode ?? 0,
                    Latitude = a.Latitude ?? 0,
                    Longitude = a.Longitude ?? 0
                };

            if (role != "MASTER" && role != "ADMIN")
            {
                query =
                    from d in query
                    join p in _applicationDBContext.tbl_DevicePermissions
                        on d.Id equals p.DeviceId
                    where p.UserId == userId
                    select d;
            }

            var devices = await query.ToListAsync();

            var activeCount = devices.Count(d => d.DeviceStatus == "ONLINE");
            var inactiveCount = devices.Count(d => d.DeviceStatus == "OFFLINE");
            var totalCount = devices.Count;

            return new DeviceTypeCountDto
            {
                TotalCount = totalCount,
                ActiveCount = activeCount,
                InactiveCount = inactiveCount,
                Devices = devices
            };
        }
    }
}
