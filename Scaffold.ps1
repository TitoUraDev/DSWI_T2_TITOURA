$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
dotnet tool restore
if ($LASTEXITCODE -ne 0) { throw 'Error restaurando herramientas' }
dotnet ef dbcontext scaffold 'Name=ConnectionStrings:School' Microsoft.EntityFrameworkCore.SqlServer --output-dir Models --context-dir Data --context SchoolContext --table Students --table Courses --table StudentCourses --no-onconfiguring --force
if ($LASTEXITCODE -ne 0) { throw 'Error en Scaffold' }
