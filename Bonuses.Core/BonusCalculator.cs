namespace Bonuses.Core;

public class BonusCalculator
{
    public Bonus[] Calculate(Grade grade, DateOnly date)
    {
        var firstMonth = date.Day >= 15 ? date.Month + 1 : date.Month;
        var monthCount = 12 - firstMonth + 1;

        if (monthCount == 0)
            return Array.Empty<Bonus>();

        var yearAmount = GradeToAmount(grade);
        var monthAmount = Math.Round(yearAmount / 12, 2, MidpointRounding.AwayFromZero);

        var bonuses = new List<Bonus>();

        for (var month = firstMonth; month < 12; month++)
        {
            bonuses.Add(new Bonus(month, date.Year, monthAmount));
        }

        var partialAmount = Math.Round(yearAmount * monthCount / 12, 2, MidpointRounding.AwayFromZero);
        var lastAmount = partialAmount - monthAmount * (monthCount - 1);
        bonuses.Add(new Bonus(12, date.Year, lastAmount));

        return bonuses.ToArray();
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