@echo off
rem Сборка без Visual Studio: компилятор C# из .NET Framework 4.x
chcp 65001 >nul
set CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe
if not exist "%CSC%" set CSC=%WINDIR%\Microsoft.NET\Framework\v4.0.30319\csc.exe
if not exist bin mkdir bin
"%CSC%" /nologo /codepage:65001 /optimize /out:bin\UniversityIS.exe src\*.cs || exit /b 1
"%CSC%" /nologo /codepage:65001 /out:bin\ReverseEngineer.exe tools\ReverseEngineer.cs || exit /b 1
bin\ReverseEngineer.exe bin\UniversityIS.exe docs\reverse_class_diagram.md
echo Готово: bin\UniversityIS.exe
