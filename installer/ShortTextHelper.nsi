; Short Text Helper - NSIS installer
; Build with installer\build.ps1 (builds Release, prepares the license file, runs makensis).
; This file must stay UTF-8 with BOM (Polish/German/Spanish/Italian texts).

Unicode true
ManifestDPIAware true
SetCompressor /SOLID lzma

!include "MUI2.nsh"
!include "LogicLib.nsh"
!include "FileFunc.nsh"

!define APP_NAME   "Short Text Helper"
!define APP_ID     "ShortTextHelper"
!define APP_EXE    "ShortTextHelper.exe"
!define PUBLISHER  "APPIT Adam Skowroński"
!define SRC_DIR    "..\ShortTextHelper\bin\Release"
!define UNINST_KEY "Software\Microsoft\Windows\CurrentVersion\Uninstall\${APP_ID}"
!define RUN_KEY    "Software\Microsoft\Windows\CurrentVersion\Run"
!define NET48_RELEASE 528040

; Version is taken from the built executable (Properties\AssemblyInfo.cs)
!getdllversion "${SRC_DIR}\${APP_EXE}" VER_
!define VERSION "${VER_1}.${VER_2}.${VER_3}.${VER_4}"
; Shown to users (file name, Apps & features, branding); the revision is only added when it is not 0
!if ${VER_4} == 0
  !define DISPLAY_VERSION "${VER_1}.${VER_2}.${VER_3}"
!else
  !define DISPLAY_VERSION "${VERSION}"
!endif

Name "${APP_NAME}"
OutFile "out\${APP_ID}-Setup-${DISPLAY_VERSION}.exe"
InstallDir "$PROGRAMFILES64\${APP_ID}"
InstallDirRegKey HKLM "${UNINST_KEY}" "InstallLocation"
RequestExecutionLevel admin
BrandingText "${APP_NAME} ${DISPLAY_VERSION}"

;--------------------------------
; Interface

!define MUI_ICON   "..\ShortTextHelper\Resources\AppIcon.ico"
!define MUI_UNICON "..\ShortTextHelper\Resources\AppIcon.ico"
!define MUI_ABORTWARNING
!define MUI_COMPONENTSPAGE_SMALLDESC

; Remember the installer language for the uninstaller and later upgrades
!define MUI_LANGDLL_REGISTRY_ROOT      HKLM
!define MUI_LANGDLL_REGISTRY_KEY       "${UNINST_KEY}"
!define MUI_LANGDLL_REGISTRY_VALUENAME "InstallerLanguage"

!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_LICENSE "build\LICENSE.txt"
!insertmacro MUI_PAGE_COMPONENTS
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_RUN
!define MUI_FINISHPAGE_RUN_FUNCTION LaunchApp
!insertmacro MUI_PAGE_FINISH

!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES

; First language is the fallback
!insertmacro MUI_LANGUAGE "English"
!insertmacro MUI_LANGUAGE "Polish"
!insertmacro MUI_LANGUAGE "German"
!insertmacro MUI_LANGUAGE "Spanish"
!insertmacro MUI_LANGUAGE "Italian"
!insertmacro MUI_RESERVEFILE_LANGDLL

;--------------------------------
; Installer file properties

VIProductVersion "${VERSION}"
VIAddVersionKey /LANG=${LANG_ENGLISH} "ProductName"     "${APP_NAME}"
VIAddVersionKey /LANG=${LANG_ENGLISH} "CompanyName"     "${PUBLISHER}"
VIAddVersionKey /LANG=${LANG_ENGLISH} "LegalCopyright"  "Copyright © 2021-2026 ${PUBLISHER}"
VIAddVersionKey /LANG=${LANG_ENGLISH} "FileDescription" "${APP_NAME} Setup"
VIAddVersionKey /LANG=${LANG_ENGLISH} "FileVersion"     "${VERSION}"
VIAddVersionKey /LANG=${LANG_ENGLISH} "ProductVersion"  "${DISPLAY_VERSION}"

;--------------------------------
; Translations (en, pl, de, es, it)

