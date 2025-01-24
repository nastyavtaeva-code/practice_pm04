# -*- coding: utf-8 -*-
"""Блок-схемы алгоритмов к заданию 2.2: сортировка Шелла и болотная.

Запуск из корня репозитория:  python3 docs/make_flowcharts.py
"""
import os

import matplotlib
matplotlib.use("Agg")
import matplotlib.pyplot as plt
from matplotlib.patches import FancyBboxPatch, Polygon

REPO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
plt.rcParams["font.family"] = "Arial"
W, H = 3.6, 0.7          # размер обычного блока


def terminal(ax, x, y, text):
    ax.add_patch(FancyBboxPatch((x - W / 2, y - H / 2), W, H,
                                boxstyle="round,pad=0,rounding_size=0.35",
                                fc="white", ec="black", lw=1.4))
    ax.text(x, y, text, ha="center", va="center", fontsize=10)


def process(ax, x, y, text, w=W):
    ax.add_patch(plt.Rectangle((x - w / 2, y - H / 2), w, H, fc="white", ec="black", lw=1.4))
    ax.text(x, y, text, ha="center", va="center", fontsize=10)


def io(ax, x, y, text):
    s = 0.25
    pts = [(x - W / 2 + s, y + H / 2), (x + W / 2 + s, y + H / 2),
           (x + W / 2 - s, y - H / 2), (x - W / 2 - s, y - H / 2)]
    ax.add_patch(Polygon(pts, closed=True, fc="white", ec="black", lw=1.4))
    ax.text(x, y, text, ha="center", va="center", fontsize=10)


def decision(ax, x, y, text, w=W, h=1.1):
    pts = [(x, y + h / 2), (x + w / 2, y), (x, y - h / 2), (x - w / 2, y)]
    ax.add_patch(Polygon(pts, closed=True, fc="white", ec="black", lw=1.4))
    ax.text(x, y, text, ha="center", va="center", fontsize=9.5)


def arrow(ax, pts, label=None, lpos=0):
    xs, ys = zip(*pts)
    ax.plot(xs[:-1] + (xs[-1],), ys[:-1] + (ys[-1],), color="black", lw=1.2)
    ax.annotate("", xy=pts[-1], xytext=pts[-2],
                arrowprops=dict(arrowstyle="-|>", color="black", lw=1.2))
    if label:
        lx, ly = pts[lpos]
        ax.text(lx + 0.08, ly + 0.08, label, fontsize=9)


def new_ax(title, height):
    fig, ax = plt.subplots(figsize=(7.2, height))
    ax.set_xlim(-4.2, 4.6)
    ax.set_ylim(-height * 1.55 + 0.6, 0.9)
    ax.axis("off")
    ax.set_title(title, fontsize=13)
    return fig, ax


# ---------------- Сортировка Шелла ----------------
# По ГОСТ 19.701-90 в блок «Решение» линия входит только сверху, боковые и
# нижняя вершины - выходы. Поэтому возвраты циклов подводятся к линии потока
# над ромбом (точка слияния отмечена кружком).
fig, ax = plt.subplots(figsize=(7.6, 10.8))
ax.set_xlim(-4.5, 5.2)
ax.set_ylim(-14.5, 0.7)
ax.axis("off")
ax.set_title("Блок-схема: сортировка Шелла", fontsize=13)
Y = dict(start=0, inp=-1.1, gap=-2.2, d1=-3.7, i=-5.0, d2=-6.5, tmp=-7.8,
         d3=-9.4, body=-11.0, out=-12.7, end=-13.9)
J1 = Y["d1"] + 0.55 + 0.3      # точки слияния над ромбами
J2 = Y["d2"] + 0.55 + 0.3
J3 = Y["d3"] + 0.65 + 0.3
terminal(ax, 0, Y["start"], "Начало")
io(ax, 0, Y["inp"], "Ввод массива a, n = длина a")
process(ax, 0, Y["gap"], "gap = n / 2")
decision(ax, 0, Y["d1"], "gap > 0 ?")
process(ax, 0, Y["i"], "i = gap")
decision(ax, 0, Y["d2"], "i < n ?")
process(ax, 0, Y["tmp"], "temp = a[i];   j = i", w=3.2)
decision(ax, 0, Y["d3"], "j ≥ gap  и\na[j - gap] > temp ?", w=3.8, h=1.3)
process(ax, 0, Y["body"], "a[j] = a[j - gap]\nj = j - gap", w=3.0)
process(ax, 3.15, Y["body"], "a[j] = temp\ni = i + 1", w=2.0)
process(ax, -3.3, Y["d2"], "gap = gap / 2", w=2.0)
io(ax, 0, Y["out"], "Вывод массива a")
terminal(ax, 0, Y["end"], "Конец")


def line(pts):
    xs, ys = zip(*pts)
    ax.plot(xs, ys, color="black", lw=1.2)


def down(y1, y2):
    arrow(ax, [(0, y1), (0, y2)])


def join(y):
    ax.plot([0], [y], marker="o", ms=4, color="black")


