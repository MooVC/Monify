namespace Monify.Compatibility;

using System.Text.Json;

internal static class Program
{
    private static void Main()
    {
        const int Expected = 42;

        Age age = Expected;
        int value = age;

        if (value != Expected)
        {
            throw new InvalidOperationException("The generated conversions did not preserve the age.");
        }

        string json = JsonSerializer.Serialize(age);
        Age restored = JsonSerializer.Deserialize<Age>(json);

        if (json != "42" || restored != age)
        {
            throw new InvalidOperationException("The generated JSON converter did not round-trip the age as a number.");
        }
    }
}

[Monify<int>]
public readonly partial struct Age;