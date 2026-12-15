[CmdletBinding()]
param([string]$OutputDirectory = (Join-Path $PSScriptRoot 'build'))

$ErrorActionPreference = 'Stop'
$compilerPath = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
if (!(Test-Path -LiteralPath $compilerPath)) {
    throw 'The .NET Framework 4.x C# compiler was not found.'
}

$iconPath = Join-Path $PSScriptRoot 'assets\app.ico'
$manifestPath = Join-Path $PSScriptRoot 'assets\app.manifest'
$sources = @(Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'src') -Filter '*.cs' -File | Sort-Object Name)
$output = New-Item -ItemType Directory -Path $OutputDirectory -Force
$exePath = Join-Path $output.FullName 'WeChatFocus.exe'
$compileArgs = @(
    '/nologo', '/target:winexe', '/optimize+', '/warnaserror+', '/codepage:65001',
    '/reference:System.Windows.Forms.dll', '/reference:System.Drawing.dll', '/reference:System.Xml.Linq.dll',
    "/win32icon:$iconPath", "/win32manifest:$manifestPath", "/out:$exePath"
) + @($sources.FullName)

& $compilerPath @compileArgs
if ($LASTEXITCODE -ne 0) {
    throw "Compilation failed with exit code $LASTEXITCODE."
}
Get-Item -LiteralPath $exePath
