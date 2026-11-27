using System.Text.Json.Serialization;
using System.Xml.Serialization;
using MongoDB.Bson.Serialization.Attributes;

namespace KpacModels.Shared.Models.Comprobante;

[BsonIgnoreExtraElements]
public class ImpuestoR
{
    [XmlAttribute(AttributeName = "Impuesto")]
    [JsonPropertyName("Impuesto")]
    public string Impuesto { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Importe")]
    [XmlAttribute(AttributeName = "Importe")]
    public string? Importe { get; set; }
}