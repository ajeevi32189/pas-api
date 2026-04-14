//using Ajeevi.IoT.Smart_Pole.Data;
//using Ajeevi.IoT.Smart_Pole.Helpers;
//using Ajeevi.IoT.Smart_Pole.Models;
//using DocumentFormat.OpenXml.InkML;
//using DocumentFormat.OpenXml.Spreadsheet;
//using Microsoft.EntityFrameworkCore;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Net.NetworkInformation;
//using System.Text;
//using System.Threading.Tasks;

//namespace Ajeevi.IoT.Smart_Pole.Services
//{
//    public class CronjobService : BackgroundService
//    {
//        private readonly IServiceProvider _serviceProvider;
//        private DateTime _lastRunTime = DateTime.MinValue;

//        public CronjobService(IServiceProvider serviceProvider)
//        {
//            _serviceProvider = serviceProvider;
//        }

//        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
//        {
//            try
//            {
//                GlobalModel.CronJobStatus.Add("Cronjob started at: " + DateTime.Now);
//                using var scope = _serviceProvider.CreateScope();
//                var context = scope.ServiceProvider.GetRequiredService<ApplicationDBContext>();
//                await PingDevices(context);
//                GlobalModel.IsCronJobRunning = true;
//                while (!stoppingToken.IsCancellationRequested)
//                {
//                    if (GlobalModel.IsCronJobRunning)
//                    {
//                        if (GlobalModel.CronJobStatus.Count() > 10000)
//                        {
//                            GlobalModel.CronJobStatus.Clear();
//                        }
//                        DateTime now = DateTime.Now;
//                        if (now.Minute % 5 == 0 && now.Second == 0)
//                        {
//                            GlobalModel.CronJobStatus.Add("every 5 minute log: " + DateTime.Now);

//                            await PingDevices(context);
//                        }
//                        //if (now.Second == 0)
//                        //{
//                        //    await ExecuteSchedules(context);
//                        //}
//                        if ((DateTime.Now - _lastRunTime).TotalSeconds >= 5)
//                        {
//                            _lastRunTime = DateTime.Now;

//                            WriteLog.WriteLogs("ExecuteSchedules triggered at: " + DateTime.Now);

//                            await ExecuteSchedules(context);
//                        }
//                    }
//                    await Task.Delay(1000, stoppingToken);

//                    // log every hour
//                    var currentTime = DateTime.Now;
//                    if (currentTime.Minute == 0 && currentTime.Second == 0 && (currentTime - _lastRunTime).TotalMinutes >= 60)
//                    {
//                        _lastRunTime = currentTime;
//                        GlobalModel.CronJobStatus.Add("Hourly cron executed at: " + currentTime);

//                            await DeviceLogCreateAsync(context);
//                    }
//                }
//            } 
//            catch (Exception ex)
//            {
//                WriteLog.WriteLogs("Error in CronjobService: " + ex.Message);
//            }
//        }

//        public async Task PingDevices(ApplicationDBContext _context)        
//        {
//            try
//            {
//                var devices = await _context.tbl_Devices.ToListAsync();
//                if (devices == null || devices.Count == 0)
//                {
//                    WriteLog.WriteLogs("No devices found to ping.");
//                    return;
//                }

//                foreach (var device in devices)
//                {
//                    if (!string.IsNullOrWhiteSpace(device.IPAddress))
//                    {
//                        bool isActive;
//                        try
//                        {
//                            using var ping = new Ping();
//                            var reply = await ping.SendPingAsync(device.IPAddress, 1000);
//                            isActive = reply.Status == IPStatus.Success;
//                        }
//                        catch
//                        {
//                            isActive = false;
//                        }

//                        device.DeviceStatus = isActive ? "ONLINE" : "OFFLINE";
//                        device.LastUpdate = DateTime.Now;
//                    }
//                }
//                await _context.SaveChangesAsync();
//            }
//            catch (Exception ex)
//            {
//                WriteLog.WriteLogs("Error in PingDevices: " + ex.Message);
//            }
//        }

//        public async Task DeviceLogCreateAsync(ApplicationDBContext context)
//        {
//            try
//            {
//                var devices = await context.tbl_Devices.ToListAsync();

//                if (devices == null || !devices.Any())
//                {
//                    WriteLog.WriteLogs("No devices to log.");
//                    return;
//                }

