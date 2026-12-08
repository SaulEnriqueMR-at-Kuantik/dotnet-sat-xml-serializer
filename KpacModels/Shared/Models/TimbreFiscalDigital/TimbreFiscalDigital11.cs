using System.Text.Json.Serialization;
using System.Xml.Serialization;
using KPac.Domain.Constants;
using KpacModels.Shared.Models.Constants;
using KpacModels.Shared.XmlProcessing.Serializer;
using MongoDB.Bson.Serialization.Attributes;

namespace KpacModels.Shared.Models.TimbreFiscalDigital;

[XmlRoot(ElementName = "TimbreFiscalDigital", Namespace = Namespaces.TfdLocation)]
public class TimbreFiscalDigital11 : NodoConEsquemas
{
    [XmlAttribute(AttributeName = "Version")]
    [JsonPropertyName("Version")]
    public string Version { get; set; }
    
    [XmlAttribute(AttributeName = "UUID")]
    [JsonPropertyName("Uuid")]
    public string Uuid { set; get; }
    
    /*[XmlAttribute(AttributeName = "FechaTimbrado")]
    [JsonPropertyName("FechaTimbrado")]
    public DateTime FechaTimbrado { get; set; }*/
    [XmlIgnore]
    [JsonPropertyName("FechaTimbrado")]
    public DateTime FechaTimbrado { get; set; }
    
    [JsonIgnore]
    [XmlAttribute(AttributeName = "FechaTimbrado")]
    public string? FechaTimbradoXml
    {
        get => FechaTimbrado.ToString(DateIsoFormats.ISO_8601);
        set
        {
            if (value != null) FechaTimbrado = DateTime.Parse(value);
        }
    }
    
    
    [XmlAttribute(AttributeName = "RfcProvCertif")]
    [JsonPropertyName("RfcProvCertif")]
    public string RfcProvCertif { set; get; }
    
    [XmlAttribute(AttributeName = "NoCertificadoSAT")]
    [JsonPropertyName("NoCertificadoSat")]
    public string NoCertificadoSat { set; get; }
    
    [XmlAttribute(AttributeName = "SelloSAT")]
    [JsonPropertyName("SelloSat")]
    public string SelloSat { set; get; }
    
    [XmlAttribute(AttributeName = "SelloCFD")]
    [JsonPropertyName("SelloCfd")]
    public string SelloCfd {  set; get; }
    
    

    // XmlSerializer omite un xmlns:xsi "redundante" si la raíz ya lo declaró.
    // Como en Nodo2 es obligatorio, se fuerza como atributo en el namespace de xmlns.
    [JsonIgnore]
    [BsonIgnore]
    [XmlAttribute("xsi", Namespace = "http://www.w3.org/2000/xmlns/")]
    public string XsiDecl { get; set; } = XsiNs;

    public TimbreFiscalDigital11() => AplicarEsquemas(); // esquemas fijos

    protected override IEnumerable<EsquemaXml> ObtenerEsquemas()
    {
        yield return EsquemaXml.TimbreFiscalDigital11;
    }
    
    
}