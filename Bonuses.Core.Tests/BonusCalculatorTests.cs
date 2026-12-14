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
                new Bonus((Month)12, (Year)2026, (Amount)3333.33m),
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
                new Bonus((Month)12, (Year)2026, (Amount)4166.67m),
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
                new Bonus((Month)11, (Year)2026, (Amount)3333.33m),
                new Bonus((Month)12, (Year)2026, (Amount)3333.34m),
            },
            actual
        );
    }
}

public class GradeToAmountShould {
    [Fact]
    public void ConvertGradesToAmounts()
    {
        var calculator = new BonusCalculator();

        Assert.Equal((Amount)40000m, calculator.GradeToAmount((Grade)1));
        Assert.Equal((Amount)40000m, calculator.GradeToAmount((Grade)2));
        Assert.Equal((Amount)40000m, calculator.GradeToAmount((Grade)3));
        Assert.Equal((Amount)40000m, calculator.GradeToAmount((Grade)4));
        Assert.Equal((Amount)50000m, calculator.GradeToAmount((Grade)5));
        Assert.Equal((Amount)50000m, calculator.GradeToAmount((Grade)6));
        Assert.Equal((Amount)50000m, calculator.GradeToAmount((Grade)7));
        Assert.Equal((Amount)50000m, calculator.GradeToAmount((Grade)8));
        Assert.Equal((Amount)70000m, calculator.GradeToAmount((Grade)9));
        Assert.Equal((Amount)70000m, calculator.GradeToAmount((Grade)10));
    }
}