using System.Text.Json.Serialization;

namespace Ynab.Api.Client.Models;

public sealed record PostPayee
{
    /// <summary>The name of the payee.  It must not match another payee's name, ignoring case, or start with "Transfer : ", "Starting Balance", "Manual Balance Adjustment" or "Reconciliation Balance Adjustment".</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    [JsonExtensionData]
    public IDictionary<string, object?>? AdditionalProperties { get; init; }
}
