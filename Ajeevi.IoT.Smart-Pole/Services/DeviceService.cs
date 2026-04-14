using Ajeevi.IoT.Smart_Pole.Data;
using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Models;
using Ajeevi.IoT.Smart_Pole.Services.Interfaces;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.Services
{
    public class DeviceService : IDeviceService
    {
        private readonly ApplicationDBContext _applicationDBContext;

        public DeviceService(ApplicationDBContext applicationDBContext)
        {
            _applicationDBContext = applicationDBContext;
        }

        //public async Task<PagedResponse<ScheduleResponseDto>> GetScheduleDetailsAsync(int pageNumber, int pageSize)
        //{
        //    try
        //    {
        //        var schedules = from tbls in _applicationDBContext.tbl_Schedules.AsNoTracking()
        //                        join tblv in _applicationDBContext.tbl_Devices.AsNoTracking()
        //                        on tbls.VMD_Id equals tblv.Id 
        //                        join tblt in _applicationDBContext.tbl_Templates.AsNoTracking()
        //                        on tbls.TempId equals tblt.Id into tblt_join
        //                        from tblt in tblt_join.DefaultIfEmpty()
        //                        join tbla in _applicationDBContext.tbl_Addresses.AsNoTracking()
        //                        on tblv.Id equals tbla.ModuleId into tbla_join
        //                        from tbla in tbla_join.DefaultIfEmpty()
        //                        select new ScheduleResponseDto
        //                        {
        //                            ScheduleName = tbla != null ? tbls.Name : "",
        //                            DeviceName = tbla != null ? tblv.Name : "",
        //                            TemplateName = tblv != null ? tblv.Name : "",
        //                            VMD_Id = tblv != null ? tblv.Id : 0,
        //                            TempId = tblt != null ? tblt.Id : 0,
        //                            DeviceId = tblv != null ? tblv.Id : 0,
        //                            Schedule_DateTime = tbls != null ? tbls.Schedule_DateTime : DateTime.Now,
        //                            DeviceCode = tblv != null ? tblv.DeviceCode : "",
        //                            Brightness = tblv != null ? tblv.Brightness : 0,
        //                            Template = tblv != null ? tblv.Template : "",
        //                            MACAddress = tblv != null ? tblv.MACAddress : "",
        //                            IMEI = tblv != null ? tblv.IMEI : "",
        //                            IPAddress = tblv != null ? tblv.IPAddress : "",
        //                            DeviceStatus = tblv != null ? tblv.DeviceStatus : "",
        //                            DeviceType = tblv != null ? tblv.DeviceType : "",
        //                            LastUpdate = tblv != null ? tblv.LastUpdate : DateTime.Now,
        //                            ModuleName = tbla != null ? tbla.ModuleName : "",
        //                            ModuleId = tbla != null ? tbla.ModuleId : 0,
        //                            Address = tbla != null ? tbla.Address : "",
        //                            Street = tbla != null ? tbla.Street : "",
        //                            Landmark = tbla != null ? tbla.Landmark : "",
        //                            State = tbla != null ? tbla.State : "",
        //                            City = tbla != null ? tbla.City : "",
        //                            PinCode = tbla != null ? tbla.PinCode : 0,
        //                            Latitude = tbla != null ? tbla.Latitude : 0,
        //                            Longitude = tbla != null ? tbla.Longitude : 0,
        //                            AddressType = tbla != null ? tbla.AddressType : "",
        //                            Contents = tblt != null ? tblt.Contents : "",
        //                            isUpdate = tbls != null ? tbls.isUpdate : true,
        //                            Status = tbls != null ? tbls.Status : true,
        //                        };
        //        var allScheduleDetails = await schedules.ToListAsync();
        //        var totalSchedules = allScheduleDetails.Count;
        //        var pagedScheduleDetails = allScheduleDetails.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
        //        return new PagedResponse<ScheduleResponseDto>
        //        {
        //            TotalRecords = totalSchedules,
        //            PageNumber = pageNumber,
        //            PageSize = pageSize,
        //            TotalPages = (int)Math.Ceiling((double)totalSchedules / pageSize),
        //            Data = pagedScheduleDetails
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error retrieving schedules: " + ex.ToString());
        //    }
        //}

        public async Task<PagedResponse<ScheduleResponseDto>> GetScheduleDetailsAsync(int pageNumber, int pageSize)
        {
            try
            {
                var schedules = from tbls in _applicationDBContext.tbl_Schedules.AsNoTracking()

                                join map in _applicationDBContext.tbl_Schedule_Devices.AsNoTracking()
                                    on tbls.Id equals map.ScheduleId

                                join tblv in _applicationDBContext.tbl_Devices.AsNoTracking()
                                    on map.DeviceId equals tblv.Id

                                join tblt in _applicationDBContext.tbl_Templates.AsNoTracking()
                                    on tbls.TempId equals tblt.Id into tblt_join
                                from tblt in tblt_join.DefaultIfEmpty()

                                join tbla in _applicationDBContext.tbl_Addresses.AsNoTracking()
                                    on tblv.Id equals tbla.ModuleId into tbla_join
                                from tbla in tbla_join.DefaultIfEmpty()

                                orderby tbls.Id descending

                                select new ScheduleResponseDto
                                {
                                    // Schedule Info
                                    Name = tbls.Name,
                                    TempId = tbls.TempId,
                                    StartDateTime = tbls.StartDateTime,
                                    EndDateTime = tbls.EndDateTime,
                                    IsStarted = tbls.IsStarted ?? false,
                                    IsCompleted = tbls.IsCompleted ?? false,
                                    Status = tbls.Status,
                                    ReDate = tbls.ReDate,

                                    // Device Info
                                    ScheduleName = tbls.Name,
                                    DeviceName = tblv.Name,
                                    TemplateName = tblt != null ? tblt.Name : "",
                                    DeviceId = tblv.Id,
                                    DeviceCode = tblv.DeviceCode,
                                    Brightness = tblv.Brightness,
                                    Template = tblv.Template,
                                    MACAddress = tblv.MACAddress,
                                    IMEI = tblv.IMEI,
                                    IPAddress = tblv.IPAddress,
                                    DeviceStatus = tblv.DeviceStatus,
                                    DeviceType = tblv.DeviceType,
                                    LastUpdate = tblv.LastUpdate,

                                    // Address Info
                                    ModuleName = tbla != null ? tbla.ModuleName : "",
                                    ModuleId = tbla != null ? tbla.ModuleId : 0,
                                    Address = tbla != null ? tbla.Address : "",
                                    Street = tbla != null ? tbla.Street : "",
                                    Landmark = tbla != null ? tbla.Landmark : "",
                                    State = tbla != null ? tbla.State : "",
                                    City = tbla != null ? tbla.City : "",
                                    PinCode = tbla != null ? tbla.PinCode : 0,
                                    Latitude = tbla != null ? tbla.Latitude : 0,
                                    Longitude = tbla != null ? tbla.Longitude : 0,
                                    AddressType = tbla != null ? tbla.AddressType : "",

                                    // Template Content
                                    Contents = tblt != null ? tblt.Contents : ""
                                };

                var allScheduleDetails = await schedules.ToListAsync();

                var totalSchedules = allScheduleDetails.Count;

                var pagedScheduleDetails = allScheduleDetails
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                return new PagedResponse<ScheduleResponseDto>
                {
                    TotalRecords = totalSchedules,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling((double)totalSchedules / pageSize),
                    Data = pagedScheduleDetails
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving schedules: " + ex.ToString());
            }
        }

        public async Task<dynamic?> GetAllDeviceDetails(int pageNumber, int pageSize)
        {
            try
            {
                var deviceList = await (from d in _applicationDBContext.tbl_Devices
                                        where d.Status == true
                                        join a in _applicationDBContext.tbl_Addresses.Where(x => x.Status == true)
                                            on d.Id equals a.ModuleId into addressJoin
                                        from a in addressJoin.DefaultIfEmpty()
                                        orderby d.Id descending
                                        select new
                                        {
                                            Id = d.Id,
                                            Name = d.Name,
                                            DeviceCode = d.DeviceCode ?? string.Empty,
                                            //Template = d.Template,
                                            ContentUrl = $"/VMD/{d.DeviceCode}.html",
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
                                            AddressId = a != null ? a.Id : 0,
                                            ModuleId = a != null ? a.ModuleId : 0,
                                            ModuleName = a != null ? a.ModuleName ?? string.Empty : string.Empty,
                                            Address = a != null ? a.Address ?? string.Empty : string.Empty,
                                            Street = a != null ? a.Street ?? string.Empty : string.Empty,
                                            Landmark = a != null ? a.Landmark ?? string.Empty : string.Empty,
                                            State = a != null ? a.State ?? string.Empty : string.Empty,
                                            City = a != null ? a.City ?? string.Empty : string.Empty,
                                            PinCode = a != null ? a.PinCode ?? 0 : 0,
                                            Latitude = a != null ? a.Latitude ?? 0 : 0,
                                            Longitude = a != null ? a.Longitude ?? 0 : 0,
                                            AddressType = a != null ? a.AddressType ?? string.Empty : string.Empty
                                        }).ToListAsync();

                var activeDevice = deviceList.Where(dd => dd.DeviceStatus == "ONLINE").Count();
                var inactiveDevice = deviceList.Where(dd => dd.DeviceStatus != "ONLINE").Count();
                var pagedDevices = deviceList.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
                return new
                {
                    TotalDevice = deviceList.Count,
                    ActiveDevice = activeDevice,
                    InactiveDevice = inactiveDevice,
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalPages = Math.Ceiling((double)deviceList.Count / pageSize),
                    Devices = pagedDevices
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving device details: " + ex.ToString());
            }
        }

        public async Task<CreateDeviceDto> AddDeviceAsync(CreateDeviceDto device, string role)
        {
            try
            {
                if (role != "MASTER" && role != "ADMIN")
                {
                    throw new UnauthorizedAccessException("Permission Denied.");
                }
                var newDevice = new tbl_Device
                {
                    Id = Tools.GenerateId(),
                    Name = device.Name,
                    DeviceCode = device.DeviceCode,
                    MACAddress = device.MACAddress,
                    Brightness = device.Brightness,
                    IMEI = device.IMEI,
                    Template = device.Template,
                    IPAddress = device.IPAddress,
                    DeviceStatus = device.DeviceStatus,
                    DeviceType = device.DeviceType,
                    LastUpdate = device.LastUpdate,
                    DeviceId = device.DeviceId,
                    Status = device.Status,
                    RegDate = DateTime.Now
                };

                try
                {
                    var wwwrootpath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "vmd");
                    if (!Directory.Exists(wwwrootpath))
                    {
                        Directory.CreateDirectory(wwwrootpath);
                    }
                    var filePath = Path.Combine(wwwrootpath, $"{newDevice.DeviceCode}.html");
                    await File.WriteAllTextAsync(filePath, newDevice.Template ?? string.Empty);
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error while saving device template: {ex.Message}", ex);
                }

                await _applicationDBContext.tbl_Devices.AddAsync(newDevice);

                var newAddress = new tbl_Address
                {
                    Id = Tools.GenerateId(),
                    ModuleName = device.ModuleName,
                    ModuleId = newDevice.Id,
                    Address = device.Address,
                    Street = device.Street,
                    Landmark = device.Landmark,
                    State = device.State,
                    City = device.City,
                    PinCode = device.PinCode,
                    Latitude = device.Latitude,
                    Longitude = device.Longitude,
                    AddressType = device.AddressType,
                    Status = device.Status,
                    RegDate = DateTime.Now
                };

                await _applicationDBContext.tbl_Addresses.AddAsync(newAddress);
                await _applicationDBContext.SaveChangesAsync();

                return new CreateDeviceDto
                {
                    Name = newDevice.Name,
                    DeviceCode = newDevice.DeviceCode,
                    MACAddress = newDevice.MACAddress,
                    IMEI = newDevice.IMEI,
                    Brightness = newDevice.Brightness,
                    Template = newDevice.Template,
                    IPAddress = newDevice.IPAddress,
                    DeviceStatus = newDevice.DeviceStatus,
                    DeviceType = newDevice.DeviceType,
                    LastUpdate = newDevice.LastUpdate,
                    DeviceId = newDevice.Id,
                    Status = newDevice.Status,
                    RegDate = newDevice.RegDate,
                    AddressId = newAddress.Id,
                    ModuleName = newAddress.ModuleName,
                    Address = newAddress.Address,
                    Street = newAddress.Street,
                    Landmark = newAddress.Landmark,
                    State = newAddress.State,
                    City = newAddress.City,
                    PinCode = newAddress.PinCode,
                    Latitude = newAddress.Latitude,
                    Longitude = newAddress.Longitude,
                    AddressType = newAddress.AddressType
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error adding device: " + ex.ToString());
            }
        }

        public async Task<bool> DeleteDeviceAsync(long deviceId, string role)
        {
            try
            {
                if (role != "MASTER" && role != "ADMIN")
                {
                    throw new UnauthorizedAccessException("Permission Denied.");
                }
                var device = await _applicationDBContext.tbl_Devices.FindAsync(deviceId);
                if (device == null)
                {
                    throw new KeyNotFoundException($"Device with ID {deviceId} not found.");
                }
                device.Status = false;
                _applicationDBContext.tbl_Devices.Update(device);

                var result = await _applicationDBContext.SaveChangesAsync();
                return result > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error deleting device: " + ex.ToString());
            }
        }

        public async Task<List<tbl_Device>> GetAllDeviceAsync(string role, long userId)
        {
            try
            {
                IQueryable<tbl_Device> query = _applicationDBContext.tbl_Devices.AsNoTracking().Where(d => d.Status == true);

                if (role == "MASTER")
                {

                }
                else
                {
                    query = from d in query
                            join dp in _applicationDBContext.tbl_DevicePermissions on
                            d.Id equals dp.DeviceId
                            where dp.UserId == userId && dp.CanView == true
                            select d;
                }

                return await query.Distinct().OrderByDescending(x => x.RegDate).ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving devices: " + ex.ToString());
            }
        }

        public async Task<tbl_Device> GetDeviceByIdAsync(long deviceId, string role, long userId)
        {
            try
            {
                IQueryable<tbl_Device> query = _applicationDBContext.tbl_Devices.Where(x => x.Id == deviceId);
                if (role != "MASTER" && role != "ADMIN")
                {
                    query = from x in query
                            join dp in _applicationDBContext.tbl_DevicePermissions on x.Id equals dp.DeviceId
                            where dp.UserId == userId && dp.CanView == true
                            select x;
                }

                var device = await query.FirstOrDefaultAsync();
                if (device == null)
                {
                    throw new KeyNotFoundException($"Device with ID {deviceId} not found.");
                }
                return device;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving device by ID: " + ex.ToString());
            }
        }

        public async Task<List<tbl_Device>> GetDevicesByTypeAsync(string deviceType, string role, long userId)
        {
            try
            {
                IQueryable<tbl_Device> query = _applicationDBContext.tbl_Devices.Where(d => d.DeviceType == deviceType);
                if (role != "MASTER")
                {
                    query = from d in query
                            join dp in _applicationDBContext.tbl_DevicePermissions
                                on d.Id equals dp.DeviceId
                            where dp.UserId == userId
                            select d;
                }
                var devices = await query.ToListAsync();
                if (devices == null || devices.Count == 0)
                {
                    throw new KeyNotFoundException($"No devices found for DeviceType '{deviceType}'.");
                }
                return devices;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving devices by type: " + ex.ToString());
            }
        }

        public async Task<UpdateDeviceDto> UpdateDeviceAsync(long id, UpdateDeviceDto device, string role)
        {
            try
            {
                if (role != "MASTER" && role != "ADMIN")
                {
                    throw new UnauthorizedAccessException("Permission Denied.");
                }
                var existingDevice = await _applicationDBContext.tbl_Devices.Where(x => x.Status == true).FirstOrDefaultAsync(x => x.Id == id);
                if (existingDevice == null)
                {
                    throw new KeyNotFoundException($"Device with ID {id} not found.");
                }
                existingDevice.Id = device.Id;
                existingDevice.Name = device.Name;
                existingDevice.DeviceCode = device.DeviceCode;
                existingDevice.MACAddress = device.MACAddress;
                existingDevice.IMEI = device.IMEI;
                existingDevice.Brightness = device.Brightness;
                existingDevice.Template = device.Template;
                existingDevice.IPAddress = device.IPAddress;
                existingDevice.DeviceStatus = device.DeviceStatus;
                existingDevice.DeviceType = device.DeviceType;
                existingDevice.LastUpdate = device.LastUpdate;
                existingDevice.DeviceId = device.DeviceId;
                existingDevice.Status = device.Status;
                existingDevice.RegDate = DateTime.Now;

                _applicationDBContext.tbl_Devices.Update(existingDevice);
                await _applicationDBContext.SaveChangesAsync();


                var existingAddress = await _applicationDBContext.tbl_Addresses.FirstOrDefaultAsync(x => x.ModuleId == id && x.Status == true);
                if (existingAddress == null)
                {
                    throw new KeyNotFoundException($"Address with ModuleId {device.Id} not found.");
                }
                existingAddress.ModuleName = device.ModuleName;
                existingAddress.ModuleId = existingDevice.Id;
                existingAddress.Address = device.Address;
                existingAddress.Street = device.Street;
                existingAddress.Landmark = device.Landmark;
                existingAddress.State = device.State;
                existingAddress.City = device.City;
                existingAddress.PinCode = device.PinCode;
                existingAddress.Latitude = device.Latitude;
                existingAddress.Longitude = device.Longitude;
                existingAddress.AddressType = device.AddressType;
                existingAddress.Status = device.Status;
                existingAddress.RegDate = DateTime.Now;
                _applicationDBContext.tbl_Addresses.Update(existingAddress);
                await _applicationDBContext.SaveChangesAsync();

                return new UpdateDeviceDto
                {
                    Id = existingDevice.Id,
                    Name = existingDevice.Name,
                    DeviceCode = existingDevice.DeviceCode,
                    MACAddress = existingDevice.MACAddress,
                    IMEI = existingDevice.IMEI,
                    Brightness = existingDevice.Brightness,
                    Template = existingDevice.Template,
                    IPAddress = existingDevice.IPAddress,
                    DeviceStatus = existingDevice.DeviceStatus,
                    DeviceType = existingDevice.DeviceType,
                    LastUpdate = existingDevice.LastUpdate,
                    DeviceId = existingDevice.DeviceId,
                    Status = existingDevice.Status,
                    RegDate = existingDevice.RegDate,
                    AddressId = existingAddress.Id,
                    ModuleId = existingAddress.ModuleId,
                    ModuleName = existingAddress.ModuleName,
                    Address = existingAddress.Address,
                    Landmark = existingAddress.Landmark,
                    Street = existingAddress.Street,
                    AddressType = existingAddress.AddressType,
                    City = existingAddress.City,
                    PinCode = existingAddress.PinCode,
                    Latitude = existingAddress.Latitude,
                    Longitude = existingAddress.Longitude,
                    State = existingAddress.State
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Error updating device: " + ex.ToString());
            }
        }

        public async Task<List<DeviceDto>> GetDeviceByDeviceType(string deviceType, string role, long userId)
        {
            try
            {
                var deviceList = await (from d in _applicationDBContext.tbl_Devices
                                        where d.DeviceType == deviceType && d.Status == true
                                        join a in _applicationDBContext.tbl_Addresses.Where(x => x.Status == true)
                                            on d.Id equals a.ModuleId into addressJoin
                                        from a in addressJoin.DefaultIfEmpty()
                                        orderby d.Id descending
                                        select new DeviceDto
                                        {
                                            Id = d.Id,
                                            //UserId = dp.UserId,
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
                                            AddressId = a != null ? a.Id : 0,
                                            ModuleId = a != null ? a.ModuleId : 0,
                                            ModuleName = a != null ? a.ModuleName ?? string.Empty : string.Empty,
                                            Address = a != null ? a.Address ?? string.Empty : string.Empty,
                                            Street = a != null ? a.Street ?? string.Empty : string.Empty,
                                            Landmark = a != null ? a.Landmark ?? string.Empty : string.Empty,
                                            State = a != null ? a.State ?? string.Empty : string.Empty,
                                            City = a != null ? a.City ?? string.Empty : string.Empty,
                                            PinCode = a != null ? a.PinCode ?? 0 : 0,
                                            Latitude = a != null ? a.Latitude ?? 0 : 0,
                                            Longitude = a != null ? a.Longitude ?? 0 : 0,
                                            AddressType = a != null ? a.AddressType ?? string.Empty : string.Empty
                                        }).ToListAsync();

                if (role != "MASTER" && role != "ADMIN")
                {
                    deviceList = (from d in deviceList
                                  join dp in _applicationDBContext.tbl_DevicePermissions.ToList()
                                      on d.Id equals dp.DeviceId
                                  where dp.UserId == userId
                                  select d).ToList();
                }

                if (deviceList == null || !deviceList.Any())
                {
                    throw new KeyNotFoundException($"No device {deviceType}.");
                }

                return deviceList;
            }
            catch (Exception ex)
            {
                throw new Exception("Error retrieving devices by device type: " + ex.ToString());
            }
        }

        public dynamic ExportData(string role, long userId)
        {
            try
            {
                var devices = _applicationDBContext.tbl_Devices.ToList();
                if (role != "MASTER")
                {
                    devices = (from d in devices
                               join dp in _applicationDBContext.tbl_DevicePermissions.ToList()
                                   on d.Id equals dp.DeviceId
                               where dp.UserId == userId
                               select d).ToList();
                    //devices = devices.Where(x => x.User_id == userId).ToList();
                }
                return devices.Select(d => new
                {
                    d.Id,
                    d.Name,
                    d.DeviceCode,
                    d.Template,
                    d.MACAddress,
                    d.IMEI,
                    d.Brightness,
                    d.IPAddress,
                    d.DeviceStatus,
                    d.DeviceType,
                    d.LastUpdate,
                    d.DeviceId,
                    d.Status,
                    d.RegDate
                });
            }
            catch (Exception ex)
            {
                throw new Exception($"Error exporting device data: {ex.ToString()}", ex);
            }
        }

        public int ImportData(List<tbl_Device> data)
        {
            try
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
                            _applicationDBContext.tbl_Devices.Add(item);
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
            catch (Exception ex)
            {
                throw new Exception($"Error importing device data: {ex.ToString()}", ex);
            }
        }

        public async Task<List<DeviceDto>> GetDeviceByDevicePType(long userId)
        {
            try
            {
                var assignPermissions = await _applicationDBContext.tbl_DevicePermissions
                    .Where(dp => dp.UserId == userId)
                    .Select(dp => dp.DeviceId)
                    .ToListAsync();

                var deviceList = await (
                                 from d in _applicationDBContext.tbl_Devices
                                 where !assignPermissions.Contains(d.Id)
                                 join a in _applicationDBContext.tbl_Addresses.Where(x => x.Status == true)
                                     on d.Id equals a.ModuleId into addressJoin
                                 from a in addressJoin.DefaultIfEmpty()
                                 orderby d.Id descending
                                 select new DeviceDto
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
                                     AddressId = a != null ? a.Id : 0,
                                     ModuleId = a != null ? a.ModuleId : 0,
                                     ModuleName = a != null ? a.ModuleName ?? string.Empty : string.Empty,
                                     Address = a != null ? a.Address ?? string.Empty : string.Empty,
                                     Street = a != null ? a.Street ?? string.Empty : string.Empty,
                                     Landmark = a != null ? a.Landmark ?? string.Empty : string.Empty,
                                     State = a != null ? a.State ?? string.Empty : string.Empty,
                                     City = a != null ? a.City ?? string.Empty : string.Empty,
                                     PinCode = a != null ? a.PinCode ?? 0 : 0,
                                     Latitude = a != null ? a.Latitude ?? 0 : 0,
                                     Longitude = a != null ? a.Longitude ?? 0 : 0,
                                     AddressType = a != null ? a.AddressType ?? string.Empty : string.Empty
                                 }).ToListAsync();

                if (deviceList == null || !deviceList.Any())
                {
                    throw new KeyNotFoundException($"No device found for user ID {userId}.");
                }

                return deviceList;
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
