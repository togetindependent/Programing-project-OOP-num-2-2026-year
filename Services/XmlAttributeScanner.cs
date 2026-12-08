using System.Xml;

namespace LABOOP2.Services;

/// <summary>
/// "Підгрузка даних": переглядає обраний файл і повертає перелік атрибутів, які в ньому є.
/// Спочатку атрибути головних вузлів, потім атрибути їхніх дітей.
/// Формат ключа: "ім'я_елемента/@ім'я_атрибута".
/// </summary>
public static class XmlAttributeScanner
{
    public static List<string> Scan(string xmlPath)
    {
        var mainNodeAttributes = new SortedSet<string>(StringComparer.Ordinal);
        var childAttributes = new SortedSet<string>(StringComparer.Ordinal);

        var settings = new XmlReaderSettings
        {
            IgnoreComments = true,
            DtdProcessing = DtdProcessing.Ignore
        };

        using var stream = File.OpenRead(xmlPath);
        using var reader = XmlReader.Create(stream, settings);

        while (reader.Read())
        {
            if (reader.NodeType != XmlNodeType.Element || reader.Depth < 1 || reader.Depth > 2)
                continue;

            string element = reader.LocalName;
            var target = reader.Depth == 1 ? mainNodeAttributes : childAttributes;

            while (reader.MoveToNextAttribute())
            {
                if (reader.Prefix == "xmlns" || reader.Name == "xmlns") continue;
                target.Add($"{element}/@{reader.LocalName}");
            }

            reader.MoveToElement();
        }

        return mainNodeAttributes.Concat(childAttributes).ToList();
    }
}
