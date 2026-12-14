# bonuses-cs
Учебный проект: бонусная система на C#, разработанная с помощью TDD

## Установка

```nix
{ pkgs ? import <nixpkgs> { } }:
pkgs.mkShell {
  nativeBuildInputs = with pkgs.buildPackages; [
    dotnetCorePackages.sdk_11_0
  ];
}
```

## Решение и проекты

```bash
dotnet new sln -n Bonuses
dotnet new classlib -n Bonuses.Core -o Bonuses.Core
dotnet new xunit -n Bonuses.Core.Tests -o Bonuses.Core.Tests
dotnet sln add Bonuses.Core Bonuses.Core.Tests
dotnet add Bonuses.Core.Tests reference Bonuses.Core
```

## Задача

Топ-менеджмент компании решил сделать бонусную систему для сотрудников.
Каждому сотруднику, в зависимости от его грейда и стажа выделяется сумма на год.
Она равномерно распределяется по месяцам (допускаются отклонения в копейках, чтобы справиться с ошибками округления).
Надо реализовать эту бонусную систему.

Если сотрудник устраивается на работу, для него генерируются пропорциональные начисления до конца года.
Если он устроился с 1 по 14 числа, то с текущего месяца.
Если он устроился с 15 числа, то со следующего месяца.
В начале января формируется сумма на весь год.

Зависимость годовой суммы от грейда (1–10):

| Грейд | Сумма |
|------:|------:|
|   1–4 | 40000 |
|   5–8 | 50000 |
|  9–10 | 70000 |

Написать метод, который получает на вход текущий грейд и дату, и формирует список платежей до конца года.
Дата — либо дата устройства на работу, либо дата запуска скрипта в начале года (гарантированно до 15 января).

Сумма платежей за целый год должна соответствовать сумме во второй колонке.
Если месяцев меньше, сумма должна пропорционально уменьшиться.
Округление в сторону ближайшего целого, 5 округляется в большую сторону.

Сумма последнего месяца должна компенсировать недостачу или избыток копеек за предыдущие месяцы.

## Реализация

### Классы без тестов

Тесты нужны, но мы их пропустим из-за нехватки времени.
Реализуем простые класс-обёртки:

```cs
public sealed record Grade
{
    private readonly int _value;

    public Grade(int value)
    {
        if (value < 1 || value > 10)
            throw new ArgumentOutOfRangeException(nameof(value));

        _value = value;
    }

    public static implicit operator Grade(int value) => new(value);
    public static implicit operator int(Grade grade) => grade._value;
}

public record Bonus(int Month, int Year, int Amount);
```

### Заглушка

Реализуем заглушку для метода, который мы хотим разработать.
По канону принято начинать с тестового метода, но Intellisense мешает такому подходу.

```cs
public class BonusCalculator
{
    public Bonus[] Calculate(Grade grade, DateOnly date)
    {
        throw new NotImplementedException();
    }
}
```

### Первый тест проверяет тривиальный случай

Теперь можем написать первый тест.
Для даты 15 декабря и больше метод `Calculate()`
возвращает пустой массив:

```cs
public class CalculateShould
{
    [Fact]
    public void ReturnEmptyArray_When15Dec()
    {
        var bonusCalculator = new BonusCalculator();
        
        var actual = bonusCalculator.Calculate(new Grade(2), new DateOnly(2026, 12, 15));

        Assert.Empty(actual);
    }
}
```

Он падает.
Пишем простейший код,  который позволит тесту пройти.

```cs
public Bonus[] Calculate(Grade grade, DateOnly date)
{
    return new Bonus[0];
}
```

### Чуть более сложный случай

На 14 декабря `Calculate()` должен вернуть массив из одного элемента.
Месяц 12, год 2026, сумма 3333,33.

```cs
[Fact]
public void ReturnSingleItem_WhenGrade2And14Dec()
{
    var bonusCalculator = new BonusCalculator();
    
    var actual = bonusCalculator.Calculate(new Grade(2), new DateOnly(2026, 12, 14));

    Assert.Equal(
        new [] {
            new Bonus(12, 2026, 3333.33m),
        },
        actual
    );
}
```

Тест падает.
Допишем минимальную логику:

```cs
if (date.Month == 12 && date.Day > 14)
    return new Bonus[0];

return new[] {
    new Bonus(12, date.Year, 3333.33m),
};
```

### Охватываем грейд 5

Пишем похожий текст для грейда 5.
Сумма должна поменяться на 4166,67.

```cs
[Fact]
public void ReturnSingleItem_WhenGrade5And14Dec()
{
    var bonusCalculator = new BonusCalculator();
    
    var actual = bonusCalculator.Calculate(new Grade(5), new DateOnly(2026, 12, 14));

    Assert.Equal(
        new [] {
            new Bonus(12, 2026, 4166.67m),
        },
        actual
    );
}
```

Настало время написать метод перевода грейда в годовую сумму:

```cs
internal Amount AmountByGrade(Grade grade)
{
    throw new NotImplementedException();
}
```

Чтобы метод `internal` был доступен тестам, добавим атрибут:

```cs
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Bonuses.Core.Tests")]
```

Пишем тест:

```cs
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
//        Assert.Equal(70000m, calculator.GradeToAmount((Grade)9));
//        Assert.Equal(70000m, calculator.GradeToAmount((Grade)10));
    }
}
```

Тест падает.
Дописываем код:

```cs
internal decimal GradeToAmount(Grade grade)
{
    if ((int)grade < 5)
        return 40000m;
    
    if ((int)grade < 9)
        return 50000m;

    return 70000m;
}
```

Тест проходит.
Теперь дописываем первоначальный код:

```cs
  public Bonus[] Calculate(Grade grade, DateOnly date)
  {
      if (date.Month == 12 && date.Day > 14)
          return new Bonus[0];

      var yearAmount = GradeToAmount(grade);
      var monthAmount = Math.Round(((decimal)yearAmount)/12, 2, MidpointRounding.AwayFromZero);

      return new[] {
          new Bonus(12, date.Year, monthAmount),
      };
  }
```

### Пишем тест для ноября

```cs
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
```

Вводим понятие «месяц платежа».
Реализуем ноябрь целиком:

```cs
public Bonus[] Calculate(Grade grade, DateOnly date)
{
    var firstMonth = date.Day >= 15 ? date.Month + 1 : date.Month;
    var monthCount = 12 - firstMonth + 1;

    if (monthCount == 0)
      return Array.Empty<Bonus>();

    var yearAmount = GradeToAmount(grade);
    var monthAmount = Math.Round(yearAmount / 12, 2, MidpointRounding.AwayFromZero);
    var partialAmount = Math.Round(yearAmount * monthCount / 12, 2, MidpointRounding.AwayFromZero);

    var bonuses = new List<Bonus>();

    for (var month = firstMonth; month < 12; month++)
    {
      bonuses.Add()
    }

    if (month == 12)
        return new[] { new Bonus(12, date.Year, monthAmount) };

    return new[] {
        new Bonus(11, date.Year, monthAmount),
        new Bonus(12, date.Year, 3333.34m),
    };
}
```