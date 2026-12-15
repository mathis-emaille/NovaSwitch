Unicode true
!include "MUI2.nsh"
!include "FileFunc.nsh"
Name "NovaSwitch"
OutFile "${SETUP_FILE}"
InstallDir "$LOCALAPPDATA\Programs\NovaSwitch"
RequestExecutionLevel user
!define MUI_ICON "..\Nova.ico"
!define MUI_UNICON "..\Nova.ico"
!define MUI_FINISHPAGE_RUN "$INSTDIR\NovaSwitch.exe"
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
; English first: it is the fallback. NSIS picks the Windows display language when it is listed.
!insertmacro MUI_LANGUAGE "English"
!insertmacro MUI_LANGUAGE "French"
!insertmacro MUI_LANGUAGE "Spanish"
!insertmacro MUI_LANGUAGE "German"
!insertmacro MUI_LANGUAGE "PortugueseBR"
!insertmacro MUI_LANGUAGE "SimpChinese"

Section "NovaSwitch"
    nsExec::ExecToLog '"$SYSDIR\taskkill.exe" /F /IM NovaSwitch.exe'
    Pop $0
    SetOutPath "$INSTDIR"
    File "${PUBLISH_DIR}\NovaSwitch.exe"
    WriteUninstaller "$INSTDIR\Uninstall.exe"
    CreateShortcut "$SMPROGRAMS\NovaSwitch.lnk" "$INSTDIR\NovaSwitch.exe"
    WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\NovaSwitch" "DisplayName" "NovaSwitch"
    WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\NovaSwitch" "DisplayVersion" "${APP_VERSION}"
    WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\NovaSwitch" "UninstallString" '"$INSTDIR\Uninstall.exe"'
    WriteRegStr HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\NovaSwitch" "DisplayIcon" "$INSTDIR\NovaSwitch.exe"
SectionEnd

Section "Uninstall"
    nsExec::ExecToLog '"$SYSDIR\taskkill.exe" /F /IM NovaSwitch.exe'
    Pop $0
    DeleteRegValue HKCU "Software\Microsoft\Windows\CurrentVersion\Run" "NovaSwitch"
    DeleteRegKey HKCU "Software\Microsoft\Windows\CurrentVersion\Uninstall\NovaSwitch"
    Delete "$SMPROGRAMS\NovaSwitch.lnk"
    Delete "$INSTDIR\NovaSwitch.exe"
    Delete "$INSTDIR\Uninstall.exe"
    RMDir "$INSTDIR"
SectionEnd
