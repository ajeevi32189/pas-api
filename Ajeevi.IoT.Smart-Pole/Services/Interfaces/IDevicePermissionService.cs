using Ajeevi.IoT.Smart_Pole.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.Services.Interfaces
{
    public interface IDevicePermissionService
    {
        Task<string> AddDevicePermissionAsync(tbl_DevicePermission devicePermission, string role);
        Task<string> RemoveDevicePermissionAsync(long devicePermissionId);
        Task<string> GetDevicePermissionAsync(int userId);
        Task<dynamic> GetAllDevicePermission();
    }
}
