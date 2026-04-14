using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ajeevi.IoT.Smart_Pole.DTOs
{
    public class TemplateDto
    {
        public long? Id { get; set; }
        public string Name { get; set; }

        public string Contents { get; set; }

        public bool Status { get; set; }
        public DateTime? RegDate { get; set; }
    }
}
