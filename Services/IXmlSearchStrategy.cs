using LABOOP2.Models;

namespace LABOOP2.Services;

/// <summary>
/// Шаблон Strategy: спільний інтерфейс для трьох способів аналізу XML.
/// </summary>
public interface IXmlSearchStrategy
{
    string Name { get; }

    /// <summary>Повертає головні вузли, які відповідають критеріям пошуку.</summary>
    List<XmlItem> Search(string xmlPath, SearchCriteria criteria);
}

/// <summary>
/// Контекст шаблону Strategy: зберігає поточну стратегію і делегує їй роботу.
/// Інтерфейс користувача нічого не знає про SAX, DOM чи LINQ.
/// </summary>
public class SearchContext
{
    private IXmlSearchStrategy _strategy;

    public SearchContext(IXmlSearchStrategy strategy)
    {
        _strategy = strategy;
    }

    public string StrategyName => _strategy.Name;

    public void SetStrategy(IXmlSearchStrategy strategy) => _strategy = strategy;

    public List<XmlItem> Execute(string xmlPath, SearchCriteria criteria) =>
        _strategy.Search(xmlPath, criteria);
}
