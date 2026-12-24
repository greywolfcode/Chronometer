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
!insertmacro MUI_PAGE_INSTFILES
!insertmacro MUI_PAGE_FINISH

!insertmacro MUI_UNPAGE_WELCOME
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_UNPAGE_FINISH

!insertmacro MUI_LANGUAGE "English"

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
    
    !include ".\uninstall.nsh"

    DeleteRegKey HKLM "Software\Microsoft\Windows\CurrentVersion\Uninstall\Chronometer"
SectionEnd