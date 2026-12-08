# NOVA

## Проект по созданию интерпретатора на C#

В третьей итерации Nova поддерживает переменные и функции. Лексический анализатор формирует поток токенов, парсер строит AST, а генератор преобразует AST в байт-код стековой виртуальной машины.

**Документация**

- [Спецификация языка](docs/specification.md)
- [Спецификация виртуальной машины](docs/virtual-machine.md)

**Исходный код**

- [Лексер](src/Lexemes)
- [Парсер](src/Parsing)
- [AST](src/Ast)
- [Генератор байт-кода](src/VirtualMachineCodegen)
- [Виртуальная машина](src/VirtualMachine)
- [Консольный интерпретатор](src/Interpreter)

**Тесты**

- [Тесты лексера](tests/Lexemes.UnitTests)
- [Тесты генератора байт-кода](tests/VirtualMachineCodegen.UnitTests)
- [Тесты виртуальной машины](tests/VirtualMachine.UnitTests)
- [Приёмочные тесты](tests/Interpreter.AcceptanceTests)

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
