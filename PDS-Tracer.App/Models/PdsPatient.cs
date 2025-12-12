using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PDS_Tracer.App.Models;

namespace PDS_Tracer.App.Models
{
    public class PdsPatient
    {
        public string ResourceType { get; set; }
        public string Id { get; set; }
        public List<PdsIdentifier> Identifier { get; set; }
        public List<PdsName> Name { get; set; }
        public string Gender { get; set; }
        public string BirthDate { get; set; }

        public List<PdsAddress> Address { get; set; }
    }

    public class PdsIdentifier
    {
        public string System { get; set; }
        public string Value { get; set; }
    }
}
