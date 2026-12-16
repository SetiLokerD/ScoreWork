# Практическая работа 8 — Юнит-тестирование C#

Вариант 5: Группы и победитель.

## Команды запуска

dotnet test ScoreLibrary.XUnitTests/ScoreLibrary.XUnitTests.csproj
dotnet test ScoreLibrary.NUnitTests/ScoreLibrary.NUnitTests.csproj

## Проверка дефекта

В методе `BestCategory` условие выбора при равных суммах было изменено
с `StringComparer.Ordinal.Compare(g.Key, best.Key) < 0` на `> 0`.
Это нарушило правило выбора категории с меньшим порядковым именем при равенстве сумм.
Тест `BestCategory_Tie_ReturnsSmallerOrdinalKey` упал в обоих наборах:
ожидалось `"Alpha"`, получено `"Beta"`.
После возврата `<` оба набора снова проходят (22/22).
