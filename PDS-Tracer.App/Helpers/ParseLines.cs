using System.Collections.Generic;
using PDS_Tracer.App.Models;

namespace PDS_Tracer.App.Helpers
{
    public static class AddressLineParser
    {
        public static AddressLineParts Parse(List<string> lines)
        {
            var parts = new AddressLineParts();

            if (lines == null || lines.Count == 0)
                return parts;

            if (lines.Count >= 1) parts.Premises = lines[0];
            if (lines.Count >= 2) parts.Street = lines[1];
            if (lines.Count >= 3) parts.Locality = lines[2];
            if (lines.Count >= 4) parts.City = lines[3];
            if (lines.Count >= 5) parts.County = lines[4];

            return parts;
        }
    }
}
