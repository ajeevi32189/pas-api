using Ajeevi.IoT.Smart_Pole.DTOs;
using Ajeevi.IoT.Smart_Pole.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.Services.Interfaces
{
    public interface IDeviceDetailService
    {
        Task<List<tbl_Device_Detail>> GetAllDeviceDetailsAsync(string role, long userId);
        Task<tbl_Device_Detail> GetDeviceDetailByIdAsync(long id);
        Task<List<DeviceDetailDto>> GetDeviceDetailByDeviceTypeAsync(string deviceType, string role, long userId);
        Task<List<DeviceDetailDto>> GetDeviceDetailByDeviceTypePAsync(long userId);
        Task<tbl_Device_Detail> GetDeviceDetailByDeviceCodeAsync(string DeviceCode);
        Task<tbl_Device_Detail> AddDeviceDetailAsync(tbl_DeviceDtos deviceDetail, string role, long userId);
        Task<string> UpdateHTMLContent(long deviceId, string content, string role);
        Task<tbl_Device_Detail> UpdateDeviceDetailAsync(tbl_DeviceDtos deviceDetail, string role);
        Task<bool> DeleteDeviceDetailAsync(long id, string role);
        dynamic ExportData();
        int ImportData(List<tbl_Device_Detail> data);
    }
}
