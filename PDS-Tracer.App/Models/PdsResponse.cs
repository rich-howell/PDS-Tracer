using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDS_Tracer.App.Models
{
    public class PdsResponse<T>
    {
        public bool Success { get; set; }
        public T Resource { get; set; }
        public string ErrorMessage { get; set; }
        public int StatusCode { get; set; }
        public string RawBody { get; set; }
    }
}
