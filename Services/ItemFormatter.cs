using System.Text;
using LABOOP2.Models;

namespace LABOOP2.Services;

/// <summary>Перетворює результати пошуку на текст для поля виводу.</summary>
public static class ItemFormatter
{
    public static string Format(IReadOnlyList<XmlItem> items)
    {
        var builder = new StringBuilder();

        for (int i = 0; i < items.Count; i++)
        {
            var item = items[i];
            builder.AppendLine($"{i + 1}. <{item.Element}> {JoinAttributes(item)}");

            foreach (var child in item.Children)
                builder.AppendLine($"        <{child.Element}> {JoinAttributes(child)}");

            builder.AppendLine();
        }

        return builder.ToString();
    }

    private static string JoinAttributes(XmlItem item) =>
        string.Join("; ", item.Attributes.Select(pair => $"{pair.Key} = {pair.Value}"));
}