//                foreach (var device in devices)
//                {
//                    var newLog = new tbl_Log
//                    {
//                        Id = Tools.GenerateId(),
//                        VMD_Id = device.Id,
//                        Status = device.DeviceStatus,
//                        RegDate = DateTime.Now
//                    };

//                    context.tbl_Logs.Add(newLog);
//                }

//                await context.SaveChangesAsync();
//            }
//            catch (Exception ex)
//            {
//                WriteLog.WriteLogs("Error adding device log: " + ex.Message);
//            }
//        }
//        public async Task ExecuteSchedules(ApplicationDBContext context)
//        {
//            try
//            {
//                //var now = DateTime.Now;
//                var now = DateTime.UtcNow;

//                var schedules = await context.tbl_Schedules
//                    .Where(s => !s.IsCompleted)
//                    .ToListAsync();

//                foreach (var schedule in schedules)
//                {
//                    if (!schedule.StartDateTime.HasValue)
//                        continue;

//                    var deviceIds = await context.tbl_Schedule_Devices
//                        .Where(x => x.ScheduleId == schedule.Id)
//                        .Select(x => x.DeviceId)
//                        .ToListAsync();

//                    if (!deviceIds.Any())
//                        continue;

//                    var devices = await context.tbl_Devices
//                        .Where(d => deviceIds.Contains(d.Id))
//                        .ToListAsync();

//                    var template = await context.tbl_Templates
//                        .FirstOrDefaultAsync(t => t.Id == schedule.TempId);

//                    if (template == null)
//                        continue;

//                    // ================= START =================
//                    if (!schedule.IsStarted &&
//                        schedule.StartDateTime.Value <= now)

//                    {
//                        foreach (var device in devices)
//                        {
//                            //  Duplicate protection
//                            var alreadyExists = await context.tbl_Device_Details
//                                .AnyAsync(x => x.DeviceId == device.Id
//                                            && x.RegDate >= schedule.StartDateTime.Value
//                                            && x.RegDate <= now);

//                            if (!alreadyExists)
//                            {
//                                var deviceDetail = new tbl_Device_Detail
//                                {
//                                    Id = Tools.GenerateId(),
//                                    DeviceId = device.Id,
//                                    UserId = schedule.CreatedBy,
//                                    DeviceCode = device.DeviceCode,
//                                    DeviceData = template.Contents ?? "",
//                                    Status = true,
//                                    RegDate = now
//                                };

//                                context.tbl_Device_Details.Add(deviceDetail);
//                            }

//                            var path = Path.Combine(
//                                Directory.GetCurrentDirectory(),
//                                "wwwroot",
//                                "VMD",
//                                $"{device.DeviceCode}.html");

//                            await File.WriteAllTextAsync(path, template.Contents ?? "");
//                        }

//                        schedule.IsStarted = true;
//                    }

//                    // ================= END =================
//                    if (schedule.EndDateTime.HasValue &&
//                        schedule.IsStarted &&
//                        !schedule.IsCompleted &&
//                        schedule.EndDateTime.Value <= now)
//                    {
//                        foreach (var device in devices)
//                        {
//                            var path = Path.Combine(
//                                Directory.GetCurrentDirectory(),
//                                "wwwroot",
//                                "VMD",
//                                $"{device.DeviceCode}.html");

//                            await File.WriteAllTextAsync(path, "<h1>Default Screen</h1>");
//                        }

//                        schedule.IsCompleted = true;
//                    }
//                }

//                await context.SaveChangesAsync();
//            }
//            catch (Exception ex)
//            {
//                WriteLog.WriteLogs("Error in ExecuteSchedules: " + ex.Message);
//            }
//        }
//    }
//}

using Ajeevi.IoT.Smart_Pole.Data;
using Ajeevi.IoT.Smart_Pole.Helpers;
using Ajeevi.IoT.Smart_Pole.Models;
using Microsoft.EntityFrameworkCore;
using System.Net.NetworkInformation;

namespace Ajeevi.IoT.Smart_Pole.Services
{
    public class CronjobService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<CronjobService> _logger;
        private DateTime _lastRunTime = DateTime.MinValue;

