using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDS_Tracer.App.Models
{
    public class BulkResult
    {
        public List<PdsPatient> Success { get; set; } = new();
        public List<string> Failed { get; set; } = new();
        public List<string> Invalid { get; set; } = new();
    }
}
