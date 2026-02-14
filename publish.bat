@echo off
echo Publishing standalone release...
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true -o release
echo.
echo Build complete. Executable is in the 'release' folder.
pause
