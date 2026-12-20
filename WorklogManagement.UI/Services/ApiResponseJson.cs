// Diese Klasse wurde von KI (OpenAI Codex) geschrieben.

using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using WorklogManagement.Domain.Tickets;

namespace WorklogManagement.UI.Services;

internal static class ApiResponseJson
{
    internal static JsonSerializerOptions Options { get; } = new(JsonSerializerDefaults.Web)
    {
        TypeInfoResolver = new DefaultJsonTypeInfoResolver
        {
            Modifiers = { UseTimestampSetter }
        }
    };

    private static void UseTimestampSetter(JsonTypeInfo typeInfo)
    {
        var propertyName = typeInfo.Type == typeof(Ticket) ? nameof(Ticket.CreatedAt)
            : typeInfo.Type == typeof(TicketStatusLog) ? nameof(TicketStatusLog.StartedAt)
            : null;

        if (propertyName is null)
        {
            return;
        }

        var property = typeInfo.Type.GetProperty(propertyName)!;
        var jsonProperty = typeInfo.Properties.Single(x => Equals(x.AttributeProvider, property));
        jsonProperty.Set = property.SetValue;
    }
}