LangString SecProgramName   ${LANG_ENGLISH} "Program files"
LangString SecProgramName   ${LANG_POLISH}  "Pliki programu"
LangString SecProgramName   ${LANG_GERMAN}  "Programmdateien"
LangString SecProgramName   ${LANG_SPANISH} "Archivos del programa"
LangString SecProgramName   ${LANG_ITALIAN} "File del programma"

LangString SecStartMenuName ${LANG_ENGLISH} "Start menu shortcut"
LangString SecStartMenuName ${LANG_POLISH}  "Skrót w menu Start"
LangString SecStartMenuName ${LANG_GERMAN}  "Verknüpfung im Startmenü"
LangString SecStartMenuName ${LANG_SPANISH} "Acceso directo en el menú Inicio"
LangString SecStartMenuName ${LANG_ITALIAN} "Collegamento nel menu Start"

LangString SecDesktopName   ${LANG_ENGLISH} "Desktop shortcut"
LangString SecDesktopName   ${LANG_POLISH}  "Skrót na pulpicie"
LangString SecDesktopName   ${LANG_GERMAN}  "Verknüpfung auf dem Desktop"
LangString SecDesktopName   ${LANG_SPANISH} "Acceso directo en el escritorio"
LangString SecDesktopName   ${LANG_ITALIAN} "Collegamento sul desktop"

LangString SecAutostartName ${LANG_ENGLISH} "Start with Windows"
LangString SecAutostartName ${LANG_POLISH}  "Uruchamiaj razem z Windows"
LangString SecAutostartName ${LANG_GERMAN}  "Mit Windows starten"
LangString SecAutostartName ${LANG_SPANISH} "Iniciar con Windows"
LangString SecAutostartName ${LANG_ITALIAN} "Avvia con Windows"

LangString SecProgramDesc   ${LANG_ENGLISH} "The application itself (required)."
LangString SecProgramDesc   ${LANG_POLISH}  "Sama aplikacja (wymagane)."
LangString SecProgramDesc   ${LANG_GERMAN}  "Die Anwendung selbst (erforderlich)."
LangString SecProgramDesc   ${LANG_SPANISH} "La aplicación (obligatorio)."
LangString SecProgramDesc   ${LANG_ITALIAN} "L'applicazione (obbligatorio)."

LangString SecStartMenuDesc ${LANG_ENGLISH} "Adds ${APP_NAME} to the Start menu."
LangString SecStartMenuDesc ${LANG_POLISH}  "Dodaje ${APP_NAME} do menu Start."
LangString SecStartMenuDesc ${LANG_GERMAN}  "Fügt ${APP_NAME} dem Startmenü hinzu."
LangString SecStartMenuDesc ${LANG_SPANISH} "Añade ${APP_NAME} al menú Inicio."
LangString SecStartMenuDesc ${LANG_ITALIAN} "Aggiunge ${APP_NAME} al menu Start."

LangString SecDesktopDesc   ${LANG_ENGLISH} "Adds a shortcut to the desktop."
LangString SecDesktopDesc   ${LANG_POLISH}  "Dodaje skrót na pulpicie."
LangString SecDesktopDesc   ${LANG_GERMAN}  "Fügt eine Verknüpfung auf dem Desktop hinzu."
LangString SecDesktopDesc   ${LANG_SPANISH} "Añade un acceso directo en el escritorio."
LangString SecDesktopDesc   ${LANG_ITALIAN} "Aggiunge un collegamento sul desktop."

LangString SecAutostartDesc ${LANG_ENGLISH} "Starts ${APP_NAME} automatically when you sign in to Windows."
LangString SecAutostartDesc ${LANG_POLISH}  "Uruchamia ${APP_NAME} automatycznie po zalogowaniu do Windows."
LangString SecAutostartDesc ${LANG_GERMAN}  "Startet ${APP_NAME} automatisch bei der Anmeldung an Windows."
LangString SecAutostartDesc ${LANG_SPANISH} "Inicia ${APP_NAME} automáticamente al iniciar sesión en Windows."
LangString SecAutostartDesc ${LANG_ITALIAN} "Avvia ${APP_NAME} automaticamente all'accesso a Windows."

