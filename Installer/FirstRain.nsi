Unicode true
RequestExecutionLevel user
!include "MUI2.nsh"
Name "苔芽谷 · 初雨"
OutFile "..\Builds\FirstRain-Setup-v0.2.0-win64.exe"
InstallDir "$LOCALAPPDATA\Programs\FirstRain"
InstallDirRegKey HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\FirstRainFarm" "InstallLocation"
SetCompressor /SOLID lzma
BrandingText "苔芽谷   v0.2.0"
VIProductVersion "0.2.0.0"
VIAddVersionKey "FileDescription" "苔芽谷 · 初雨 安装程序"
VIAddVersionKey "ProductName" "苔芽谷"
VIAddVersionKey "FileVersion" "0.2.0"
VIAddVersionKey "LegalCopyright" "First Rain Farm"
!define MUI_DIRECTORYPAGE_TEXT_TOP "选择游戏目录。安装完成后，双击桌面的「苔芽谷」图标即可开始游戏。"
!define MUI_FINISHPAGE_RUN "$INSTDIR\FirstRain.exe"
!define MUI_FINISHPAGE_RUN_TEXT "开始游玩苔芽谷"
!define MUI_FINISHPAGE_TEXT "游戏已安装。下次可双击桌面的「苔芽谷」图标进入游戏。"
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "SimpChinese"

Section "游戏"
    SetShellVarContext current
    SetOutPath "$INSTDIR"
    File "FirstRain.ico"
    File /r /x "FirstRain_BackUpThisFolder_ButDontShipItWithYourGame" /x "*.pdb" "..\Builds\Windows\*.*"
    SetOutPath "$INSTDIR"
    WriteUninstaller "$INSTDIR\Uninstall.exe"
    CreateShortcut "$DESKTOP\苔芽谷.lnk" "$INSTDIR\FirstRain.exe" "" "$INSTDIR\FirstRain.ico" 0 SW_SHOWNORMAL "" "苔芽谷 · 初雨"
    CreateShortcut "$SMPROGRAMS\苔芽谷.lnk" "$INSTDIR\FirstRain.exe" "" "$INSTDIR\FirstRain.ico"
    WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\FirstRainFarm" "DisplayName" "苔芽谷 · 初雨"
    WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\FirstRainFarm" "DisplayVersion" "0.2.0"
    WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\FirstRainFarm" "DisplayIcon" "$INSTDIR\FirstRain.ico"
    WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\FirstRainFarm" "InstallLocation" "$INSTDIR"
    WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\FirstRainFarm" "UninstallString" '"$INSTDIR\Uninstall.exe"'
SectionEnd

Section "Uninstall"
    SetShellVarContext current
    Delete "$DESKTOP\苔芽谷.lnk"
    Delete "$SMPROGRAMS\苔芽谷.lnk"
    DeleteRegKey HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\FirstRainFarm"
    !include "..\Builds\RemoveGameFiles.nsh"
    Delete "$INSTDIR\FirstRain.ico"
    Delete "$INSTDIR\Uninstall.exe"
    RMDir "$INSTDIR"
SectionEnd