# NOVA

## Проект по созданию интерпретаnора на C#

На текущей итерации реализован лексический анализатор.

Спецификация языка: https://github.com/MerBasNik/Nova/blob/iteration_1/docs/specification.md

Лексер: https://github.com/MerBasNik/Nova/blob/iteration_1/src/Lexemes

Тесты лексера: https://github.com/MerBasNik/Nova/tree/iteration_1/tests/Lexemes.UnitTests

- - -

## Сборка

Сборка консольной утилитой dotnet из .NET SDK:

```bash
# Сборка
dotnet build

# Запуск тестов
dotnet test
```

## Анализ покрытия кода тестами

Запустите скрипт и HTML-отчёт о покрытии появится в tests/coverage-report/index.html

```bash
scripts/run-tests-with-coverage
```

## Статический анализ

В проекте настроены статические анализаторы для контроля качества кода:

* Статические анализаторы подключены в файле `Directory.Build.props` — система сборки MSBuild воспринимает этот файл как общие параметры сборки всего проекта;
* В корне проекта есть файл `.editorconfig` с настройками статических анализаторов
