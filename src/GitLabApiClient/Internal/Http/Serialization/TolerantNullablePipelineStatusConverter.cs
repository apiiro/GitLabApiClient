using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using GitLabApiClient.Models.Pipelines;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace GitLabApiClient.Internal.Http.Serialization
{
    internal sealed class TolerantNullablePipelineStatusConverter : StringEnumConverter
    {
        private static readonly HashSet<string> KnownValues = new HashSet<string>(
            typeof(PipelineStatus).GetFields(BindingFlags.Public | BindingFlags.Static)
                .SelectMany(field => new[] { field.Name, field.GetCustomAttribute<EnumMemberAttribute>()?.Value })
                .Where(value => value != null),
            StringComparer.OrdinalIgnoreCase);

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) =>
            reader.TokenType == JsonToken.String && !KnownValues.Contains((string)reader.Value)
                ? null
                : base.ReadJson(reader, objectType, existingValue, serializer);
    }
}
