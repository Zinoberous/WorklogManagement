// Diese Klasse wurde von KI (OpenAI Codex) geschrieben.

using System.Text.Json;
using System.Text.Json.Serialization;

namespace WorklogManagement.API;

internal static class ApiJson
{
    internal static void Configure(JsonSerializerOptions options)
    {
        options.Converters.Add(new UtcTimestampConverter());
    }

    private sealed class UtcTimestampConverter : JsonConverter<DateTimeOffset>
    {
        public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            => reader.GetDateTimeOffset().ToUniversalTime();

        public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
            => writer.WriteStringValue(value.UtcDateTime);
    }
}
