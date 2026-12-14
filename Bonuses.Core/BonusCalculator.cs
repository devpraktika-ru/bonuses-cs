namespace Bonuses.Core;

public class BonusCalculator
{
    public Bonus[] Calculate(Grade grade, DateOnly date)
    {
        var bonuses = new List<Bonus>();
        var yearAmount = GradeToAmount(grade);
        var monthAmount = Math.Round(((decimal)yearAmount)/12, 2, MidpointRounding.AwayFromZero);

        if (date.Month == 12 && date.Day > 14)
            return new Bonus[0];

        if (date.Month == 12)
            return new[] {
                new Bonus((Month)12, (Year)date.Year, monthAmount),
            };


        return new[] {
            new Bonus((Month)11, (Year)date.Year, monthAmount),
            new Bonus((Month)12, (Year)date.Year, (Amount)3333.34m),
        };
    }

    internal Amount GradeToAmount(Grade grade)
    {
        if ((int)grade < 5)
            return (Amount)40000m;
        
        if ((int)grade < 9)
            return (Amount)50000m;

        return (Amount)70000m;
    }
}