using System;
using System.Globalization;
using Newtonsoft.Json;

namespace GitLabApiClient.Internal.Http.Serialization
{
    internal sealed class TolerantNullableDateTimeConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType) =>
            objectType == typeof(DateTime?) || objectType == typeof(DateTime);

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            switch (reader.TokenType)
            {
                case JsonToken.Null:
                    return null;
                case JsonToken.Date:
                    return reader.Value is DateTime dateTime ? dateTime : (DateTime?)null;
                case JsonToken.String:
                    return DateTime.TryParse((string)reader.Value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed)
                        ? parsed
                        : (DateTime?)null;
                default:
                    return null;
            }
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            if (value is DateTime dateTime)
            {
                writer.WriteValue(dateTime);
            }
            else
            {
                writer.WriteNull();
            }
        }
    }
}
