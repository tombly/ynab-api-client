using System.Text.Json.Serialization;
using Ynab.Api.Client.Enums;

namespace Ynab.Api.Client.Models;

public sealed record SavePayee
{
    /// <summary>The name of the payee.  It must not match another payee's name, ignoring case, or start with "Transfer : ", "Starting Balance", "Manual Balance Adjustment" or "Reconciliation Balance Adjustment". Transfer payees cannot be renamed.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>Whether or not the payee is hidden.  Transfer payees cannot be hidden.</summary>
    [JsonPropertyName("hidden")]
    public bool? Hidden { get; init; }

    [JsonPropertyName("categorization")]
    public PayeeCategorization? Categorization { get; init; }

    /// <summary>The category to always use.  Only used when categorization is "fixed", and required then unless the payee already has one.  It must be Ready to Assign or a visible category that is not a credit card payment category.</summary>
    [JsonPropertyName("default_category_id")]
    public Guid? DefaultCategoryId { get; init; }

    [JsonExtensionData]
    public IDictionary<string, object?>? AdditionalProperties { get; init; }
}