# NOVA

## Проект по созданию интерпретаnора на C#

На текущей итерации реализованы: лексический анализатор, парсер языка и стековая виртуальная машина.

**Документация:**

Спецификация языка: https://github.com/MerBasNik/Nova/blob/iteration_2/docs/specification.md

Спецификация виртуальной машины: https://github.com/MerBasNik/Nova/blob/iteration_2/docs/virtual-machine.md


**Исходный код:**

Лексер: https://github.com/MerBasNik/Nova/tree/iteration_2/src/Lexemes

Парсер: https://github.com/MerBasNik/Nova/tree/iteration_2/src/Parsing

VM: https://github.com/MerBasNik/Nova/tree/iteration_2/src/VirtualMachine

Command Line Interface: https://github.com/MerBasNik/Nova/tree/iteration_2/src/Interpreter


**Тесты:**

Тесты лексера: https://github.com/MerBasNik/Nova/tree/iteration_2/tests/Lexemes.UnitTests

Тесты VM: https://github.com/MerBasNik/Nova/tree/iteration_2/tests/VirtualMachine.UnitTests

Приемочные тесты: https://github.com/MerBasNik/Nova/tree/iteration_2/tests/Interpreter.AcceptanceTests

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