LangString NetMissing ${LANG_ENGLISH} "${APP_NAME} requires .NET Framework 4.8, which is not installed.$\r$\n$\r$\nOpen the download page now?"
LangString NetMissing ${LANG_POLISH}  "${APP_NAME} wymaga .NET Framework 4.8, który nie jest zainstalowany.$\r$\n$\r$\nCzy otworzyć stronę pobierania?"
LangString NetMissing ${LANG_GERMAN}  "${APP_NAME} benötigt .NET Framework 4.8, das nicht installiert ist.$\r$\n$\r$\nDownload-Seite jetzt öffnen?"
LangString NetMissing ${LANG_SPANISH} "${APP_NAME} requiere .NET Framework 4.8, que no está instalado.$\r$\n$\r$\n¿Abrir ahora la página de descarga?"
LangString NetMissing ${LANG_ITALIAN} "${APP_NAME} richiede .NET Framework 4.8, che non è installato.$\r$\n$\r$\nAprire ora la pagina di download?"

LangString AppRunning ${LANG_ENGLISH} "${APP_NAME} is running.$\r$\n$\r$\nRestore it from the system tray, close its window, and then click Retry."
LangString AppRunning ${LANG_POLISH}  "${APP_NAME} jest uruchomiony.$\r$\n$\r$\nPrzywróć go z zasobnika systemowego, zamknij jego okno, a następnie kliknij Ponów próbę."
LangString AppRunning ${LANG_GERMAN}  "${APP_NAME} wird ausgeführt.$\r$\n$\r$\nStellen Sie das Programm aus dem Infobereich wieder her, schließen Sie das Fenster und klicken Sie dann auf Wiederholen."
LangString AppRunning ${LANG_SPANISH} "${APP_NAME} se está ejecutando.$\r$\n$\r$\nRestáurelo desde la bandeja del sistema, cierre su ventana y haga clic en Reintentar."
LangString AppRunning ${LANG_ITALIAN} "${APP_NAME} è in esecuzione.$\r$\n$\r$\nRipristinalo dall'area di notifica, chiudi la finestra e fai clic su Riprova."

;--------------------------------
; Helpers

; The app keeps unsaved changes in memory and saves them when its window closes,
; so it is never killed - the user is asked to close it.
!macro WaitForAppClosed
  ${Do}
    nsExec::ExecToStack '"$SYSDIR\cmd.exe" /c ""$SYSDIR\tasklist.exe" /FI "IMAGENAME eq ${APP_EXE}" /NH | "$SYSDIR\find.exe" /I "${APP_EXE}""'
    Pop $0 ; exit code: 0 = found
    Pop $1 ; output (unused)
    ${If} $0 != 0
      ${ExitDo}
    ${EndIf}
    MessageBox MB_RETRYCANCEL|MB_ICONEXCLAMATION "$(AppRunning)" /SD IDCANCEL IDRETRY +2
    Abort
  ${Loop}
!macroend

Function .onInit
  !insertmacro MUI_LANGDLL_DISPLAY

  ReadRegDWORD $0 HKLM "SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full" "Release"
  ${If} $0 < ${NET48_RELEASE}
    MessageBox MB_YESNO|MB_ICONSTOP "$(NetMissing)" /SD IDNO IDNO +2
    ExecShell "open" "https://dotnet.microsoft.com/download/dotnet-framework/net48"
    Abort
  ${EndIf}

  ; makensis /DSKIP_APP_CHECK - only for previewing the pages while the app is running
  !ifndef SKIP_APP_CHECK
    !insertmacro WaitForAppClosed
  !endif
FunctionEnd

