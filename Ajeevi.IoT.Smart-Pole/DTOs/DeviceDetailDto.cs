using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.DTOs
{
    public class DeviceDetailDto
    {
        public long Id { get; set; }

        //public long UserId { get; set; }

        public long DeviceId { get; set; }

        public string Username { get; set; }

        public string DeviceCode { get; set; }

        public string DeviceData { get; set; }

        public bool Status { get; set; }

        public DateTime RegDate { get; set; }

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
}
