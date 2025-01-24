"""Общие функции для автотестов.

Каждая программа один раз компилируется в отдельный временный проект,
потом запускается сколько угодно раз с разным вводом. Запуск идёт в
отдельной временной папке, поэтому файлы, которые создают программы
из раздела 4 и 5.5, не попадают в рабочую папку репозитория.
"""
import os
import shutil
import subprocess
import tempfile

import pytest

DOTNET = shutil.which("dotnet") or "dotnet"
REPO = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))

CSPROJ = """<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>disable</ImplicitUsings>
    <Nullable>disable</Nullable>
    <AssemblyName>Program</AssemblyName>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
  </PropertyGroup>
</Project>
"""

_built = {}


class Prog:
    def __init__(self, dll):
        self.dll = dll
        self.workdir = tempfile.mkdtemp(prefix="pm04_run_")

    def run(self, stdin="", code=0, timeout=120):
        proc = subprocess.run([DOTNET, self.dll], input=stdin, capture_output=True,
                              text=True, timeout=timeout, cwd=self.workdir)
        assert proc.returncode == code, proc.stderr
        return proc.stdout

    def path(self, name):
        return os.path.join(self.workdir, name)


def build(rel):
    """Компилирует .cs-файл (один раз за сессию) и возвращает Prog."""
    if rel not in _built:
        tmp = tempfile.mkdtemp(prefix="pm04_build_")
        with open(os.path.join(tmp, "p.csproj"), "w", encoding="utf-8") as f:
            f.write(CSPROJ)
        shutil.copy(os.path.join(REPO, rel), os.path.join(tmp, "Program.cs"))
        out = os.path.join(tmp, "out")
        proc = subprocess.run([DOTNET, "build", tmp, "-nologo", "-v", "q", "-o", out],
                              capture_output=True, text=True, timeout=300)
        assert proc.returncode == 0, proc.stdout + proc.stderr
        _built[rel] = os.path.join(out, "Program.dll")
    return Prog(_built[rel])


@pytest.fixture
def prog():
    return build
