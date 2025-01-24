# -*- coding: utf-8 -*-
"""Строит карту времени сортировок (задание 2.5).

1. Запускает 2_sorting/benchmark.cs в режиме Release.
2. Разбирает таблицу из вывода, сохраняет её в docs/time_map.csv.
3. Рисует диаграмму docs/time_diagram.png.
4. Сохраняет вывод программы в docs/benchmark_output.txt.

Запуск из корня репозитория:  python3 docs/make_diagram.py
"""
import csv
import os
import shutil
import subprocess

import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt

REPO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
DOTNET = shutil.which("dotnet") or "dotnet"

proc = subprocess.run([DOTNET, "run", "-c", "Release", "-p:Task=2_sorting/benchmark.cs"],
                      cwd=REPO, capture_output=True, text=True, timeout=600)
print(proc.stdout)
for d in ("bin", "obj"):
    shutil.rmtree(os.path.join(REPO, d), ignore_errors=True)

# строки таблицы вида "  50 |    1.581 |    3.917 |    2.179 |    2.475 | не дождаться"
# время уже в микросекундах; болотная для 50 и 100 - "не дождаться" (пишем -1)
rows = []
for line in proc.stdout.splitlines():
    parts = [p.strip() for p in line.split("|")]
    if len(parts) == 6 and parts[0].isdigit():
        vals = [float(p.replace(",", ".")) if p[0].isdigit() else -1.0 for p in parts[1:]]
        rows.append([int(parts[0])] + vals)
assert len(rows) == 4, "benchmark не вывел таблицу"
with open(os.path.join(REPO, "docs", "benchmark_output.txt"), "w", encoding="utf-8") as f:
    f.write(proc.stdout)

names = ["Шелла", "Пузырёк", "Слиянием", "Выбором", "Болотная"]
colors = ["#4472C4", "#ED7D31", "#70AD47", "#A5A5A5", "#C00000"]

# таблица для отчёта, время в микросекундах
with open(os.path.join(REPO, "docs", "time_map.csv"), "w", newline="", encoding="utf-8") as f:
    w = csv.writer(f, delimiter=";")
    w.writerow(["Элементов"] + [n + ", мкс" for n in names])
    for r in rows:
        w.writerow([r[0]] + [f"{v:.3f}".replace(".", ",") if v > 0 else "не дождаться"
                             for v in r[1:]])

plt.rcParams["font.family"] = "Arial"
sizes = [r[0] for r in rows]
x = list(range(len(sizes)))
fig, (ax1, ax2) = plt.subplots(1, 2, figsize=(13, 5.2))

# слева - четыре "нормальные" сортировки, обычная шкала
w = 0.2
for k in range(4):
    vals = [r[k + 1] for r in rows]
    ax1.bar([i + (k - 1.5) * w for i in x], vals, w, label=names[k], color=colors[k])
ax1.set_xticks(x)
ax1.set_xticklabels(sizes)
ax1.set_xlabel("Количество элементов в массиве")
ax1.set_ylabel("Среднее время одной сортировки, мкс")
ax1.set_title("Шелла, пузырёк, слиянием, выбором")
ax1.grid(axis="y", alpha=0.3)
ax1.legend()

# справа - все пять, логарифмическая шкала (иначе болотную не уместить)
w = 0.16
for k in range(5):
    vals = [r[k + 1] if r[k + 1] > 0 else 0 for r in rows]
    pos = [i + (k - 2) * w for i in x]
    ax2.bar(pos, vals, w, label=names[k], color=colors[k])
ax2.set_yscale("log")
ax2.set_xticks(x)
ax2.set_xticklabels(sizes)
ax2.set_xlabel("Количество элементов в массиве")
ax2.set_ylabel("Время, мкс (логарифмическая шкала)")
ax2.set_title("Все пять сортировок")
ax2.grid(axis="y", alpha=0.3, which="major")
for i in (2, 3):
    ax2.text(i + 2 * w, 60, "болотная:\nне дождаться", ha="center", fontsize=8, color=colors[4])
bogo10 = rows[1][5]
ax2.annotate(f"{bogo10 / 1000:.0f} мс", (1 + 2 * w, bogo10), textcoords="offset points",
             xytext=(0, 4), ha="center", fontsize=8, color=colors[4])
ax2.set_ylim(0.01, bogo10 * 8)
ax2.legend(loc="upper right", fontsize=8)

fig.suptitle("Карта времени работы алгоритмов сортировки", fontsize=14)
fig.tight_layout()
out = os.path.join(REPO, "docs", "time_diagram.png")
fig.savefig(out, dpi=150)
print("saved", out)