down(Y["start"] - H / 2, Y["inp"] + H / 2)
down(Y["inp"] - H / 2, Y["gap"] + H / 2)
down(Y["gap"] - H / 2, Y["d1"] + 0.55)
down(Y["d1"] - 0.55, Y["i"] + H / 2)
ax.text(0.12, Y["d1"] - 0.85, "да", fontsize=9)
down(Y["i"] - H / 2, Y["d2"] + 0.55)
down(Y["d2"] - 0.55, Y["tmp"] + H / 2)
ax.text(0.12, Y["d2"] - 0.85, "да", fontsize=9)
down(Y["tmp"] - H / 2, Y["d3"] + 0.65)
down(Y["d3"] - 0.65, Y["body"] + H / 2)
ax.text(0.12, Y["d3"] - 0.95, "да", fontsize=9)

# внутренний цикл while: из тела назад, в линию над ромбом условия
line([(-1.5, Y["body"]), (-2.4, Y["body"]), (-2.4, J3)])
arrow(ax, [(-2.4, J3), (0, J3)])
join(J3)
# условие while не выполнено -> вставка temp и i + 1
arrow(ax, [(1.9, Y["d3"]), (3.15, Y["d3"]), (3.15, Y["body"] + H / 2)])
ax.text(2.0, Y["d3"] + 0.1, "нет", fontsize=9)
# после i + 1 -> снова к проверке i < n (в линию над ромбом)
line([(4.15, Y["body"]), (4.5, Y["body"]), (4.5, J2)])
arrow(ax, [(4.5, J2), (0, J2)])
join(J2)
# i < n не выполняется -> уменьшаем шаг и возвращаемся к проверке gap > 0
arrow(ax, [(-1.8, Y["d2"]), (-2.3, Y["d2"])])
ax.text(-2.25, Y["d2"] + 0.1, "нет", fontsize=9)
line([(-3.3, Y["d2"] + H / 2), (-3.3, J1)])
arrow(ax, [(-3.3, J1), (0, J1)])
join(J1)
# gap > 0 не выполняется -> вывод
line([(1.8, Y["d1"]), (4.95, Y["d1"]), (4.95, Y["out"] + 0.75), (0, Y["out"] + 0.75)])
arrow(ax, [(0, Y["out"] + 0.75), (0, Y["out"] + H / 2)])
ax.text(1.9, Y["d1"] + 0.1, "нет", fontsize=9)
down(Y["out"] - H / 2, Y["end"] + H / 2)
fig.tight_layout()
fig.savefig(os.path.join(REPO, "docs", "flowchart_shell.png"), dpi=150)
plt.close(fig)

# ---------------- Болотная сортировка ----------------
fig, ax = new_ax("Блок-схема: болотная сортировка", 6.7)
y = [0, -1.1, -2.2, -3.8, -5.1, -6.4, -7.6]
terminal(ax, 0, y[0], "Начало")
io(ax, 0, y[1], "Ввод массива a (не больше 9)")
process(ax, 0, y[2], "счётчик = 0")
decision(ax, 0, y[3], "a отсортирован?")
process(ax, 2.6, y[4], "перемешать a\n(Фишер–Йетс)", w=2.6)
process(ax, 2.6, y[5], "счётчик = счётчик + 1", w=2.6)
io(ax, -1.2, y[5], "Вывод a и счётчика")
terminal(ax, -1.2, y[6], "Конец")
arrow(ax, [(0, y[0] - H / 2), (0, y[1] + H / 2)])
arrow(ax, [(0, y[1] - H / 2), (0, y[2] + H / 2)])
arrow(ax, [(0, y[2] - H / 2), (0, y[3] + 0.55)])
arrow(ax, [(1.8, y[3]), (2.6, y[3]), (2.6, y[4] + H / 2)])
ax.text(1.88, y[3] + 0.1, "нет", fontsize=9)
arrow(ax, [(2.6, y[4] - H / 2), (2.6, y[5] + H / 2)])
# возврат цикла - в линию потока над ромбом (ГОСТ 19.701-90)
jy = y[3] + 0.55 + 0.35
ax.plot([3.9, 4.3, 4.3], [y[5], y[5], jy], color="black", lw=1.2)
arrow(ax, [(4.3, jy), (0, jy)])
ax.plot([0], [jy], marker="o", ms=4, color="black")
arrow(ax, [(0, y[3] - 0.55), (0, y[4]), (-1.2, y[4]), (-1.2, y[5] + H / 2)])
ax.text(0.12, y[3] - 0.85, "да", fontsize=9)
arrow(ax, [(-1.2, y[5] - H / 2), (-1.2, y[6] + H / 2)])
ax.text(-4.1, y[6] - 0.9,
        "Среднее число перемешиваний ≈ n! (5 эл. — 120, 10 эл. — 3 628 800, 50 эл. — 3·10^64);\n"
        "проверка и перемешивание занимают по n шагов, поэтому время ~ n·n!.\n"
        "Улучшение: элемент, который уже стоит на своём месте в начале,\n"
        "«замораживается», и дальше перемешивается только хвост.\n",
        fontsize=9, va="top")
fig.tight_layout()
fig.savefig(os.path.join(REPO, "docs", "flowchart_bogo.png"), dpi=150)
plt.close(fig)
print("ok")
