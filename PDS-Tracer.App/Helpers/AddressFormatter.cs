using PDS_Tracer.App.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDS_Tracer.App.Helpers
{
    public static class AddressFormatter
    {
        public static string Format(PdsAddress addr)
        {
            var parts = new List<string>();

            if (addr.Line != null)
                parts.AddRange(addr.Line);

            if (!string.IsNullOrWhiteSpace(addr.City))
                parts.Add(addr.City);

            if (!string.IsNullOrWhiteSpace(addr.Postcode))
                parts.Add(addr.Postcode);

            return parts.Count > 0
                ? string.Join(", ", parts)
                : "(No address on record)";
        }
    }

}
