using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using PDS_Tracer.App.Models;
using PDS_Tracer.App.Helpers;

namespace PDS_Tracer.App.Models
{
    public class PdsAddress
    {
        [JsonProperty("use")]
        public string Use { get; set; }

        [JsonProperty("Text")]
        public string Text { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("line")]
        [JsonConverter(typeof(SingleOrArrayConverter<string>))]
        public List<string> Line { get; set; }

        [JsonIgnore]
        public AddressLineParts Parsed => AddressLineParser.Parse(Line);

        [JsonIgnore]
        public string Premises => Parsed.Premises;

        [JsonIgnore]
        public string Street => Parsed.Street;

        [JsonIgnore]
        public string Locality => Parsed.Locality;

        [JsonIgnore]
        public string CityFromLine => Parsed.City;

        [JsonIgnore]
        public string CountyFromLine => Parsed.County;

        [JsonProperty("city")]
        public string City { get; set; }

        [JsonProperty("district")]
        public string District { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("postalCode")]
        public string Postcode { get; set; }

        [JsonProperty("country")]
        public string Country { get; set; }

        [JsonProperty("period")]
        public PdsPeriod Period { get; set; }

        [JsonIgnore]
        public string LineDisplay =>
        Line != null && Line.Any() ? string.Join(", ", Line) : "";

        [JsonIgnore]
        public string PeriodDisplay =>
            Period == null ? "" :
            $"{Period.Start ?? ""} → {Period.End ?? ""}";

        // OPTIONAL: a nicely formatted display string
        public string ToDisplayString()
        {
            var parts = new List<string>();

            if (Line != null)
                parts.AddRange(Line);

            if (!string.IsNullOrWhiteSpace(City))
                parts.Add(City);

            if (!string.IsNullOrWhiteSpace(District))
                parts.Add(District);

            if (!string.IsNullOrWhiteSpace(State))
                parts.Add(State);

            if (!string.IsNullOrWhiteSpace(Postcode))
                parts.Add(Postcode);

            if (!string.IsNullOrWhiteSpace(Country))
                parts.Add(Country);

            return parts.Count > 0
                ? string.Join(", ", parts)
                : "(No address on record)";
        }
    }
}
