@echo off
REM Run Simple-MDB with a configurable host prefix (cmd.exe)
REM Usage:
REM   run.bat                  -> uses default http://localhost:8081/
REM   run.bat http://127.0.0.1:8081/  -> use custom prefix

SET HOST=%1
IF "%HOST%"=="" SET HOST=http://localhost:127.0.0.18081/

echo Using SIMPLE_MDB_HOST=%HOST%
SET SIMPLE_MDB_HOST=%HOST%

echo Starting Simple-MDB...
dotnet run
