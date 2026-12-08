using System.Xml;
using LABOOP2.Models;

namespace LABOOP2.Services;

/// <summary>
/// DOM-підхід: увесь документ завантажується в пам'ять (XmlDocument),
/// потім вузли вибираються XPath-запитом.
/// </summary>
public class DomSearchStrategy : IXmlSearchStrategy
{
    public string Name => "DOM (XmlDocument)";

    public List<XmlItem> Search(string xmlPath, SearchCriteria criteria)
    {
        var document = new XmlDocument();
        using (var stream = File.OpenRead(xmlPath))
        {
            document.Load(stream);
        }

        var found = new List<XmlItem>();

        // XPath "*": усі дочірні елементи кореня, тобто головні вузли
        XmlNodeList mainNodes = document.DocumentElement!.SelectNodes("*")!;

        for (int i = 0; i < mainNodes.Count; i++)
        {
            var item = ToItem((XmlElement)mainNodes[i]!, includeChildren: true);
            item.Index = i;

            if (ItemMatcher.IsMatch(item, criteria))
                found.Add(item);
        }

        return found;
    }

    private static XmlItem ToItem(XmlElement element, bool includeChildren)
    {
        var item = new XmlItem(element.LocalName);

        foreach (XmlAttribute attribute in element.Attributes)
        {
            if (attribute.Prefix == "xmlns" || attribute.Name == "xmlns") continue;
            item.Attributes[attribute.LocalName] = attribute.Value;
        }

        if (includeChildren)
        {
            foreach (XmlNode node in element.ChildNodes)
            {
                if (node is XmlElement child)
                    item.Children.Add(ToItem(child, includeChildren: false));
            }
        }

        return item;
    }
}
