namespace Bonuses.Core;

public sealed record Month
{
    private readonly int _value;

    private Month(int value)
    {
        if (value < 1 || value > 12)
            throw new ArgumentOutOfRangeException(nameof(value));

        _value = value;
    }

    public override string ToString() => _value.ToString();

    public static implicit operator Month(int value) => new(value);
    public static implicit operator int(Month month) => month._value;
}

public sealed record Year
{
    private readonly int _value;

    private Year(int value)
    {
        if (value < 2026 || value > 2040)
            throw new ArgumentOutOfRangeException(nameof(value));

        _value = value;
    }

    public override string ToString() => _value.ToString();

    public static implicit operator Year(int value) => new(value);
    public static implicit operator int(Year year) => year._value;
}

public sealed record Amount
{
    private readonly decimal _value;

    private Amount(decimal value)
    {
        if (value <= 0 || value > 100000)
            throw new ArgumentOutOfRangeException(nameof(value));

        _value = value;
    }

    public override string ToString() => _value.ToString();

    public static implicit operator Amount(decimal value) => new(value);
    public static implicit operator decimal(Amount amount) => amount._value;
}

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

public record Bonus(Month Month, Year Year, Amount Amount);
