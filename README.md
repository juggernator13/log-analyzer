# logtool

[![CI](https://github.com/juggernator13/log-analyzer/actions/workflows/ci.yml/badge.svg)](https://github.com/juggernator13/log-analyzer/actions/workflows/ci.yml)
[![Release](https://img.shields.io/github/v/release/juggernator13/log-analyzer)](https://github.com/juggernator13/log-analyzer/releases/latest)

Консольная утилита на .NET 10 для анализа лог-файлов. Читает несколько файлов параллельно и потоково, не загружая их в память целиком, и показывает сводку: уровни логирования, источники ошибок, время выполнения запросов, самые частые ошибки. Битые строки не роняют программу, а учитываются отдельно. По Ctrl+C выводит частичный отчёт.

## Установка

Готовый бинарник для Linux x64, установка .NET не нужна:

```bash
curl -L -o ~/.local/bin/logtool \
  https://github.com/juggernator13/log-analyzer/releases/latest/download/logtool-linux-x64
chmod +x ~/.local/bin/logtool
```

Через Docker:

```bash
docker build -f src/LogAnalyzer/Dockerfile -t logtool .
docker run --rm -it -v "$PWD/logs:/logs:ro" logtool /logs
```

## Использование
```
logtool [параметры] <файл или папка>...
```

В качестве аргументов можно передавать файлы и папки. Из папки берутся все файлы `*.log` (без вложенных папок) в алфавитном порядке. Повторяющиеся пути обрабатываются один раз.

Примеры использования:
```bash
logtool app1.log app2.log              # несколько файлов
logtool /var/log/myapp/                # все *.log из папки
logtool --parallel 8 --top 10 logs/    # 8 файлов одновременно, топ-10 ошибок
logtool --out report.json logs/        # дополнительно сохранить отчёт в JSON
```

| Параметр | По умолчанию | Описание |
|---|---|---|
| `--parallel <N>` | `4` | Сколько файлов обрабатывается одновременно |
| `--top <N>` | `5` | Сколько позиций выводить в топах |
| `--out <путь>` | — | Сохранить отчёт в JSON |

Коды возврата: `0` — успешно, `1` — ошибка в аргументах, `2` — часть файлов не удалось прочитать, `130` — прервано через Ctrl+C.

Пример вывода:

```
=== Summary ===
Lines 1000000, parsed 990046, malformed 9954
Period: 2026-11-01 01:00:00.012 - 2026-11-01 08:56:31.447

=== Top 5 Error Sources ===
1. PaymentService 35702
2. OrderService 35521

=== Top 5 Errors ===
1. Payment for order # failed: timeout after # ms  31188
2. Order # not found  31027
```

Числа в сообщениях заменяются на `#`, поэтому одинаковые ошибки с разными ID считаются вместе.

## Формат логов

```
2026-11-01 01:00:00.670 | ERROR | CatalogService | 2814 | Email to user 69799 sent
  время (с мс)            уровень  источник        мс или -  сообщение
```

Строки другого формата считаются битыми: они подсчитываются отдельно, а первые три из каждого файла попадают в отчёт как примеры.

## Как устроено

Файлы обрабатываются через `Parallel.ForEachAsync`. Параметр `--parallel` задаёт `MaxDegreeOfParallelism`: сколько файлов читается одновременно.

```
файл 1 ──► FileStats 1 ─┐
файл 2 ──► FileStats 2 ─┼──► слияние в одном потоке ──► TotalStats
файл 3 ──► FileStats 3 ─┘    после завершения всех задач
```

- У каждого файла свой объект статистики, который используется только внутри своей задачи. Общего изменяемого состояния нет, поэтому блокировки не нужны.
- Результаты записываются в массив по индексу файла, поэтому порядок в отчёте совпадает с порядком аргументов.
- Общий счётчик строк для индикатора прогресса увеличивается через `Interlocked`.
- Файлы читаются построчно (`File.ReadLinesAsync`), и расход памяти не зависит от их размера. Отмена передаётся через `CancellationToken`, файлы закрываются и при прерывании.

```
src/LogAnalyzer/
├── Parsing/      разбор строки лога
├── Analysis/     чтение файлов и статистика
├── Reporting/    отчёт в консоль и JSON
└── Program.cs    аргументы, Ctrl+C, коды возврата
tests/            unit-тесты (xUnit)
tools/            генератор тестовых логов
```

## Разработка

```bash
dotnet build
dotnet test
python3 tools/gen_logs.py logs/app1.log 1000000   # тестовый лог на 1 млн строк
```

CI запускает сборку и тесты на каждый pull request. При пуше тега `v*` собирается бинарник и публикуется в [Releases](https://github.com/juggernator13/log-analyzer/releases).

## Стек

C# / .NET 10 · xUnit · Docker · GitHub Actions
