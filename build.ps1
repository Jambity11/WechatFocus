[CmdletBinding()]
param([string]$OutputDirectory = (Join-Path $PSScriptRoot 'build'))

$ErrorActionPreference = 'Stop'
$compilerPath = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe'
if (!(Test-Path -LiteralPath $compilerPath)) {
    throw 'The .NET Framework 4.x C# compiler was not found.'
}

$iconPath = Join-Path $PSScriptRoot 'assets\app.ico'
$headerIconPath = Join-Path $PSScriptRoot 'assets\app-icon.png'
$manifestPath = Join-Path $PSScriptRoot 'assets\app.manifest'
$rowIconDirectory = Join-Path $PSScriptRoot 'assets\icons'
$rowIconNames = 'Moments.png', 'Channels.png', 'Search.png', 'Games.png', 'MiniPrograms.png'
$rowIconResources = @($rowIconNames | ForEach-Object {
    "/resource:$(Join-Path $rowIconDirectory $_),WechatFocus.RowIcons.$_"
})
$sources = @(Get-ChildItem -LiteralPath (Join-Path $PSScriptRoot 'src') -Filter '*.cs' -File | Sort-Object Name)
$output = New-Item -ItemType Directory -Path $OutputDirectory -Force
$exePath = Join-Path $output.FullName 'WechatFocus.exe'
$compileArgs = @(
    '/nologo', '/target:winexe', '/optimize+', '/warnaserror+', '/codepage:65001',
    '/reference:System.Windows.Forms.dll', '/reference:System.Drawing.dll', '/reference:System.Xml.Linq.dll',
    "/resource:$headerIconPath,WechatFocus.HeaderIcon.png", "/resource:$iconPath,WechatFocus.App.ico",
    "/win32icon:$iconPath", "/win32manifest:$manifestPath", "/out:$exePath"
) + $rowIconResources + @($sources.FullName)

& $compilerPath @compileArgs
if ($LASTEXITCODE -ne 0) {
    throw "Compilation failed with exit code $LASTEXITCODE."
}
Get-Item -LiteralPath $exePath
