using System.Xml.Linq;
using LABOOP2.Models;

namespace LABOOP2.Services;

/// <summary>
/// LINQ to XML: документ завантажується в XDocument, відбір робиться LINQ-запитом.
/// </summary>
public class LinqSearchStrategy : IXmlSearchStrategy
{
    public string Name => "LINQ to XML (XDocument)";

    public List<XmlItem> Search(string xmlPath, SearchCriteria criteria)
    {
        XDocument document;
        using (var stream = File.OpenRead(xmlPath))
        {
            document = XDocument.Load(stream);
        }

        return document.Root!
            .Elements()                                                   // головні вузли
            .Select((element, index) => ToItem(element, index, includeChildren: true))
            .Where(item => ItemMatcher.IsMatch(item, criteria))
            .ToList();
    }

    private static XmlItem ToItem(XElement element, int index, bool includeChildren)
    {
        var item = new XmlItem(element.Name.LocalName) { Index = index };

        foreach (var attribute in element.Attributes().Where(a => !a.IsNamespaceDeclaration))
            item.Attributes[attribute.Name.LocalName] = attribute.Value;

        if (includeChildren)
            item.Children.AddRange(element.Elements().Select(child => ToItem(child, 0, includeChildren: false)));

        return item;
    }
}
