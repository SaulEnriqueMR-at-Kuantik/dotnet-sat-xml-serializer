using KpacModels.Shared.Models.Comprobante.Complementos.Donatorias;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace KpacModels.Shared.Models.JsonConverter;

public class DonatariasConverter : JsonConverter<List<Donatarias11>>
{
    public override List<Donatarias11>? ReadJson(JsonReader reader, Type objectType, List<Donatarias11>? existingValue,
        bool hasExistingValue, JsonSerializer serializer)
    {
        var token = JToken.Load(reader);

        if (token.Type == JTokenType.Object)
        {
            // Caso: "LeyendasFiscales": { "LeyendasFiscales10": [ ... ] }
            var pagosArray = token["Donatarias11"] as JArray;
            if (pagosArray != null)
                return pagosArray.ToObject<List<Donatarias11>>(serializer);
        }
        else if (token.Type == JTokenType.Array)
        {
            // Caso: "LeyendasFiscales": [ ... ]
            return token.ToObject<List<Donatarias11>>(serializer);
        }

        // Por defecto, nulo
        return null;
    }
    
    public override void WriteJson(JsonWriter writer, List<Donatarias11>? value, JsonSerializer serializer)
    {
        serializer.Serialize(writer, value);
    }
}