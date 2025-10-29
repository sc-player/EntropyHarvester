namespace EntropyHarvester.Code.Options;

public class OptionValue<T>(string name, T value)
{
    public string Name { get; set; } = name;
    public T Value { get; set; } = value;
}
