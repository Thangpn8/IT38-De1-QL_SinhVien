@echo off
setlocal
chcp 65001 >nul
cd /d "%~dp0QL-SinhVien" || exit /b 1
where dotnet >nul 2>nul
if errorlevel 1 (
  echo [LOI] Khong tim thay dotnet CLI. Vui long cai dat .NET 10 SDK va mo lai cua so nay.
  pause
  exit /b 1
)
dotnet --list-sdks | findstr /b "10." >nul
if errorlevel 1 (
  echo [CANH BAO] Khong thay .NET 10 SDK trong danh sach SDK da cai:
  dotnet --list-sdks
  echo Neu dotnet restore/build bao loi TargetFramework net10.0, hay cai .NET 10 SDK.
)
echo Dang khoi phuc goi NuGet...
dotnet restore
if errorlevel 1 (
  echo [LOI] dotnet restore that bai. Kiem tra ket noi mang hoac phien ban .NET 10 SDK.
  pause
  exit /b 1
)
echo Dang khoi chay ung dung (.NET 10)...
dotnet run --no-restore
set "RUN_EXIT=%ERRORLEVEL%"
pause
exit /b %RUN_EXIT%