        public CronjobService(IServiceProvider serviceProvider, ILogger<CronjobService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                _logger.LogInformation("Cronjob STARTED");
                GlobalModel.IsCronJobRunning = true;

                while (!stoppingToken.IsCancellationRequested)
                {
                    using var scope = _serviceProvider.CreateScope();
                    var context = scope.ServiceProvider.GetRequiredService<ApplicationDBContext>();

                    var now = DateTime.UtcNow;

                    if ((DateTime.UtcNow - _lastRunTime).TotalSeconds >= 5)
                    {
                        _lastRunTime = DateTime.UtcNow;

                        _logger.LogInformation("ExecuteSchedules triggered");
                        await ExecuteSchedules(context);
                    }

                    await Task.Delay(1000, stoppingToken);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cron ERROR");
            }
        }

        public async Task ExecuteSchedules(ApplicationDBContext context)
        {
            try
            {
                var now = DateTime.UtcNow;

                var schedules = await context.tbl_Schedules
                    .Where(s => s.IsCompleted != true && s.Status == true)
                    .ToListAsync();

                foreach (var schedule in schedules)
                {
                    if (!schedule.StartDateTime.HasValue)
                        continue;

                    _logger.LogInformation($"Checking Schedule: {schedule.Id}");
                    _logger.LogInformation($"NOW: {now} | START: {schedule.StartDateTime} | END: {schedule.EndDateTime}");

                    var deviceIds = await context.tbl_Schedule_Devices
                        .Where(x => x.ScheduleId == schedule.Id)
                        .Select(x => x.DeviceId)
                        .ToListAsync();

                    if (!deviceIds.Any())
                        continue;

                    var devices = await context.tbl_Devices
                        .Where(d => deviceIds.Contains(d.Id))
                        .ToListAsync();

                    var template = await context.tbl_Templates
                        .FirstOrDefaultAsync(t => t.Id == schedule.TempId);

                    if (template == null)
                        continue;

                    // ================= START =================
                    if (schedule.IsStarted != true &&
                        schedule.StartDateTime.Value <= now)
                    {
                        _logger.LogInformation($"START PASSED: {schedule.Id}");

                        foreach (var device in devices)
                        {
                            // ✅ dynamic folder (same as service)
                            var deviceType = string.IsNullOrWhiteSpace(device.DeviceType)
                                ? "VMD"
                                : device.DeviceType;

                            var folderPath = Path.Combine(
                                Directory.GetCurrentDirectory(),
                                "wwwroot",
                                deviceType
                            );

                            // ✅ FIX: ensure folder exists
                            Directory.CreateDirectory(folderPath);

                            var filePath = Path.Combine(folderPath, $"{device.DeviceCode}.html");

                            // ✅ duplicate protection
                            var alreadyExists = await context.tbl_Device_Details
                                .AnyAsync(x => x.DeviceId == device.Id &&
                                               x.RegDate >= schedule.StartDateTime.Value);

                            if (!alreadyExists)
                            {
                                _logger.LogInformation($"INSERT DB: {device.Id}");

                                var deviceDetail = new tbl_Device_Detail
                                {
                                    Id = Tools.GenerateId(),
                                    DeviceId = device.Id,
                                    UserId = schedule.CreatedBy,
                                    DeviceCode = device.DeviceCode,
                                    DeviceData = template.Contents ?? "",
                                    Status = true,
                                    RegDate = now
                                };

                                context.tbl_Device_Details.Add(deviceDetail);
                            }

                            // ✅ write file safely
                            await File.WriteAllTextAsync(filePath, template.Contents ?? "");
                        }

                        schedule.IsStarted = true;
                    }

                    // ================= END =================
                    if (schedule.EndDateTime.HasValue &&
                        schedule.IsStarted == true &&
                        schedule.IsCompleted != true &&
                        schedule.EndDateTime.Value <= now)
                    {
                        _logger.LogInformation($"END PASSED: {schedule.Id}");

                        foreach (var device in devices)
                        {
                            var deviceType = string.IsNullOrWhiteSpace(device.DeviceType)
                                ? "VMD"
                                : device.DeviceType;

                            var folderPath = Path.Combine(
                                Directory.GetCurrentDirectory(),
                                "wwwroot",
                                deviceType
                            );

                            Directory.CreateDirectory(folderPath);

                            var filePath = Path.Combine(folderPath, $"{device.DeviceCode}.html");

                            await File.WriteAllTextAsync(filePath, "<h1>Default Screen</h1>");
                        }

                        schedule.IsCompleted = true;
                    }
                }

                await context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "ExecuteSchedules ERROR");
            }
        }
    }
}
