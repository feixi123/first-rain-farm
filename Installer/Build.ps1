param([string]$Compiler = "makensis.exe")
$ErrorActionPreference='Stop'
$build=Join-Path (Split-Path $PSScriptRoot) 'Builds'
$source=Join-Path $build 'Windows'
if(!(Test-Path (Join-Path $source 'FirstRain.exe'))){throw 'Build Windows in Unity first.'}
$entries=Get-ChildItem -LiteralPath $source -Recurse -Force | Where-Object { $_.FullName -notmatch 'BackUpThisFolder_ButDontShipItWithYourGame' -and $_.Extension -ne '.pdb' }
$lines=foreach($entry in ($entries | Sort-Object { $_.FullName.Length } -Descending)){
    $relative=$entry.FullName.Substring($source.Length).Replace('$','$$')
    $op=if($entry.PSIsContainer){'RMDir'}else{'Delete'}
    $op+' "$INSTDIR'+$relative+'"'
}
[IO.File]::WriteAllLines((Join-Path $build 'RemoveGameFiles.nsh'),[string[]]$lines,[Text.UTF8Encoding]::new($true))
& $Compiler '/INPUTCHARSET' 'UTF8' '/V3' (Join-Path $PSScriptRoot 'FirstRain.nsi')
exit $LASTEXITCODE