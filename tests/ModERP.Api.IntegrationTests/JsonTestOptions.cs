using Xunit;

using System.Text.Json;
using System.Text.Json.Serialization;

namespace ModERP.Api.IntegrationTests;

internal static class JsonTestOptions
{
    public static readonly JsonSerializerOptions Default = new(JsonSerializerDefaults.Web)
    {
        Converters =
        {
            new JsonStringEnumConverter()
        }
    };
}
