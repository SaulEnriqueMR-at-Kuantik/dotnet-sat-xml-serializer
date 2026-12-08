using System.Text.Json;
using KpacModels.Shared.Models.Comprobante;

namespace KpacModels.Tests.Helper;

public static class FileHelper
{
    public static List<Comprobante40>? GetComprobantes()
    {
        string filePath = "./Data/cfdi.json";
        string jsonString = File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), filePath));

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        List<Comprobante40>? comprobantes = JsonSerializer.Deserialize<List<Comprobante40>>(jsonString, options);
        return comprobantes;
    }

    public static string GetTFD()
    {
        string filePath = "./Data/tfd.xml";
        string jsonString = File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), filePath));

        return jsonString;
    }
}