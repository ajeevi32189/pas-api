using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.DTOs
{
    public class ActivityLogDto
    {
        public long Id { get; set; }

        public long UserId { get; set; }

        public string Username { get; set; }

        public bool? LoginStatus { get; set; }

        public string FailureReason { get; set; }

        public DateTime? LoginTime { get; set; }

        public DateTime? LogoutTime { get; set; }

        public string IpAddress { get; set; }

        public string Latitude { get; set; }

        public string Longitude { get; set; }
    }

    public class ActivityLogDto1
    {
        public long? UserId { get; set; }

        public string UserName { get; set; }

        public string ActionType { get; set; }

        public string Description { get; set; }

        public string OldValues { get; set; }

        public string NewValues { get; set; }

        public string AffectedColumns { get; set; }

        public string IpAddress { get; set; }

        public string UserAgent { get; set; }

        public string Latitude { get; set; }

        public string Longitude { get; set; }

        public string ModuleName { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
