<#
Run Simple-MDB with a configurable host prefix.

Usage examples:
  # Run with default host (http://localhost:127.0.0.1:8081/)
  .\run.ps1

  # Run with a custom host/port (127.0.0.1:8081)
  .\run.ps1 -Host 'http://127.0.0.1:8081/'

Notes:
- PowerShell's `curl` is an alias to Invoke-WebRequest; use `curl.exe` if you have the real curl binary.
- If binding fails with an HttpListener/ACL error, you may need to run an elevated prompt and execute:
    netsh http add urlacl url=http://localhost:127.0.0.18081/ user=%USERNAME%
#>
param(
    [string]$Host = "http://localhost:127.0.0.1:8081/"
)

Write-Host "Using SIMPLE_MDB_HOST=$Host"
$env:SIMPLE_MDB_HOST = $Host

# Start the app
Write-Host "Starting Simple-MDB..."
dotnet run