; Start the app without administrator rights, as the signed-in user
; (its data lives in that user's %APPDATA%)
Function LaunchApp
  Exec '"$WINDIR\explorer.exe" "$INSTDIR\${APP_EXE}"'
FunctionEnd

;--------------------------------
; Sections

Section "$(SecProgramName)" SecProgram
  SectionIn RO
  SetShellVarContext all

  ; Upgrades: drop optional items from a previous install; selected sections re-create them.
  ; Autostart lives in HKCU (the app's Options window manages it without admin rights);
  ; versions up to 26.12.1 wrote it to HKLM.
  Delete "$SMPROGRAMS\${APP_NAME}.lnk"
  Delete "$DESKTOP\${APP_NAME}.lnk"
  DeleteRegValue HKLM "${RUN_KEY}" "${APP_ID}"
  DeleteRegValue HKCU "${RUN_KEY}" "${APP_ID}"

  SetOutPath "$INSTDIR"
  File "${SRC_DIR}\${APP_EXE}"
  File "${SRC_DIR}\${APP_EXE}.config"
  File "/oname=LICENSE.txt" "build\LICENSE.txt"

  WriteUninstaller "$INSTDIR\Uninstall.exe"

  WriteRegStr   HKLM "${UNINST_KEY}" "DisplayName"          "${APP_NAME}"
  WriteRegStr   HKLM "${UNINST_KEY}" "DisplayVersion"       "${DISPLAY_VERSION}"
  WriteRegStr   HKLM "${UNINST_KEY}" "Publisher"            "${PUBLISHER}"
  WriteRegStr   HKLM "${UNINST_KEY}" "DisplayIcon"          "$INSTDIR\${APP_EXE},0"
  WriteRegStr   HKLM "${UNINST_KEY}" "InstallLocation"      "$INSTDIR"
  WriteRegStr   HKLM "${UNINST_KEY}" "UninstallString"      '"$INSTDIR\Uninstall.exe"'
  WriteRegStr   HKLM "${UNINST_KEY}" "QuietUninstallString" '"$INSTDIR\Uninstall.exe" /S'
  WriteRegDWORD HKLM "${UNINST_KEY}" "NoModify" 1
  WriteRegDWORD HKLM "${UNINST_KEY}" "NoRepair" 1
  ${GetSize} "$INSTDIR" "/S=0K" $0 $1 $2
  IntFmt $0 "0x%08X" $0
  WriteRegDWORD HKLM "${UNINST_KEY}" "EstimatedSize" "$0"
SectionEnd

Section "$(SecStartMenuName)" SecStartMenu
  SetShellVarContext all
  CreateShortCut "$SMPROGRAMS\${APP_NAME}.lnk" "$INSTDIR\${APP_EXE}"
SectionEnd

Section /o "$(SecDesktopName)" SecDesktop
  SetShellVarContext all
  CreateShortCut "$DESKTOP\${APP_NAME}.lnk" "$INSTDIR\${APP_EXE}"
SectionEnd

; For the user who runs the installer (same user unless elevated with another account)
Section /o "$(SecAutostartName)" SecAutostart
  WriteRegStr HKCU "${RUN_KEY}" "${APP_ID}" '"$INSTDIR\${APP_EXE}"'
SectionEnd

!insertmacro MUI_FUNCTION_DESCRIPTION_BEGIN
  !insertmacro MUI_DESCRIPTION_TEXT ${SecProgram}   $(SecProgramDesc)
  !insertmacro MUI_DESCRIPTION_TEXT ${SecStartMenu} $(SecStartMenuDesc)
  !insertmacro MUI_DESCRIPTION_TEXT ${SecDesktop}   $(SecDesktopDesc)
  !insertmacro MUI_DESCRIPTION_TEXT ${SecAutostart} $(SecAutostartDesc)
!insertmacro MUI_FUNCTION_DESCRIPTION_END

;--------------------------------
; Uninstaller
; Snippets in each user's %APPDATA%\ShortTextHelper are kept on purpose.

Function un.onInit
  !insertmacro MUI_UNGETLANGUAGE
  !insertmacro WaitForAppClosed
FunctionEnd

Section "Uninstall"
  SetShellVarContext all

  Delete "$SMPROGRAMS\${APP_NAME}.lnk"
  Delete "$DESKTOP\${APP_NAME}.lnk"
  DeleteRegValue HKLM "${RUN_KEY}" "${APP_ID}"
  DeleteRegValue HKCU "${RUN_KEY}" "${APP_ID}"

  Delete "$INSTDIR\${APP_EXE}"
  Delete "$INSTDIR\${APP_EXE}.config"
  Delete "$INSTDIR\LICENSE.txt"
  Delete "$INSTDIR\Uninstall.exe"
  RMDir "$INSTDIR"

  DeleteRegKey HKLM "${UNINST_KEY}"
SectionEnd
