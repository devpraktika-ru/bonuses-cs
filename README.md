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

