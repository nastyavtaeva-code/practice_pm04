"""Автотесты ко всем заданиям учебной практики ПМ.04.

Запуск из корня репозитория:  python3 -m pytest tests/ -v
"""
import os
import re


# ---------------- 2. Сортировки ----------------

def test_2_1_shell(prog):
    p = prog("2_sorting/2_1_shell.cs")
    out = p.run("10 -3 7 0 7 2\n")
    assert "После сортировки: 1 2 5 5 6 9" in out
    assert "Отсортировано: -3 0 2 7 7 10" in out


def test_2_1_shell_bad_input(prog):
    out = prog("2_sorting/2_1_shell.cs").run("4 abc 1\n")
    assert "Пропущено (не число): abc" in out
    assert "Отсортировано: 1 4" in out


def test_2_2_bogo_and_compare(prog):
    out = prog("2_sorting/2_2_bogo.cs").run("6 2 5 1 3\n")
    assert "После сортировки: 1 2 3 4" in out
    assert re.search(r"Болотная:\s+1 2 3 5 6", out)
    assert re.search(r"Улучшенная болотная:\s+1 2 3 5 6", out)
    assert re.search(r"Шелла:\s+1 2 3 5 6", out)


def test_2_2_bogo_limit(prog):
    # больше 9 элементов болотной не даём, программа просит ввести заново
    out = prog("2_sorting/2_2_bogo.cs").run("1 2 3 4 5 6 7 8 9 10\n3 1 2\n")
    assert "Ошибка ввода" in out
    assert re.search(r"Шелла:\s+1 2 3", out)


def test_2_3_bubble(prog):
    out = prog("2_sorting/2_3_bubble.cs").run("5 3 8 1\n")
    assert "После сортировки: 11 12 22 25 34 64 90" in out
    assert "Отсортировано: 1 3 5 8" in out


def test_2_4_merge(prog):
    out = prog("2_sorting/2_4_merge.cs").run("7 2 9 2 -1\n")
    assert "После сортировки: 3 9 10 27 38 43 82" in out
    assert "Отсортировано: -1 2 2 7 9" in out


def test_2_5_selection(prog):
    out = prog("2_sorting/2_5_selection.cs").run("9 4 6\n")
    assert "После сортировки: 10 13 14 29 37" in out
    assert "Отсортировано: 4 6 9" in out


def test_sorts_empty_input(prog):
    out = prog("2_sorting/2_3_bubble.cs").run("\n")
    assert "Массив пустой" in out


def test_benchmark_has_all_sizes(prog):
    out = prog("2_sorting/benchmark.cs").run()
    rows = [[c.strip() for c in l.split("|")] for l in out.splitlines()
            if l.count("|") == 5 and l.split("|")[0].strip().isdigit()]
    assert [int(r[0]) for r in rows] == [5, 10, 50, 100]
    for r in rows:
        assert all(float(x) > 0 for x in r[1:5])       # 4 обычные сортировки замерены
    assert float(rows[0][5]) > 0 and float(rows[1][5]) > 0   # болотная для 5 и 10
    assert rows[2][5] == rows[3][5] == "не дождаться"         # для 50 и 100 - нет


# ---------------- 3. Рекурсия ----------------

def test_3_1(prog):
    out = prog("3_recursion/3_1_print_n.cs").run("10\n")
    assert "1 2 3 4 5 6 7 8 9 10" in out


def test_3_2(prog):
    out = prog("3_recursion/3_2_print_rev.cs").run("10\n")
    assert "10 9 8 7 6 5 4 3 2 1" in out


def test_3_3(prog):
    out = prog("3_recursion/3_3_sum_n.cs").run("10\n")
    assert "Сумма: 55" in out


def test_3_3_validation(prog):
    out = prog("3_recursion/3_3_sum_n.cs").run("abc\n-5\n100\n")
    assert out.count("Нужно целое число") == 2
    assert "Сумма: 5050" in out


