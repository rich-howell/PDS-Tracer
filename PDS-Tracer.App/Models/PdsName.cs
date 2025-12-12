using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PDS_Tracer.App.Models;

namespace PDS_Tracer.App.Models
{
    public class PdsName
    {
        public string Id { get; set; }
        public string Use { get; set; }
        public PdsPeriod Period { get; set; }

        [JsonProperty("given")]
        [JsonConverter(typeof(SingleOrArrayConverter<string>))]
        public List<string> Given { get; set; }

        [JsonProperty("family")]
        [JsonConverter(typeof(SingleOrArrayConverter<string>))]
        public List<string> Family { get; set; }

        [JsonProperty("prefix")]
        [JsonConverter(typeof(SingleOrArrayConverter<string>))]
        public List<string> Prefix { get; set; }

        public string ToFullName()
        {
            var parts = new List<string>();

            if (Prefix != null)
                parts.AddRange(Prefix);

            if (Given != null)
                parts.AddRange(Given);

            if (Family != null)
                parts.AddRange(Family);

            return parts.Count > 0
                ? string.Join(" ", parts)
                : string.Empty;
        }
    }

    public class SingleOrArrayConverter<T> : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(List<T>);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            JToken token = JToken.Load(reader);

            if (token.Type == JTokenType.Array)
            {
                return token.ToObject<List<T>>();
            }

            if (token.Type == JTokenType.Null)
            {
                return new List<T>();
            }

            // Single value → wrap in list
            return new List<T> { token.ToObject<T>() };
        }

        public override bool CanWrite => false;

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }


}
