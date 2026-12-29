$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$csc=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (!(Test-Path $csc)) { throw 'Windows .NET Framework compiler unavailable' }
& $csc /nologo /target:winexe /platform:x64 /codepage:65001 /out:SmartMacroRecorder.exe /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Xml.dll SmartMacroRecorder.cs
if ($LASTEXITCODE -ne 0) { throw "compile failed: $LASTEXITCODE" }
$p=Start-Process -FilePath (Join-Path $PSScriptRoot 'SmartMacroRecorder.exe') -ArgumentList '--self-test' -Wait -PassThru
if ($p.ExitCode -ne 0) { throw "self-test failed: $($p.ExitCode)" }
Write-Output 'SELF_TEST=PASS (XML + desktop metadata + Win key + image uniqueness + invalid coordinates + unmatched keys + native input + form; no desktop input injected)'
Get-FileHash SmartMacroRecorder.cs,SmartMacroRecorder.exe -Algorithm SHA256 | Format-Table -AutoSize
