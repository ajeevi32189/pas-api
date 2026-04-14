using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Models;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.Services.Interfaces
{
    public interface IDeviceService
    {
        Task<PagedResponse<ScheduleResponseDto>> GetScheduleDetailsAsync(int pageNumber, int pageSize);
        Task<dynamic?> GetAllDeviceDetails(int pageNumber, int pageSize);
        Task<List<tbl_Device>> GetAllDeviceAsync(string role, long userId);
        Task<tbl_Device> GetDeviceByIdAsync(long deviceId, string role, long userId);
        Task<List<DeviceDto>> GetDeviceByDeviceType(string deviceType, string role, long userId);
        Task<List<DeviceDto>> GetDeviceByDevicePType(long userId);
        Task<List<tbl_Device>> GetDevicesByTypeAsync(string deviceType, string role, long userId);
        Task<CreateDeviceDto> AddDeviceAsync(CreateDeviceDto device, string role);
        Task<UpdateDeviceDto> UpdateDeviceAsync(long id, UpdateDeviceDto device, string role);
        Task<bool> DeleteDeviceAsync(long deviceId, string role);
        dynamic ExportData(string role, long userId);
        int ImportData(List<tbl_Device> data);
    }
}
