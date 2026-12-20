using System.Text.Json.Serialization;

namespace WordWise.Api.Features.Words;

// Order of the cards in GET /api/words/cards (spec 001, R2). Sequential is the default (value 0).
// Without [JsonConverter] the OpenAPI schema would describe the enum as an integer; with it, as the strings
// below, so the generated Angular client gets 'sequential' | 'random'. The query string itself is bound
// by MVC's EnumTypeModelBinder (case-insensitive), so ?order=random maps to Random either way. That binder
// also rejects values the enum does not define (?order=5, ?order=alphabetical → 400 with the `order` key),
// so no extra validation attribute is needed; WordsEndpointTests.GetCards_UndefinedOrder_Returns400 guards it.
// Docs: https://learn.microsoft.com/aspnet/core/fundamentals/openapi/include-metadata#include-openapi-metadata-for-data-types
//   https://learn.microsoft.com/dotnet/standard/serialization/system-text-json/customize-properties#custom-enum-member-names
//   https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.mvc.modelbinding.binders.enumtypemodelbinder.-ctor
//   https://learn.microsoft.com/aspnet/core/mvc/models/model-binding#type-conversion-errors
[JsonConverter(typeof(JsonStringEnumConverter<CardOrder>))]
public enum CardOrder
{
    [JsonStringEnumMemberName("sequential")]
    Sequential,

    [JsonStringEnumMemberName("random")]
    Random,
}
