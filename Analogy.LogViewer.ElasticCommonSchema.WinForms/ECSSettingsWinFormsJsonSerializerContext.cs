using System.Text.Json.Serialization;

namespace Analogy.LogViewer.ElasticCommonSchema
{
    [JsonSerializable(typeof(ECSSettings))]
    internal sealed partial class ECSSettingsWinFormsJsonSerializerContext : JsonSerializerContext
    {
    }
}