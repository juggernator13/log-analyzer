#!/usr/bin/env python3
"""Генератор тестовых логов для log-analyzer.

Использование:
    python3 gen_logs.py <файл> <число_строк> [seed]

Пример (4 файла по ~1 ГБ, примерно 12 млн строк в каждом):
    for i in 1 2 3 4; do python3 gen_logs.py logs/app$i.log 12000000 $i; done

В stdout печатает ожидаемую статистику в JSON — сверяй с отчётом.
"""
import json
import random
import sys
from datetime import datetime, timedelta

LEVELS = ["TRACE", "DEBUG", "INFO", "INFO", "INFO", "WARN", "ERROR", "FATAL"]
SOURCES = ["OrderService", "PaymentService", "UserService", "CartService",
           "CatalogService", "NotificationService", "AuthService"]
MESSAGES = [
    "Order {n} created",
    "Order {n} not found",
    "Payment for order {n} failed: timeout after {m} ms",
    "User {n} logged in",
    "User {n} registration failed: email already exists",
    "Cart {n} updated, items={m}",
    "Request GET /api/products?page={m}|size=20 returned 500",
    "Email to user {n} sent",
]


def broken_line(rnd, ts):
    kind = rnd.randrange(6)
    if kind == 0:
        return ""
    if kind == 1:
        return f"{ts} | ERROR | OrderSer"
    if kind == 2:
        return f"2026-13-45 99:99:99.000 | INFO | UserService | 12 | User 1 logged in"
    if kind == 3:
        return f"{ts} | VERBOSE | CartService | 5 | Cart 7 updated, items=1"
    if kind == 4:
        return f"{ts} | WARN | AuthService | fast | Token refreshed"
    return f"{ts} | INFO | AuthService | -40 | Token refreshed"


def main():
    path, count = sys.argv[1], int(sys.argv[2])
    seed = int(sys.argv[3]) if len(sys.argv) > 3 else 1
    rnd = random.Random(seed)
    t = datetime(2026, 11, 1) + timedelta(hours=seed)
    stats = {"file": path, "total": 0, "parsed": 0, "broken": 0,
             "levels": {}, "errorsBySource": {}}

    with open(path, "w", encoding="utf-8", buffering=1 << 20) as f:
        for _ in range(count):
            t += timedelta(milliseconds=rnd.randrange(1, 50))
            ts = t.strftime("%Y-%m-%d %H:%M:%S.") + f"{t.microsecond // 1000:03d}"
            stats["total"] += 1
            if rnd.random() < 0.01:
                f.write(broken_line(rnd, ts) + "\n")
                stats["broken"] += 1
                continue
            level = rnd.choice(LEVELS)
            source = rnd.choice(SOURCES)
            duration = "-" if rnd.random() < 0.2 else str(rnd.randrange(0, 3000))
            msg = rnd.choice(MESSAGES).format(n=rnd.randrange(1, 100000), m=rnd.randrange(1, 500))
            shown_level = level.lower() if rnd.random() < 0.05 else level
            f.write(f"{ts} | {shown_level} | {source} | {duration} | {msg}\n")
            stats["parsed"] += 1
            stats["levels"][level] = stats["levels"].get(level, 0) + 1
            if level in ("ERROR", "FATAL"):
                stats["errorsBySource"][source] = stats["errorsBySource"].get(source, 0) + 1

    print(json.dumps(stats, ensure_ascii=False, indent=2))


if __name__ == "__main__":
    main()
