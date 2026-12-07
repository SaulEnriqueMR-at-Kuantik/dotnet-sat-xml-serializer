using System.Text.Json.Serialization;
using System.Xml.Serialization;
using MongoDB.Bson.Serialization.Attributes;

namespace KpacModels.Shared.XmlProcessing.Serializer;

public abstract class NodoConEsquemas
{
    public const string XsiNs = "http://www.w3.org/2001/XMLSchema-instance";
    
    [JsonIgnore]
    [BsonIgnore]
    [XmlNamespaceDeclarations]
    public XmlSerializerNamespaces Xmlns { get; set; } = new();

    [JsonIgnore]
    [BsonIgnore]
    [XmlAttribute("schemaLocation", Namespace = XsiNs)]
    public string? SchemaLocation { get; set; }

    protected abstract IEnumerable<EsquemaXml> ObtenerEsquemas();

    public virtual void AplicarEsquemas()
    {
        var esquemas = ObtenerEsquemas().ToList();

        Xmlns = new XmlSerializerNamespaces();
        Xmlns.Add("xsi", XsiNs);
        foreach (var e in esquemas)
            Xmlns.Add(e.Prefijo, e.Namespace);

        SchemaLocation = string.Join(" ", esquemas.Select(e => $"{e.Namespace} {e.UrlXsd}"));
    }
}