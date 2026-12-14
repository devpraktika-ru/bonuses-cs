namespace Bonuses.Core.Tests;

public class CalculateShould
{
    [Fact]
    public void ReturnEmptyArray_When15Dec()
    {
        var bonusCalculator = new BonusCalculator();
        
        var actual = bonusCalculator.Calculate(new Grade(2), new DateOnly(2026, 12, 15));

        Assert.Empty(actual);
    }

    [Fact]
    public void ReturnSingleItem_WhenGrade2And14Dec()
    {
        var calculator = new BonusCalculator();
        
        var actual = calculator.Calculate(new Grade(2), new DateOnly(2026, 12, 14));

        Assert.Equal(
            new [] {
                new Bonus(12, 2026, 3333.33m),
            },
            actual
        );
    }

    [Fact]
    public void ReturnSingleItem_WhenGrade5And14Dec()
    {
        var calculator = new BonusCalculator();
        
        var actual = calculator.Calculate(new Grade(5), new DateOnly(2026, 12, 14));

        Assert.Equal(
            new [] {
                new Bonus(12, 2026, 4166.67m),
            },
            actual
        );
    }

    [Fact]
    public void ReturnTwoItems_WhenGrade2And14Nov()
    {
        var calculator = new BonusCalculator();
        
        var actual = calculator.Calculate(new Grade(2), new DateOnly(2026, 11, 14));

        Assert.Equal(
            new [] {
                new Bonus(11, 2026, 3333.33m),
                new Bonus(12, 2026, 3333.34m),
            },
            actual
        );
    }

    [Fact]
    public void ReturnSingleItem_WhenGrade2And15Nov()
    {
        var calculator = new BonusCalculator();
        
        var actual = calculator.Calculate(new Grade(2), new DateOnly(2026, 11, 15));

        Assert.Equal(
            new [] {
                new Bonus(12, 2026, 3333.33m),
            },
            actual
        );
    }

    [Theory]
    [InlineData(2, 40000)]
    [InlineData(5, 50000)]
    [InlineData(9, 70000)]
    public void ReturnTwelveItemsWithYearSum_WhenJan14(int grade, decimal expected)
    {
        var calculator = new BonusCalculator();

        var actual = calculator.Calculate(new Grade(grade), new DateOnly(2026, 1, 14));

        Assert.Equal(12, actual.Length);
        Assert.Equal(expected, actual.Sum(x => x.Amount));
    }

    [Fact]
    public void ReturnElevenItems_WhenGrade2AndJan15()
    {
        var calculator = new BonusCalculator();

        var actual = calculator.Calculate(new Grade(2), new DateOnly(2026, 1, 15));

        Assert.Equal(11, actual.Length);
        Assert.Equal(2, actual[0].Month);
    }
}

public class GradeToAmountShould {
    [Fact]
    public void ConvertGradesToAmounts()
    {
        var calculator = new BonusCalculator();

        Assert.Equal(40000m, calculator.GradeToAmount((Grade)1));
        Assert.Equal(40000m, calculator.GradeToAmount((Grade)2));
        Assert.Equal(40000m, calculator.GradeToAmount((Grade)3));
        Assert.Equal(40000m, calculator.GradeToAmount((Grade)4));
        Assert.Equal(50000m, calculator.GradeToAmount((Grade)5));
        Assert.Equal(50000m, calculator.GradeToAmount((Grade)6));
        Assert.Equal(50000m, calculator.GradeToAmount((Grade)7));
        Assert.Equal(50000m, calculator.GradeToAmount((Grade)8));
        Assert.Equal(70000m, calculator.GradeToAmount((Grade)9));
        Assert.Equal(70000m, calculator.GradeToAmount((Grade)10));
    }
}