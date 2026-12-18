// Diese Klasse wurde von KI (OpenAI Codex) geschrieben.

using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using WorklogManagement.Data.Core;
using WorklogManagement.Data.Tickets;
using WorklogManagement.Data.Worklogs;

namespace WorklogManagement.API;

internal static class ApiJson
{
    internal static void Configure(JsonSerializerOptions options)
    {
        var resolver = new DefaultJsonTypeInfoResolver();
        resolver.Modifiers.Add(ConfigureContract);
        options.TypeInfoResolverChain.Insert(0, resolver);
        options.Converters.Add(new UtcTimestampConverter());
    }

    private static void ConfigureContract(JsonTypeInfo typeInfo)
    {
        if (typeInfo.Type == typeof(Ticket))
        {
            RemoveProperty(typeInfo, nameof(Ticket.RefId));
            var startedAt = FindProperty(typeInfo, nameof(Ticket.StatusStartedAt));
            startedAt?.Get = instance => ((Ticket)instance).StatusStartedAt ?? ((Ticket)instance).CreatedAt;
        }
        else if (typeInfo.Type == typeof(Worklog))
        {
            RemoveProperty(typeInfo, nameof(Worklog.TicketId));
        }
        else if (typeInfo.Type == typeof(TicketAttachment) &&
            FindProperty(typeInfo, nameof(TicketAttachment.TicketId)) is { } ticketId)
        {
            ticketId.IsRequired = false;
        }

        if (typeof(AttachmentEntity).IsAssignableFrom(typeInfo.Type) &&
            FindProperty(typeInfo, nameof(AttachmentEntity.Data)) is { } data)
        {
            data.IsRequired = true;
        }
    }

    private static void RemoveProperty(JsonTypeInfo typeInfo, string name)
    {
        if (FindProperty(typeInfo, name) is { } property)
        {
            typeInfo.Properties.Remove(property);
        }
    }

    private static JsonPropertyInfo? FindProperty(JsonTypeInfo typeInfo, string name)
    {
        return typeInfo.Properties.FirstOrDefault(property => string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase));
    }

    private sealed class UtcTimestampConverter : JsonConverter<DateTimeOffset>
    {
        public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
            => reader.GetDateTimeOffset().ToUniversalTime();

        public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
            => writer.WriteStringValue(value.UtcDateTime);
    }
}
