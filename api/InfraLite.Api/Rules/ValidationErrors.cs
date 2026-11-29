namespace InfraLite.Api.Rules;

/// <summary>
/// Error messages per field. The keys are the camelCase JSON field names (roadCode, name, ...)
/// so the web app can show each message under the right input.
/// </summary>
public class ValidationErrors
{
    private readonly Dictionary<string, List<string>> _errors = new();

    public bool IsValid => _errors.Count == 0;

    public void Add(string field, string message)
    {
        if (!_errors.TryGetValue(field, out var list))
            _errors[field] = list = new List<string>();
        list.Add(message);
    }

    public bool Has(string field) => _errors.ContainsKey(field);

    public IReadOnlyList<string> For(string field) =>
        _errors.TryGetValue(field, out var list) ? list : Array.Empty<string>();

    public IReadOnlyDictionary<string, List<string>> All => _errors;
}
