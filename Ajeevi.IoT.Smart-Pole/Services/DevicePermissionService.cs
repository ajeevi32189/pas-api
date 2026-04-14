using Ajeevi.IoT.Smart_Pole.Data;
using Ajeevi.IoT.Smart_Pole.Models;
using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using Azure.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.Services
{
    public class DevicePermissionService : IDevicePermissionService
    {
        private readonly ApplicationDBContext _applicationDbContext;

        public DevicePermissionService(ApplicationDBContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        public async Task<string> AddDevicePermissionAsync(tbl_DevicePermission devicePermission, string role)
        {
            try
            {
                if (role != "ADMIN" && role != "MASTER")
                {
                    return "Unauthorized to add device permissions.";
                }
                var permission = new tbl_DevicePermission
                {
                    Id = Tools.GenerateId(),
                    UserId = devicePermission.UserId,
                    DeviceId = devicePermission.DeviceId,
                    CanEdit = devicePermission.CanEdit,
                    CanDelete = devicePermission.CanDelete,
                    CanView = devicePermission.CanView,
                    RegDate = DateTime.Now
                };
                await _applicationDbContext.tbl_DevicePermissions.AddAsync(permission);
                await _applicationDbContext.SaveChangesAsync();
                return "Permission added to device successfully.";
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding permission to device", ex);
            }
        }

        public async Task<string> GetDevicePermissionAsync(int userId)
        {
            try
            {
                var devicePermissions = await _applicationDbContext.tbl_DevicePermissions
                    .Where(up => up.UserId == userId)
                    .Select(up => new
                    {
                        up.UserId,
                        up.DeviceId,
                        DeviceName = _applicationDbContext.tbl_Devices
                            .Where(d => d.Id == up.DeviceId)
                            .Select(d => d.Name).FirstOrDefault(),
                        up.CanEdit,
                        up.CanDelete,
                        up.CanView
                    })
                    .ToListAsync();
                if (devicePermissions.Any())
                {
                    StringBuilder result = new StringBuilder();
                    foreach (var permission in devicePermissions)
                    {
                        result.AppendLine($"Device ID: {permission.DeviceId}, Device Name: {permission.DeviceName}");
                    }
                    return result.ToString();
                }
                return "No permissions found for the device.";
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving device permissions", ex);
            }
        }

        public async Task<string> RemoveDevicePermissionAsync(long devicePermissionId)
        {
            try
            {
                var devicePermission = await _applicationDbContext.tbl_DevicePermissions.Where(dp => dp.Id == devicePermissionId).FirstOrDefaultAsync();
                if (devicePermission != null)
                {
                    _applicationDbContext.tbl_DevicePermissions.Remove(devicePermission);
                    await _applicationDbContext.SaveChangesAsync();
                    return "Permission removed from device successfully.";
                }
                return "Device permission not found.";
            }
            catch (Exception ex)
            {
                throw new Exception("Error removing permission from device", ex);
            }
        }

        public async Task<dynamic> GetAllDevicePermission()
        {
            try
            {
                var devicePermissions = await _applicationDbContext.tbl_DevicePermissions
                    .Select(up => new
                    {
                        up.Id,
                        up.UserId,
                        UsernamePasswordCredential = _applicationDbContext.tbl_Users
                            .Where(u => u.Id == up.UserId)
                            .Select(u => u.UserName).FirstOrDefault(),
                        up.DeviceId,
                        DeviceName = _applicationDbContext.tbl_Devices
                            .Where(d => d.Id == up.DeviceId)
                            .Select(d => d.Name).FirstOrDefault(),
                        up.CanEdit,
                        up.CanDelete,
                        up.CanView
                    })
                    .ToListAsync();
                return devicePermissions;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving all device permissions", ex);
            }
        }
    }
}