using System.Text.Json.Serialization;
using System.Xml.Serialization;
using KpacModels.Shared.Models.Constants;
using MongoDB.Bson.Serialization.Attributes;

namespace KpacModels.Shared.Models.Comprobante.Complementos.Donatorias;


[BsonIgnoreExtraElements]
[XmlRoot(ElementName = "Donatarias", Namespace = Namespaces.Donatarias11)]
public class Donatarias11
{
    [XmlAttribute(AttributeName = "version")]
    [JsonPropertyName("Version")]
    public string Version { get; set; }
    
    [XmlAttribute(AttributeName = "noAutorizacion")]
    [JsonPropertyName("NoAutorizacion")]
    public string NoAutorizacion { set; get; }
    
    [XmlAttribute(AttributeName = "fechaAutorizacion")]
    [JsonPropertyName("FechaAutorizacion")]
    public string FechaAutorizacion { set; get; }
    
    [XmlAttribute(AttributeName = "leyenda")]
    [JsonPropertyName("Leyenda")]
    public string Leyenda { set; get; }
}