using Ajeevi.IoT.Smart_Pole.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DeviceTypeCountDto> GetDashboardByTypeAsync(string deviceType, string role, long userId);
    }
}
