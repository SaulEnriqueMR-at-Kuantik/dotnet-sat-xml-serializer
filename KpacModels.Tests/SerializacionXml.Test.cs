using KpacModels.Shared.Models.Comprobante;
using KpacModels.Shared.XmlProcessing.Serializer;
using KpacModels.Tests.Helper;

namespace KpacModels.Tests;

public class Tests
{
    private List<Comprobante40>? _comprobantes => [];
    [SetUp]
    public void Setup()
    {
        Assert.That(_comprobantes, Is.Not.Null);
        //Assert.That(_comprobantes.Count, Is.GreaterThan());

        foreach (var comprobante in _comprobantes)
        {
            var xml = CfdiSerializer.CreateXml(comprobante);
            Assert.That(xml, Is.Not.Null);
            
        }
    }

    private string _xml = FileHelper.GetTFD();
    [Test]
    public void Test1()
    {
        var tfd = CfdiSerializer.DeserializeXmlToTfd(_xml);
        Assert.That(tfd, Is.Not.Null);
    }
}