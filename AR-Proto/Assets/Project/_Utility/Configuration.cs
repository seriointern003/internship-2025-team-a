using System;
using System.Globalization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Intern2022_AR.Utility
{
    public partial class Configuration
    {
        [JsonProperty("temperatureGetLatestURL")]
        public Uri TemperatureGetLatestUrl { get; set; }

        [JsonProperty("humidityGetLatestURL")]
        public Uri HumidityGetLatestUrl { get; set; }

        [JsonProperty("discomfortGetLatestURL")]
        public Uri DiscomfortGetLatestUrl { get; set; }

        [JsonProperty("fanGetLatestURL")]
        public Uri FanGetLatestUrl { get; set; }

        [JsonProperty("fanPostURL")]
        public Uri FanPostUrl { get; set; }

        [JsonProperty("timeoutSeconds")]
        public long TimeoutSeconds { get; set; }

        [JsonProperty("statuses")]
        public Status[] Statuses { get; set; }
    }

    public partial class Status
    {
        [JsonProperty("statusCode")]
        [JsonConverter(typeof(ParseStringConverter))]
        public long StatusCode { get; set; }

        [JsonProperty("statusMessage")]
        public string StatusMessage { get; set; }
    }

    public partial class Configuration
    {
        public static Configuration FromJson(string json) => JsonConvert.DeserializeObject<Configuration>(json, Converter.Settings);
    }

    public static class Serialize
    {
        public static string ToJson(this Configuration self) => JsonConvert.SerializeObject(self, Converter.Settings);
    }

    internal static class Converter
    {
        public static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            MetadataPropertyHandling = MetadataPropertyHandling.Ignore,
            DateParseHandling = DateParseHandling.None,
            Converters = {
                new IsoDateTimeConverter { DateTimeStyles = DateTimeStyles.AssumeUniversal }
            },
        };
    }

    internal class ParseStringConverter : JsonConverter
    {
        public override bool CanConvert(Type t) => t == typeof(long) || t == typeof(long?);

        public override object ReadJson(JsonReader reader, Type t, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null) return null;
            var value = serializer.Deserialize<string>(reader);
            long l;
            if (Int64.TryParse(value, out l))
            {
                return l;
            }
            throw new Exception("Cannot unmarshal type long");
        }

        public override void WriteJson(JsonWriter writer, object untypedValue, JsonSerializer serializer)
        {
            if (untypedValue == null)
            {
                serializer.Serialize(writer, null);
                return;
            }
            var value = (long)untypedValue;
            serializer.Serialize(writer, value.ToString());
            return;
        }

        public static readonly ParseStringConverter Singleton = new ParseStringConverter();
    }
}
