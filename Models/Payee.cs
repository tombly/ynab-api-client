using System.Text.Json.Serialization;
using Ynab.Api.Client.Enums;

namespace Ynab.Api.Client.Models;

public sealed record Payee
{
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>If a transfer payee, the `account_id` to which this payee transfers to</summary>
    [JsonPropertyName("transfer_account_id")]
    public string? TransferAccountId { get; init; }

    /// <summary>Whether or not the payee has been deleted.  Deleted payees will only be included in delta requests.</summary>
    [JsonPropertyName("deleted")]
    public required bool Deleted { get; init; }

    /// <summary>Whether or not the payee is hidden.  Hidden payees are not suggested when entering transactions.</summary>
    [JsonPropertyName("hidden")]
    public required bool Hidden { get; init; }

    [JsonPropertyName("categorization")]
    public required PayeeCategorization Categorization { get; init; }

    /// <summary>The category new transactions for this payee are assigned, or null if they are not auto-categorized.  It can change without the payee being included in a delta request, for example when that category is hidden or deleted.</summary>
    [JsonPropertyName("default_category_id")]
    public Guid? DefaultCategoryId { get; init; }

    [JsonExtensionData]
    public IDictionary<string, object?>? AdditionalProperties { get; init; }
}