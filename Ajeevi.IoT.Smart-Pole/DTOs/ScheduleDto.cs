using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.DTOs
{
    public class ScheduleDto
    {
        public string Name { get; set; }

        //public long? VMD_Id { get; set; }
        public List<long> DeviceIds { get; set; }

        public long? TempId { get; set; }

        public DateTime? StartDateTime { get; set; }

        public DateTime? EndDateTime { get; set; }

        //public bool IsStarted { get; set; }

        //public bool IsCompleted { get; set; }

        public bool Status { get; set; }

        //public DateTime ReDate { get; set; }
    }

    public class ScheduleResponseDto : ScheduleDto
    {
        public bool IsStarted { get; set; }

        public bool IsCompleted { get; set; }

        public DateTime ReDate { get; set; }
        // Device
        public string? ScheduleName { get; set; }

        public string? DeviceName { get; set; }

        public string? TemplateName { get; set; }

        public string? DeviceCode { get; set; }

        public decimal? Brightness { get; set; }

        public string? Template { get; set; }

        public string? MACAddress { get; set; }

        public string? IMEI { get; set; }

        public string? IPAddress { get; set; }

        public string? DeviceStatus { get; set; }

        public string? DeviceType { get; set; }

        public DateTime? LastUpdate { get; set; }

        public long? DeviceId { get; set; }

        // Address
        public string? ModuleName { get; set; }

        public long? ModuleId { get; set; }

        public string? Address { get; set; }

        public string? Street { get; set; }

        public string? Landmark { get; set; }

        public string? State { get; set; }

        public string? City { get; set; }

        public int? PinCode { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string? AddressType { get; set; }

        // Template
        public string? Contents { get; set; }
    }
}