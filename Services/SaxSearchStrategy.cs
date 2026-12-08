using System.Xml;
using LABOOP2.Models;

namespace LABOOP2.Services;

/// <summary>
/// SAX-підхід: послідовне читання файлу через XmlReader, без побудови дерева в пам'яті.
/// Глибина 0 = корінь, 1 = головні вузли (employee), 2 = їхні діти (education).
/// </summary>
public class SaxSearchStrategy : IXmlSearchStrategy
{
    public string Name => "SAX (XmlReader)";

    public List<XmlItem> Search(string xmlPath, SearchCriteria criteria)
    {
        var found = new List<XmlItem>();
        var settings = new XmlReaderSettings
        {
            IgnoreComments = true,
            IgnoreWhitespace = true,
            DtdProcessing = DtdProcessing.Ignore
        };

        using var stream = File.OpenRead(xmlPath);
        using var reader = XmlReader.Create(stream, settings);

        XmlItem? current = null;
        int index = -1;

        while (reader.Read())
        {
            if (reader.NodeType == XmlNodeType.Element)
            {
                if (reader.Depth == 1)
                {
                    // початок головного вузла
                    current = ReadElement(reader);
                    current.Index = ++index;

                    if (reader.IsEmptyElement)   // <employee ... />
                    {
                        AddIfMatch(current, criteria, found);
                        current = null;
                    }
                }
                else if (reader.Depth == 2 && current != null)
                {
                    // дочірній вузол поточного головного вузла
                    current.Children.Add(ReadElement(reader));
                }
            }
            else if (reader.NodeType == XmlNodeType.EndElement && reader.Depth == 1 && current != null)
            {
                // кінець головного вузла: усі його діти вже прочитані
                AddIfMatch(current, criteria, found);
                current = null;
            }
        }

        return found;
    }

    private static XmlItem ReadElement(XmlReader reader)
    {
        var item = new XmlItem(reader.LocalName);

        while (reader.MoveToNextAttribute())
        {
            if (reader.Prefix == "xmlns" || reader.Name == "xmlns") continue;
            item.Attributes[reader.LocalName] = reader.Value;
        }

        reader.MoveToElement();   // повернутися з атрибута на сам елемент
        return item;
    }

    private static void AddIfMatch(XmlItem item, SearchCriteria criteria, List<XmlItem> found)
    {
        if (ItemMatcher.IsMatch(item, criteria))
            found.Add(item);
    }
}
