using Ajeevi.IoT.Smart_Pole.Data;
using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Models;
using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.Services
{
    public class LogService : ILogService
    {
        private readonly ApplicationDBContext _context;
        public LogService(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<PagedResponse<dynamic>> GetLogListAsync(int pageNumber, int pageSize, long? vmd_id, string? search)
        {
            try
            {
                var deviceDetails = from log in _context.tbl_Logs.AsNoTracking()
                                    join device in _context.tbl_Devices on log.VMD_Id equals device.Id into deviceGroup
                                    from device in deviceGroup.DefaultIfEmpty()
                                    join address in _context.tbl_Addresses on device.Id equals address.ModuleId into addressGroup
                                    from address in addressGroup.DefaultIfEmpty()
                                    select new
                                    {
                                        Id = log.Id,
                                        VMD_Id = log.VMD_Id,
                                        DeviceName = device != null ? device.Name : null,
                                        DeviceCode = device != null ? device.DeviceCode : null,
                                        Address = address != null ? address.Address : null,
                                        Latitude = address != null ? address.Latitude : null,
                                        Longitude = address != null ? address.Longitude : null,
                                        Status = log.Status,
                                        RegDate = log.RegDate
                                    };
                if (vmd_id.HasValue)
                {
                    deviceDetails = deviceDetails.Where(x => x.VMD_Id == vmd_id.Value);
                }

                if (!string.IsNullOrWhiteSpace(search))
                {
                    search = search.ToLower();

                    deviceDetails = deviceDetails.Where(x =>
                        (x.DeviceName != null && x.DeviceName.ToLower().Contains(search)) ||
                        (x.DeviceCode != null && x.DeviceCode.ToLower().Contains(search)) ||
                        (x.Address != null && x.Address.ToLower().Contains(search))
                    );
                }
                deviceDetails = deviceDetails.OrderByDescending(x => x.RegDate);
                var totalRecords = await deviceDetails.CountAsync();
                var logs = await deviceDetails.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
                var result = new PagedResponse<dynamic>
                {
                    TotalRecords = totalRecords,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize),
                    Data = logs
                };
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving logs: " + ex.Message);
            }
        }
    }
}
