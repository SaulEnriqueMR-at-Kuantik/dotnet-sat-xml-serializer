using KpacModels.Shared.Models.Comprobante;
using KpacModels.Shared.XmlProcessing.Serializer;
using KpacModels.Tests.Helper;

namespace KpacModels.Tests;

public class Tests
{
    List<Comprobante40>? _comprobantes => FileHelper.GetComprobantes();
    [SetUp]
    public void Setup()
    {
        Assert.That(_comprobantes, Is.Not.Null);
        Assert.That(_comprobantes.Count, Is.GreaterThan(0));

        foreach (var comprobante in _comprobantes)
        {
            var xml = CfdiSerializer.CreateXml(comprobante);
            Assert.That(xml, Is.Not.Null);
            
        }
    }

    [Test]
    public void Test1()
    {
        Assert.Pass();
    }
}