namespace Bonuses.Core;

public sealed record Grade
{
    private readonly int _value;

    public Grade(int value)
    {
        if (value < 1 || value > 10)
            throw new ArgumentOutOfRangeException(nameof(value));

        _value = value;
    }

    public override string ToString() => _value.ToString();

    public static implicit operator Grade(int value) => new(value);
    public static implicit operator int(Grade grade) => grade._value;
}

public record Bonus(int Month, int Year, decimal Amount);
