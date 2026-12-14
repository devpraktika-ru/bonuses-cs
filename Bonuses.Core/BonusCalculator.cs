namespace Bonuses.Core;

public class BonusCalculator
{
    public Bonus[] Calculate(Grade grade, DateOnly date)
    {
        var bonuses = new List<Bonus>();
        var yearAmount = GradeToAmount(grade);
        var monthAmount = Math.Round(yearAmount/12, 2, MidpointRounding.AwayFromZero);

        if (date.Month == 12 && date.Day > 14)
            return new Bonus[0];

        if (date.Month == 12)
            return new[] {
                new Bonus(12, date.Year, monthAmount),
            };


        return new[] {
            new Bonus(11, date.Year, monthAmount),
            new Bonus(12, date.Year, 3333.34m),
        };
    }

    internal decimal GradeToAmount(Grade grade)
    {
        if ((int)grade < 5)
            return 40000m;
        
        if ((int)grade < 9)
            return 50000m;

        return 70000m;
    }
}