def test_input_closed_no_hang(prog):
    # ввод оборвался (Ctrl+D): программа не должна бесконечно печатать ошибку
    for rel in ["3_recursion/3_1_print_n.cs", "3_recursion/3_2_print_rev.cs",
                "3_recursion/3_3_sum_n.cs", "3_recursion/3_4_fibonacci.cs",
                "3_recursion/3_5_power.cs", "4_files/4_1_create_empty.cs",
                "2_sorting/2_2_bogo.cs"]:
        bad = "\n" if rel.startswith("4_") else "abc\n"   # сначала ошибка ввода, потом конец ввода
        out = prog(rel).run(bad, code=1, timeout=30)
        assert "Ввод закончился" in out, rel
        assert len(out) < 2000, rel


def test_3_4(prog):
    out = prog("3_recursion/3_4_fibonacci.cs").run("10\n")
    assert "0 1 1 2 3 5 8 13 21 34" in out


def test_3_5(prog):
    out = prog("3_recursion/3_5_power.cs").run("5\n3\n")
    assert "Значение 5 в степени 3 равно : 125" in out


def test_3_5_overflow(prog):
    out = prog("3_recursion/3_5_power.cs").run("1000\n30\n")
    assert "слишком большой" in out


# ---------------- 4. Файлы ----------------

def test_4_1_project_folder(prog):
    p = prog("4_files/4_1_create_empty.cs")
    out = p.run("empty.txt\n-\n")
    assert os.path.exists(p.path("empty.txt"))
    assert os.path.getsize(p.path("empty.txt")) == 0
    assert "Размер файла: 0 байт" in out
    assert "Создан файл: empty.txt" in out


def test_4_1_other_folder(prog):
    p = prog("4_files/4_1_create_empty.cs")
    out = p.run("a.txt\nmyfolder\n")
    assert os.path.exists(os.path.join(p.workdir, "myfolder", "a.txt"))
    assert "Создан файл: myfolder/a.txt" in out


def test_4_1_bad_name(prog):
    out = prog("4_files/4_1_create_empty.cs").run("\nok.txt\n-\n")
    assert "Имя пустое" in out


def test_4_2(prog):
    p = prog("4_files/4_2_create_text.cs")
    out = p.run("вторая строка\n")
    assert "Учебная практика ПМ.04" in out
    assert "вторая строка" in out
    assert "Файл очищен." in out and "(файл пуст)" in out
    assert os.path.getsize(p.path("note.txt")) == 0


def test_4_3(prog):
    p = prog("4_files/4_3_read_lines.cs")
    with open(p.path("my.txt"), "w", encoding="utf-8") as f:
        f.write("a\nb\nc\nd\ne\nf\n")
    out = p.run("my.txt\n")
    assert "Строка 1: a" in out and "Строка 3: c" in out and "Строка 5: e" in out
    assert "Строка 2" not in out


def test_4_3_short_file(prog):
    p = prog("4_files/4_3_read_lines.cs")
    with open(p.path("short.txt"), "w", encoding="utf-8") as f:
        f.write("one\ntwo\n")
    out = p.run("short.txt\n")
    assert "Строки 3 в файле нет." in out


def test_4_4(prog):
    p = prog("4_files/4_4_count_hello.cs")
    with open(p.path("h.txt"), "w", encoding="utf-8") as f:
        f.write("Привет, мир! привет.\nПриветствие не считаем. ПРИВЕТ")
    out = p.run("h.txt\n")
    assert 'встречается 3 раз' in out


def test_4_4_quotes_and_dashes(prog):
    p = prog("4_files/4_4_count_hello.cs")
    with open(p.path("q.txt"), "w", encoding="utf-8") as f:
        f.write("«Привет» — сказала Маша.\tПривет…\n(привет) \"Привет\" приветик")
    out = p.run("q.txt\n")
    assert 'встречается 4 раз' in out


def test_4_5(prog):
    p = prog("4_files/4_5_count_lines.cs")
    with open(p.path("l.txt"), "w", encoding="utf-8") as f:
        f.write("1\n2\n3\n4\n5\n6\n7\n")
    out = p.run("l.txt\n")
    assert "Количество строк в файле: 7" in out


