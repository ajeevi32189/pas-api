using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.DTOs
{
    public class DeviceDto
    {
        public long Id { get; set; }

        //public long UserId { get; set; }

        public string Name { get; set; }

        public string DeviceCode { get; set; }

        public string Template { get; set; }

        public string MACAddress { get; set; }
        public decimal? Brightness { get; set; }

        public string IMEI { get; set; }

        public string IPAddress { get; set; }

        public string DeviceStatus { get; set; }

        public string DeviceType { get; set; }

        public DateTime? LastUpdate { get; set; }

        public long? DeviceId { get; set; }

        public bool Status { get; set; }

        public DateTime RegDate { get; set; }

        //Addresh table

        public long AddressId { get; set; }

        public string ModuleName { get; set; }

        public long ModuleId { get; set; } 

        public string Address { get; set; }

        public string Street { get; set; }

        public string Landmark { get; set; }

        public string State { get; set; }

        public string City { get; set; }

        public int? PinCode { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string AddressType { get; set; }
    }

    public class CreateDeviceDto
    {

        public string Name { get; set; }

        public string DeviceCode { get; set; }

        public string Template { get; set; }

        public string MACAddress { get; set; }
        public decimal? Brightness { get; set; }

        public string IMEI { get; set; }

        public string IPAddress { get; set; }

        public string DeviceStatus { get; set; }

        public string DeviceType { get; set; }

        public DateTime? LastUpdate { get; set; }

        public long? DeviceId { get; set; }

        public bool Status { get; set; }

        public DateTime RegDate { get; set; }

        //Addresh table

        public long AddressId { get; set; }

        public string ModuleName { get; set; }


        public string Address { get; set; }

        public string Street { get; set; }

        public string Landmark { get; set; }

        public string State { get; set; }

        public string City { get; set; }

        public int? PinCode { get; set; }

        public decimal? Latitude { get; set; }

        public decimal? Longitude { get; set; }

        public string AddressType { get; set; }
    }

    public class UpdateDeviceDto : DeviceDto
    {
    }
}
