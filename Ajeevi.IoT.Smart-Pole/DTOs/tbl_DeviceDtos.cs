using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.DTOs
{
    public class tbl_DeviceDtos
    {
        public long Id { get; set; }

        public long? UserId { get; set; }

        public long DeviceId { get; set; }

        public decimal? Brightness { get; set; } = 0;

        public string DeviceCode { get; set; }

        public string DeviceData { get; set; }

        public bool Status { get; set; }

        public DateTime RegDate { get; set; }
    }
}
