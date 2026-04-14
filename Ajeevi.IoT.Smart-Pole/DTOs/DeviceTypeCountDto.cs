using Ajeevi.IoT.Smart_Pole.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.DTOs
{
    public class DeviceTypeCountDto
    {
        public int TotalCount { get; set; }
        public int ActiveCount { get; set; }
        public int InactiveCount { get; set; }
        public List<DeviceDt> Devices { get; set; } = new();
    }

    public class DeviceDt
    {
        public long Id { get; set; }

        public string Name { get; set; }

        public string DeviceCode { get; set; }

        public string Template { get; set; }

        public decimal? Brightness { get; set; }
        public string MACAddress { get; set; }

        public string IMEI { get; set; }

        public string IPAddress { get; set; }

        public string DeviceStatus { get; set; }

        public string DeviceType { get; set; }

        public DateTime? LastUpdate { get; set; }

        public long? DeviceId { get; set; }

        public bool Status { get; set; }

        public DateTime RegDate { get; set; }

        //Addresh table

        public long ModuleId { get; set; }

        public string Address { get; set; }

        public string State { get; set; }

        public string City { get; set; }

        public int? PinCode { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

       
    }
}
