using LABOOP2.Models;

namespace LABOOP2.Services;

/// <summary>
/// Правило відбору, спільне для всіх стратегій.
/// Стратегії відрізняються тим, ЯК вони читають XML, а не тим, що вважається збігом.
/// Правило: кожне ключове слово має зустрітися хоча б в одному з обраних атрибутів
/// головного вузла або його дочірніх вузлів (без урахування регістру).
/// </summary>
public static class ItemMatcher
{
    public static bool IsMatch(XmlItem item, SearchCriteria criteria)
    {
        var values = CollectValues(item, criteria.SelectedAttributes).ToList();

        return criteria.Words.All(word =>
            values.Any(value => value.Contains(word, StringComparison.CurrentCultureIgnoreCase)));
    }

    private static IEnumerable<string> CollectValues(XmlItem item, HashSet<string> selected)
    {
        foreach (var attribute in item.Attributes)
        {
            if (selected.Contains(item.KeyOf(attribute.Key)))
                yield return attribute.Value;
        }

        foreach (var child in item.Children)
        {
            foreach (var value in CollectValues(child, selected))
                yield return value;
        }
    }
}
