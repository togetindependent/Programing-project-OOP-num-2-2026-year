using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace LABOOP2.Models;

/// <summary>
/// Один XML-елемент: або головний вузол (наприклад, employee),
/// або його дочірній вузол (наприклад, education).
/// Усі три стратегії (SAX, DOM, LINQ) повертають результат у цьому вигляді.
/// </summary>
public class XmlItem
{
    public XmlItem(string element)
    {
        Element = element;
    }

    /// <summary>Ім'я елемента в XML, наприклад "employee".</summary>
    public string Element { get; }

    /// <summary>Порядковий номер головного вузла серед дітей кореня (з 0).</summary>
    public int Index { get; set; }

    /// <summary>Атрибути елемента: ім'я -> значення. Їх кількість у різних вузлів різна.</summary>
    public Dictionary<string, string> Attributes { get; } = new();

    /// <summary>Дочірні елементи (другий рівень структури).</summary>
    public List<XmlItem> Children { get; } = new();

    /// <summary>Ключ атрибута у вигляді "employee/@fullName".</summary>
    public string KeyOf(string attributeName) => $"{Element}/@{attributeName}";
}

/// <summary>Параметри пошуку: ключові слова та атрибути, у яких шукати.</summary>
public class SearchCriteria
{
    public SearchCriteria(string keywords, IEnumerable<string> selectedAttributes)
    {
        Words = keywords.Split(new[] { ' ', '\t', ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
        SelectedAttributes = new HashSet<string>(selectedAttributes);
    }

    public string[] Words { get; }

    public HashSet<string> SelectedAttributes { get; }
}

/// <summary>Один пункт списку атрибутів (прапорець) на екрані.</summary>
public class AttributeOption : INotifyPropertyChanged
{
    private bool _isSelected;

    public AttributeOption(string key)
    {
        Key = key;
    }

    /// <summary>Наприклад "education/@institution".</summary>
    public string Key { get; }

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected == value) return;
            _isSelected = value;
            OnPropertyChanged();
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
