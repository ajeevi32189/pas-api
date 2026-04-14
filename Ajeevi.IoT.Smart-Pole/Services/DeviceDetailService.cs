using Ajeevi.IoT.Smart_Pole.Data;
using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Models;
using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.Services
{
    public class DeviceDetailService : IDeviceDetailService
    {
        private readonly ApplicationDBContext _applicationDBContext;

        public DeviceDetailService(ApplicationDBContext applicationDBContext)
        {
            _applicationDBContext = applicationDBContext;
        }

        public async Task<string> UpdateHTMLContent(long deviceId, string content, string role)
        {
            if (role != "MASTER" && role != "ADMIN")
            {
                return "Permission Denied.";
            }
            var dtdata = _applicationDBContext.tbl_Devices.Find(deviceId);
            if (dtdata == null)
            {
                return "Invalid deviceId";
            }

            if (string.IsNullOrEmpty(dtdata.Template))
            {
                return "Template not found for the device.";
            }
            else
            {
                if (!dtdata.Template.Contains("**VMDCONTENT**") && !dtdata.Template.Contains("**KIOSKCONTENT**"))
                {
                    return "Template does not contain required placeholders.";
                }
            }

            string Sanitize(string input) => Path.GetFileNameWithoutExtension(input);

            var deviceType = Sanitize(dtdata.DeviceType);
            var deviceCode = Sanitize(dtdata.DeviceCode);
            var directoryPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", deviceType);
            var filePath = Path.Combine(directoryPath, $"{deviceCode}.html");

            Directory.CreateDirectory(directoryPath);

            string updatedContent = dtdata.Template;

            if (dtdata.Template.Contains("**VMDCONTENT**"))
            {
                updatedContent = updatedContent.Replace("**VMDCONTENT**", content);
            }
            if (dtdata.Template.Contains("**KIOSKCONTENT**"))
            {
                updatedContent = updatedContent.Replace("**KIOSKCONTENT**", content);
            }
            if (dtdata.Template.Contains("**DARK**"))
            {
                updatedContent = updatedContent.Replace("**DARK**", dtdata.Brightness.ToString());
            }

            await File.WriteAllTextAsync(filePath, updatedContent);
            return "OK";
        }

        public async Task<tbl_Device_Detail> AddDeviceDetailAsync(tbl_DeviceDtos deviceDetail, string role, long userId)
        {
            if (role != "MASTER" && role != "ADMIN")
            {
                throw new UnauthorizedAccessException("Permission Denied.");
            }
            var newDeviceDetail = new tbl_Device_Detail
            {
                Id = Tools.GenerateId(),
                DeviceId = deviceDetail.DeviceId,
                UserId = userId,
                DeviceCode = deviceDetail.DeviceCode,
                DeviceData = deviceDetail.DeviceData,
                Status = deviceDetail.Status,
                RegDate = DateTime.Now
            };
            _applicationDBContext.tbl_Device_Details.AddAsync(newDeviceDetail);
            await _applicationDBContext.SaveChangesAsync();
            return newDeviceDetail;
        }

        public async Task<bool> DeleteDeviceDetailAsync(long id, string role)
        {
            if (role != "MASTER" && role != "ADMIN")
            {
                throw new UnauthorizedAccessException("Permission Denied.");
            }
            var deviceDetail = await _applicationDBContext.tbl_Device_Details.FirstOrDefaultAsync(d => d.Id == id);
            if (deviceDetail == null)
            {
                throw new KeyNotFoundException($"Device detail with ID {id} not found.");
            }
            deviceDetail.Status = false;
            _applicationDBContext.tbl_Device_Details.Update(deviceDetail);
            return await _applicationDBContext.SaveChangesAsync() > 0;
        }

        public async Task<List<tbl_Device_Detail>> GetAllDeviceDetailsAsync(string role, long userId)
        {
            var deviceDetails = await _applicationDBContext.tbl_Device_Details
                .Where(x => x.Status == true)
                .OrderByDescending(x => x.RegDate)
                .ToListAsync();
            if (role != "MASTER" && role != "ADMIN")
            {
                var userDeviceIds = from d in _applicationDBContext.tbl_Devices
                                    join dd in _applicationDBContext.tbl_Device_Details on d.Id equals dd.DeviceId
                                    join dp in _applicationDBContext.tbl_DevicePermissions on userId equals dp.UserId
                                    where dp.DeviceId == d.Id
                                    select dd;
            }
            return deviceDetails;
        }

        public async Task<tbl_Device_Detail> GetDeviceDetailByIdAsync(long id)
        {
            var deviceDetail = await _applicationDBContext.tbl_Device_Details.Where(x => x.Status == true).FirstOrDefaultAsync(d => d.Id == id);
            if (deviceDetail == null)
            {
                throw new KeyNotFoundException($"Device detail with ID {id} not found.");
            }
            return deviceDetail;
        }

        public async Task<List<DeviceDetailDto>> GetDeviceDetailByDeviceTypeAsync(string deviceType, string role, long userId)
        {
            var deviceDetails = from d in _applicationDBContext.tbl_Device_Details
                                where d.Status == true
                                join a in _applicationDBContext.tbl_Addresses
                                on d.DeviceId equals a.ModuleId
                                join dev in _applicationDBContext.tbl_Devices
                                on d.DeviceId equals dev.Id
                                where dev.DeviceType == deviceType
                                join u in _applicationDBContext.tbl_Users
                                on d.UserId equals u.Id into userJoin from u in userJoin.DefaultIfEmpty()
                                select new
                                {
                                    d.Id,
                                    d.DeviceId,
                                    Username = u.UserName ?? string.Empty,
                                    d.DeviceCode,
                                    d.DeviceData,
                                    d.Status,
                                    d.RegDate,
                                    Latitude = a.Latitude ?? 0,
                                    Longitude = a.Longitude ?? 0,
                                    Address = a.Address ?? string.Empty,
                                    Street = a.Street ?? string.Empty,
                                    Landmark = a.Landmark ?? string.Empty,
                                    State = a.State ?? string.Empty,
                                    City = a.City ?? string.Empty,
                                    PinCode = a.PinCode ?? 0
                                };

            if (role != "MASTER" && role != "ADMIN")
            {
                deviceDetails = from dd in deviceDetails
                                join dp in _applicationDBContext.tbl_DevicePermissions on dd.DeviceId equals dp.DeviceId
                                where dp.UserId == userId
                                select dd;
            }

            var deviceDetailList = await deviceDetails.OrderByDescending(o => o.Id).ToListAsync();
            if (deviceDetailList == null || !deviceDetailList.Any())
            {
                throw new KeyNotFoundException($"No device details found for device type {deviceType}.");
            }
            return deviceDetailList.Select(d => new DeviceDetailDto
            {
                Id = d.Id,
                DeviceId = d.DeviceId,
                Username = d.Username,
                DeviceCode = d.DeviceCode,
                DeviceData = d.DeviceData,
                Status = d.Status,
                RegDate = d.RegDate,
                Latitude = d.Latitude,
                Longitude = d.Longitude,
                Address = d.Address,
                Street = d.Street,
                Landmark = d.Landmark,
                State = d.State,
                City = d.City,
                PinCode = d.PinCode
            }).ToList();
        }

        public async Task<List<DeviceDetailDto>> GetDeviceDetailByDeviceTypePAsync(long userId)
        {
            try
            {

                var assignedDeviceIds = await _applicationDBContext.tbl_DevicePermissions
                                        .Where(p => p.UserId == userId)
                                        .Select(p => p.DeviceId)
                                        .ToListAsync();

                var deviceDetails = await (
                    from d in _applicationDBContext.tbl_Devices
                    where !assignedDeviceIds.Contains(d.Id)
                    join dd in _applicationDBContext.tbl_Device_Details
                        on d.Id equals dd.DeviceId into deviceDetailJoin
                    from dd in deviceDetailJoin.DefaultIfEmpty()
                    join a in _applicationDBContext.tbl_Addresses
                        on d.Id equals a.ModuleId into addressJoin
                    from a in addressJoin.DefaultIfEmpty()
                    select new DeviceDetailDto
                    {
                        Id = dd != null ? dd.Id : 0,
                        DeviceId = d.Id,
                        DeviceCode = dd != null ? dd.DeviceCode : string.Empty,
                        DeviceData = dd != null ? dd.DeviceData : string.Empty,
                        Status = dd != null && dd.Status,
                        RegDate = dd != null ? dd.RegDate : DateTime.Now,
                        Latitude = a != null ? a.Latitude ?? 0 : 0,
                        Longitude = a != null ? a.Longitude ?? 0 : 0,
                        Address = a != null ? a.Address ?? string.Empty : string.Empty,
                        Street = a != null ? a.Street ?? string.Empty : string.Empty,
                        Landmark = a != null ? a.Landmark ?? string.Empty : string.Empty,
                        State = a != null ? a.State ?? string.Empty : string.Empty,
                        City = a != null ? a.City ?? string.Empty : string.Empty,
                        PinCode = a != null ? a.PinCode ?? 0 : 0
                    }).ToListAsync();

                var result = deviceDetails.OrderByDescending(x => x.RegDate).ToList();

                return result;

            }
            catch (Exception ex)
            {
                throw new Exception($"Error retrieving device details: {ex.Message}", ex);
            }
        }

        public async Task<tbl_Device_Detail> GetDeviceDetailByDeviceCodeAsync(string DeviceCode)
        {
            var deviceDetail = await _applicationDBContext.tbl_Device_Details.Where(w => w.DeviceCode == DeviceCode && w.Status == true).OrderByDescending(o => o.Id).FirstOrDefaultAsync();
            if (deviceDetail == null)
            {
                throw new KeyNotFoundException($"Device detail with ID {DeviceCode} not found.");
            }
            return deviceDetail;
        }

        public async Task<tbl_Device_Detail> UpdateDeviceDetailAsync(tbl_DeviceDtos deviceDetail, string role)
        {
            if (role != "MASTER" && role != "ADMIN")
            {
                throw new UnauthorizedAccessException("Permission Denied.");
            }
            var existingDeviceDetail = await _applicationDBContext.tbl_Device_Details.FirstOrDefaultAsync(d => d.Id == deviceDetail.Id && d.Status == true);
            if (existingDeviceDetail == null)
            {
                throw new KeyNotFoundException($"Device detail with ID {deviceDetail.Id} not found.");
            }
            existingDeviceDetail.DeviceId = deviceDetail.DeviceId;
            existingDeviceDetail.UserId = deviceDetail.UserId;
            existingDeviceDetail.DeviceCode = deviceDetail.DeviceCode;
            existingDeviceDetail.DeviceData = deviceDetail.DeviceData;
            existingDeviceDetail.Status = deviceDetail.Status;
            existingDeviceDetail.RegDate = DateTime.Now;
            _applicationDBContext.tbl_Device_Details.Update(existingDeviceDetail);
            await _applicationDBContext.SaveChangesAsync();
            return existingDeviceDetail;
        }

        public dynamic ExportData()
        {
            try
            {
                var devices = _applicationDBContext.tbl_Device_Details.ToList();
                return devices.Select(d => new
                {
                    d.Id,
                    d.DeviceCode,
                    d.DeviceId,
                    d.DeviceData,
                    d.Status,
                    d.RegDate
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error exporting device data: {ex.Message}", ex);
            }
        }

        public int ImportData(List<tbl_Device_Detail> data)
        {
            int icount = 0;
            if (data != null && data.Count() > 0)
            {
                foreach (var item in data)
                {
                    try
                    {
                        if (item.Id == 0)
                        {
                            item.Id = Tools.GenerateId();
                        }
                        _applicationDBContext.tbl_Device_Details.Add(item);
                        icount++;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.ToString());
                    }
                }
                _applicationDBContext.SaveChanges();
            }
            return icount;
        }
    }
}
