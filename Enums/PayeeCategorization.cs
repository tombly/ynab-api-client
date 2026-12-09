using System.Text.Json.Serialization;

namespace Ynab.Api.Client.Enums;

/// <summary>How new transactions for this payee are categorized.  "history" uses the category from the payee's recent transactions, "fixed" always uses the category chosen for the payee, and "none" leaves them uncategorized.</summary>
public enum PayeeCategorization
{
    [JsonStringEnumMemberName("history")]
    History,

    [JsonStringEnumMemberName("fixed")]
    Fixed,

    [JsonStringEnumMemberName("none")]
    None,
}
