using KpacModels.Shared.Models.Constants;

namespace KpacModels.Shared.XmlProcessing.Serializer;

public readonly record struct EsquemaXml(string Prefijo, string Namespace, string UrlXsd)
{
    public static readonly EsquemaXml TimbreFiscalDigital11 =
        new(Namespaces.TfdPrefijo, Namespaces.TfdLocation, Namespaces.TfdSchemaLocation);
    
    
    public static readonly EsquemaXml Comprobante40 =
        new(Namespaces.CfdiPrefijo, Namespaces.CfdiLocation, Namespaces.CfdiSchemaLocation);

    public static EsquemaXml Pagos20 = new(Namespaces.PagosPrefijo, Namespaces.Pagos20, Namespaces.SchemaPagos);
    
    public static EsquemaXml Nomina12 = new(Namespaces.NominaPrefijo, Namespaces.Nomina12, Namespaces.SchemaNomina);
    
    public static EsquemaXml ComercioExterior20 = new(Namespaces.ComercioExtPrefijo, Namespaces.ComercioExterior20, Namespaces.SchemaComExt);

    public static EsquemaXml Donatarias =
        new(Namespaces.DonatariasPrefijo, Namespaces.Donatarias11, Namespaces.SchemaDonatarias11);

    public static EsquemaXml CartaPorte =
        new(Namespaces.CartaPortePrefijo, Namespaces.CartaPorte31, Namespaces.SchemaCartaPorte);

    public static EsquemaXml LeyendasFiscales =
        new(Namespaces.LeyendasPrefijo, Namespaces.Leyendas10, Namespaces.SchemaLeyendas);
    public static EsquemaXml ImpuestosLocales = new(Namespaces.ImpuestosLocPrefijo, Namespaces.ImpuestosLocales10, Namespaces.SchemaImpuestos);
    public static EsquemaXml HidrocarburosPetroliferos = new(Namespaces.HidrocarburosPetroliferosPrefijo, Namespaces.HidrocarburosPetroliferos, Namespaces.SchemaHidrocarburosPetroliferos);
}