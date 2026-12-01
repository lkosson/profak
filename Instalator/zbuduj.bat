@echo off

cd ..

for /f "tokens=3 delims=<>" %%A in ('findstr /C:"<Version>" "ProFak.csproj"') do set VERSION=%%A

rd /s /q bin\Publish 2> nul >nul

dotnet publish -r win-x64 -c release --self-contained
if errorlevel 1 goto :blad

cd bin\Publish

attrib +r *.dll
attrib +r *.json
attrib +r *.exe
attrib +r pl\*.dll
del /s /q *.* 2> nul >nul
for /f "delims=" %%d in ('dir /b /ad') do rd "%%d"
attrib /s -r *.*

tar -a -c -f ..\ProFak-%VERSION%-windows.zip *
if errorlevel 1 goto :blad

cd ..\..\Instalator

heat dir ..\bin\Publish -sreg -srd -sfrag -gg -template fragment -cg Pliki -var var.Zrodlo -dr KATALOGPROGRAMU -out ProFak-pliki.wxs
if errorlevel 1 goto :blad

candle.exe ProFak.wxs ProFak-pliki.wxs -arch x64 -dZrodlo=..\bin\Publish\
if errorlevel 1 goto :blad

light.exe ProFak.wixobj ProFak-pliki.wixobj -ext WixUIExtension -cultures:pl-PL -out ..\bin\Install\ProFak-%VERSION%.msi
if errorlevel 1 goto :blad

goto :koniec

:blad
pause
:koniec
