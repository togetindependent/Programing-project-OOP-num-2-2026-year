using System.Xml;
using System.Xml.Linq;
using System.Xml.Xsl;

namespace LABOOP2.Services;

/// <summary>Трансформація XML у HTML за допомогою XSL-документа (XslCompiledTransform).</summary>
public static class HtmlExporter
{
    /// <summary>Перетворює весь XML-файл у HTML.</summary>
    public static void TransformFile(string xmlPath, string xslPath, string htmlPath)
    {
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Ignore };
        var xslt = new XslCompiledTransform();

        using (var xslStream = File.OpenRead(xslPath))
        using (var xslReader = XmlReader.Create(xslStream, settings))
        {
            xslt.Load(xslReader);
        }

        using var xmlStream = File.OpenRead(xmlPath);
        using var xmlReader = XmlReader.Create(xmlStream, settings);
        using var output = File.Create(htmlPath);

        xslt.Transform(xmlReader, null, output);
    }

    /// <summary>
    /// Перетворює в HTML лише знайдені головні вузли.
    /// З копії документа видаляються всі інші головні вузли, тож той самий XSL працює без змін.
    /// </summary>
    public static void TransformResults(string xmlPath, string xslPath, IEnumerable<int> itemIndexes, string htmlPath)
    {
        XDocument document;
        using (var stream = File.OpenRead(xmlPath))
        {
            document = XDocument.Load(stream);
        }

        var keep = itemIndexes.ToHashSet();
        var mainNodes = document.Root!.Elements().ToList();

        for (int i = 0; i < mainNodes.Count; i++)
        {
            if (!keep.Contains(i))
                mainNodes[i].Remove();
        }

        string tempXml = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".xml");
        try
        {
            document.Save(tempXml);
            TransformFile(tempXml, xslPath, htmlPath);
        }
        finally
        {
            if (File.Exists(tempXml))
                File.Delete(tempXml);
        }
    }
}
