using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PDS_Tracer.App.Models;

namespace PDS_Tracer.App.Models
{
    public class PdsBundle
    {
        public string ResourceType { get; set; }
        public string Type { get; set; }
        public DateTime Timestamp { get; set; }

        public List<PdsBundleEntry> Entry { get; set; } = new();
    }

    public class PdsBundleEntry
    {
        public PdsPatient Resource { get; set; }
    }
}