# ---------------- 5. Строки ----------------

def test_5_1(prog):
    out = prog("5_strings/5_1_length.cs").run("Привет, мир!\n")
    assert "Длина строки: 12" in out


def test_5_2(prog):
    out = prog("5_strings/5_2_unique.cs").run("Hello 117!\n")
    assert "H e l o 1 7 !" in out
    assert "7 / 9" in out


def test_5_3(prog):
    p = prog("5_strings/5_3_compare.cs")
    assert "больше" in p.run("банан\nабрикос\n")
    assert "меньше" in p.run("abc\nabcd\n")
    assert "равны" in p.run("test\ntest\n")


def test_5_4(prog):
    out = prog("5_strings/5_4_word_count.cs").run("привет привет мой дорогой друг\nпривет\n")
    assert "Результат: 2" in out


def test_5_4_quotes_and_dashes(prog):
    out = prog("5_strings/5_4_word_count.cs").run('«Привет», — сказал он. "привет" (привет)\tпривет\nпривет\n')
    assert "Результат: 4" in out


def test_5_5_success(prog):
    p = prog("5_strings/5_5_login.cs")
    out = p.run("admin\n12345\n")
    assert "Вход выполнен успешно" in out
    with open(p.path("users.txt"), encoding="utf-8") as f:
        lines = f.read().splitlines()
    assert lines[0] == '"admin" : "12345"' and len(lines) == 3


def test_5_5_register(prog):
    p = prog("5_strings/5_5_login.cs")
    out = p.run("newuser\nд\nsecret\n")
    assert "Пользователь не найден" in out and "зарегистрирован" in out
    out2 = p.run("newuser\nsecret\n")          # теперь вход проходит
    assert "Вход выполнен успешно" in out2


def test_5_5_wrong_password(prog):
    out = prog("5_strings/5_5_login.cs").run("admin\n000\nн\n")
    assert "аутентификация не пройдена" in out
    assert "Зарегистрироваться" in out


def test_5_5_empty_login(prog):
    p = prog("5_strings/5_5_login.cs")
    out = p.run("\n\nadmin\n12345\n")
    assert out.count("Логин не может быть пустым") == 2
    assert "Вход выполнен успешно" in out
    with open(p.path("users.txt"), encoding="utf-8") as f:
        assert '""' not in f.read()


def test_5_5_bad_password_on_register(prog):
    p = prog("5_strings/5_5_login.cs")
    out = p.run('olga\nд\n\n"x"\nok:1\nok1\n')
    assert out.count("Пароль не может быть пустым") == 3
    assert "Пользователь olga зарегистрирован" in out
    with open(p.path("users.txt"), encoding="utf-8") as f:
        assert f.read().splitlines()[-1] == '"olga" : "ok1"'


# ---------------- 6. Функции ----------------

def test_6_1(prog):
    p = prog("6_functions/6_1_month.cs")
    assert "Результат: Март" in p.run("3\n")
    assert "Такого месяца нет" in p.run("13\n")


def test_6_2(prog):
    out = prog("6_functions/6_2_char_code.cs").run("A\n")
    assert "Результат: 65" in out


def test_6_3(prog):
    out = prog("6_functions/6_3_to_string.cs").run("hi 42\n")
    assert "Результат:      ['hello', '1811', 'goodbye']" in out
    assert "Стало: ['hi', '42']" in out


def test_6_4(prog):
    out = prog("6_functions/6_4_binary.cs").run("12\n")
    assert "Двоичная запись: 1100" in out
    assert "Результат: 2" in out


def test_6_5(prog):
    out = prog("6_functions/6_5_remove_strings.cs").run("1 x 2 y\n")
    assert "Выходные данные: [881, 16]" in out
    assert "Результат: [1, 2]" in out


def test_6_5_fractional_and_big_numbers(prog):
    out = prog("6_functions/6_5_remove_strings.cs").run("5 apple 3.14 3000000000 2,5 x\n")
    assert "Результат: [5, 3.14, 3000000000, 2.5]" in out
