!include "MUI.nsh"

RequestExecutionLevel user

Name "Chronometer"
InstallDir "$LOCALAPPDATA\Chronometer\"
OutFile "Install.exe"
Icon ".\icon_install.ico"
UninstallIcon ".\icon_uninstall.ico"
!define MUI_ICON ".\icon_install.ico"
!define MUI_UNICON ".\icon_uninstall.ico"

#app data
VIAddVersionKey "ProductName" "Chronometer"
VIAddVersionKey "LegalCopyright" "Copyright (c) 2026 greywolfcode"
VIAddVersionKey "FileDescription" "Chronometer Installer"
VIAddVersionKey "ProductVersion" "0.1.0.0"
VIAddVersionKey "FileVersion" "0.1.0.0"
VIProductVersion 0.1.0.0

#create pages
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_LICENSE "..\..\LICENSE"
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_COMPONENTS
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH

!insertmacro MUI_UNPAGE_WELCOME
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_UNPAGE_FINISH

!insertmacro MUI_LANGUAGE "English"

#Show greyed out option to install main app
Section "Chronometer (Required)" SecMain
    SectionIn RO
    SetOutPath "$INSTDIR"
SectionEnd

#option to create desktop shortcut
Section "Desktop Shortcut" SecDesktop
  SetOutPath "$INSTDIR"
  CreateShortCut "$DESKTOP\Chronometer.lnk" "$INSTDIR\Chronometer.exe"
SectionEnd

#copy program files
Section ""
    
    !include ".\install.nsh"

    WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\Chronometer" "DisplayName" "Chronometer"
    WriteRegStr HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\Chronometer" "UninstallString" '"$INSTDIR\uninstall.exe"'
    WriteUninstaller "$INSTDIR\uninstall.exe"
SectionEnd

#generate uninstaller
Section "Uninstall"
    Delete "$INSTDIR\uninstall.exe"
    Delete "$DESKTOP\Chronometer.lnk"
    ClearErrors #in case the shortcut doesn't exist
    
    !include ".\uninstall.nsh"

    DeleteRegKey HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\Chronometer"

    #delete defaults file
    SetShellVarContext current
    Delete "$APPDATA\Chronometer\defaults.json"
    RMDir "$APPDATA\Chronometer"

SectionEnd