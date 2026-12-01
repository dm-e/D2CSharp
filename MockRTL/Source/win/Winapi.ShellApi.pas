{
  D2C Runtime Library (RTL)

  This Delphi source file provides a common mock interface
  for the runtime libraries of the source code converters
  developed by t2t-soft.

  It serves as the basis for generating mock implementations
  in various target languages. The generated files serve as
  a starting point for manual completion of the corresponding
  runtime libraries.

  Originally developed for the D2CSharp project.

  This mock interface is based on publicly available API
  documentation and independently developed declarations.

  No proprietary Embarcadero RTL implementation source code
  is included in this file.

  Copyright (c) 2026 Dr. Detlef Meyer-Eltz, t2t-soft
  SPDX-License-Identifier: Apache-2.0

  Licensed under the Apache License, Version 2.0 (the "License");
  you may not use this file except in compliance with the License.
  You may obtain a copy of the License at

      https://www.apache.org/licenses/LICENSE-2.0

  Unless required by applicable law or agreed to in writing, software
  distributed under the License is distributed on an "AS IS" BASIS,
  WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
  See the License for the specific language governing permissions and
  limitations under the License.

  Part of the shared runtime library infrastructure of t2t-soft.
  See LICENSE and NOTICE.
}

{
  Unit-specific notes:

  Declaration-oriented mock of selected Winapi.ShellApi declarations.
  This file is independently written for source translation.
  It does not call Windows and does not implement Shell API behavior.
  The records describe source-level members, not guaranteed native layouts.
}

unit Winapi.ShellApi;

interface

{$HPPEMIT '#include <shellapi.h>'}
{$HPPEMIT '#include <shlobj.h>'}

const
  // Window display modes (retained here for the original mock's users).
  SW_HIDE = 0;
  {$EXTERNALSYM SW_HIDE}
  SW_SHOWNORMAL = 1;
  {$EXTERNALSYM SW_SHOWNORMAL}
  SW_NORMAL = 1;
  {$EXTERNALSYM SW_NORMAL}
  SW_SHOWMINIMIZED = 2;
  {$EXTERNALSYM SW_SHOWMINIMIZED}
  SW_SHOWMAXIMIZED = 3;
  {$EXTERNALSYM SW_SHOWMAXIMIZED}
  SW_MAXIMIZE = 3;
  {$EXTERNALSYM SW_MAXIMIZE}
  SW_SHOWNOACTIVATE = 4;
  {$EXTERNALSYM SW_SHOWNOACTIVATE}
  SW_SHOW = 5;
  {$EXTERNALSYM SW_SHOW}
  SW_MINIMIZE = 6;
  {$EXTERNALSYM SW_MINIMIZE}
  SW_SHOWMINNOACTIVE = 7;
  {$EXTERNALSYM SW_SHOWMINNOACTIVE}
  SW_SHOWNA = 8;
  {$EXTERNALSYM SW_SHOWNA}
  SW_RESTORE = 9;
  {$EXTERNALSYM SW_RESTORE}
  SW_SHOWDEFAULT = 10;
  {$EXTERNALSYM SW_SHOWDEFAULT}
  SW_FORCEMINIMIZE = 11;
  {$EXTERNALSYM SW_FORCEMINIMIZE}

  // ShellExecute error results (values <= 32 indicate failure).
  SE_ERR_FNF = 2;
  {$EXTERNALSYM SE_ERR_FNF}
  SE_ERR_PNF = 3;
  {$EXTERNALSYM SE_ERR_PNF}
  SE_ERR_ACCESSDENIED = 5;
  {$EXTERNALSYM SE_ERR_ACCESSDENIED}
  SE_ERR_OOM = 8;
  {$EXTERNALSYM SE_ERR_OOM}
  SE_ERR_DLLNOTFOUND = 32;
  {$EXTERNALSYM SE_ERR_DLLNOTFOUND}
  SE_ERR_SHARE = 26;
  {$EXTERNALSYM SE_ERR_SHARE}
  SE_ERR_ASSOCINCOMPLETE = 27;
  {$EXTERNALSYM SE_ERR_ASSOCINCOMPLETE}
  SE_ERR_DDETIMEOUT = 28;
  {$EXTERNALSYM SE_ERR_DDETIMEOUT}
  SE_ERR_DDEFAIL = 29;
  {$EXTERNALSYM SE_ERR_DDEFAIL}
  SE_ERR_DDEBUSY = 30;
  {$EXTERNALSYM SE_ERR_DDEBUSY}
  SE_ERR_NOASSOC = 31;
  {$EXTERNALSYM SE_ERR_NOASSOC}

  // ShellExecuteEx mask values.
  SEE_MASK_CLASSNAME = $00000001;
  {$EXTERNALSYM SEE_MASK_CLASSNAME}
  SEE_MASK_CLASSKEY = $00000003;
  {$EXTERNALSYM SEE_MASK_CLASSKEY}
  SEE_MASK_IDLIST = $00000004;
  {$EXTERNALSYM SEE_MASK_IDLIST}
  SEE_MASK_INVOKEIDLIST = $0000000C;
  {$EXTERNALSYM SEE_MASK_INVOKEIDLIST}
  SEE_MASK_ICON = $00000010;
  {$EXTERNALSYM SEE_MASK_ICON}
  SEE_MASK_HOTKEY = $00000020;
  {$EXTERNALSYM SEE_MASK_HOTKEY}
  SEE_MASK_NOCLOSEPROCESS = $00000040;
  {$EXTERNALSYM SEE_MASK_NOCLOSEPROCESS}
  SEE_MASK_CONNECTNETDRV = $00000080;
  {$EXTERNALSYM SEE_MASK_CONNECTNETDRV}
  SEE_MASK_NOASYNC = $00000100;
  {$EXTERNALSYM SEE_MASK_NOASYNC}
  SEE_MASK_FLAG_DDEWAIT = $00000100;
  {$EXTERNALSYM SEE_MASK_FLAG_DDEWAIT}
  SEE_MASK_DOENVSUBST = $00000200;
  {$EXTERNALSYM SEE_MASK_DOENVSUBST}
  SEE_MASK_FLAG_NO_UI = $00000400;
  {$EXTERNALSYM SEE_MASK_FLAG_NO_UI}
  SEE_MASK_UNICODE = $00004000;
  {$EXTERNALSYM SEE_MASK_UNICODE}
  SEE_MASK_NO_CONSOLE = $00008000;
  {$EXTERNALSYM SEE_MASK_NO_CONSOLE}
  SEE_MASK_ASYNCOK = $00100000;
  {$EXTERNALSYM SEE_MASK_ASYNCOK}
  SEE_MASK_HMONITOR = $00200000;
  {$EXTERNALSYM SEE_MASK_HMONITOR}
  SEE_MASK_NOZONECHECKS = $00800000;
  {$EXTERNALSYM SEE_MASK_NOZONECHECKS}
  SEE_MASK_WAITFORINPUTIDLE = $02000000;
  {$EXTERNALSYM SEE_MASK_WAITFORINPUTIDLE}
  SEE_MASK_FLAG_LOG_USAGE = $04000000;
  {$EXTERNALSYM SEE_MASK_FLAG_LOG_USAGE}

  // SHFileOperation operation codes.
  FO_MOVE = $0001;
  {$EXTERNALSYM FO_MOVE}
  FO_COPY = $0002;
  {$EXTERNALSYM FO_COPY}
  FO_DELETE = $0003;
  {$EXTERNALSYM FO_DELETE}
  FO_RENAME = $0004;
  {$EXTERNALSYM FO_RENAME}

  // SHFileOperation flags.
  FOF_MULTIDESTFILES = $0001;
  {$EXTERNALSYM FOF_MULTIDESTFILES}
  FOF_CONFIRMMOUSE = $0002;
  {$EXTERNALSYM FOF_CONFIRMMOUSE}
  FOF_SILENT = $0004;
  {$EXTERNALSYM FOF_SILENT}
  FOF_RENAMEONCOLLISION = $0008;
  {$EXTERNALSYM FOF_RENAMEONCOLLISION}
  FOF_NOCONFIRMATION = $0010;
  {$EXTERNALSYM FOF_NOCONFIRMATION}
  FOF_WANTMAPPINGHANDLE = $0020;
  {$EXTERNALSYM FOF_WANTMAPPINGHANDLE}
  FOF_ALLOWUNDO = $0040;
  {$EXTERNALSYM FOF_ALLOWUNDO}
  FOF_FILESONLY = $0080;
  {$EXTERNALSYM FOF_FILESONLY}
  FOF_SIMPLEPROGRESS = $0100;
  {$EXTERNALSYM FOF_SIMPLEPROGRESS}
  FOF_NOCONFIRMMKDIR = $0200;
  {$EXTERNALSYM FOF_NOCONFIRMMKDIR}
  FOF_NOERRORUI = $0400;
  {$EXTERNALSYM FOF_NOERRORUI}
  FOF_NOCOPYSECURITYATTRIBS = $0800;
  {$EXTERNALSYM FOF_NOCOPYSECURITYATTRIBS}
  FOF_NORECURSION = $1000;
  {$EXTERNALSYM FOF_NORECURSION}
  FOF_NO_CONNECTED_ELEMENTS = $2000;
  {$EXTERNALSYM FOF_NO_CONNECTED_ELEMENTS}
  FOF_WANTNUKEWARNING = $4000;
  {$EXTERNALSYM FOF_WANTNUKEWARNING}
  FOF_NORECURSEREPARSE = $8000;
  {$EXTERNALSYM FOF_NORECURSEREPARSE}

  // SHGetFileInfo flags.
  SHGFI_ICON = $000000100;
  {$EXTERNALSYM SHGFI_ICON}
  SHGFI_DISPLAYNAME = $000000200;
  {$EXTERNALSYM SHGFI_DISPLAYNAME}
  SHGFI_TYPENAME = $000000400;
  {$EXTERNALSYM SHGFI_TYPENAME}
  SHGFI_ATTRIBUTES = $000000800;
  {$EXTERNALSYM SHGFI_ATTRIBUTES}
  SHGFI_ICONLOCATION = $000001000;
  {$EXTERNALSYM SHGFI_ICONLOCATION}
  SHGFI_EXETYPE = $000002000;
  {$EXTERNALSYM SHGFI_EXETYPE}
  SHGFI_SYSICONINDEX = $000004000;
  {$EXTERNALSYM SHGFI_SYSICONINDEX}
  SHGFI_LINKOVERLAY = $000008000;
  {$EXTERNALSYM SHGFI_LINKOVERLAY}
  SHGFI_SELECTED = $000010000;
  {$EXTERNALSYM SHGFI_SELECTED}
  SHGFI_ATTR_SPECIFIED = $000020000;
  {$EXTERNALSYM SHGFI_ATTR_SPECIFIED}
  SHGFI_LARGEICON = $000000000;
  {$EXTERNALSYM SHGFI_LARGEICON}
  SHGFI_SMALLICON = $000000001;
  {$EXTERNALSYM SHGFI_SMALLICON}
  SHGFI_OPENICON = $000000002;
  {$EXTERNALSYM SHGFI_OPENICON}
  SHGFI_SHELLICONSIZE = $000000004;
  {$EXTERNALSYM SHGFI_SHELLICONSIZE}
  SHGFI_PIDL = $000000008;
  {$EXTERNALSYM SHGFI_PIDL}
  SHGFI_USEFILEATTRIBUTES = $000000010;
  {$EXTERNALSYM SHGFI_USEFILEATTRIBUTES}
  SHGFI_ADDOVERLAYS = $000000020;
  {$EXTERNALSYM SHGFI_ADDOVERLAYS}
  SHGFI_OVERLAYINDEX = $000000040;
  {$EXTERNALSYM SHGFI_OVERLAYINDEX}

  // Shell notification event flags (selected).
  SHCNE_RENAMEITEM = $00000001;
  {$EXTERNALSYM SHCNE_RENAMEITEM}
  SHCNE_CREATE = $00000002;
  {$EXTERNALSYM SHCNE_CREATE}
  SHCNE_DELETE = $00000004;
  {$EXTERNALSYM SHCNE_DELETE}
  SHCNE_MKDIR = $00000008;
  {$EXTERNALSYM SHCNE_MKDIR}
  SHCNE_RMDIR = $00000010;
  {$EXTERNALSYM SHCNE_RMDIR}
  SHCNE_MEDIAINSERTED = $00000020;
  {$EXTERNALSYM SHCNE_MEDIAINSERTED}
  SHCNE_MEDIAREMOVED = $00000040;
  {$EXTERNALSYM SHCNE_MEDIAREMOVED}
  SHCNE_DRIVEREMOVED = $00000080;
  {$EXTERNALSYM SHCNE_DRIVEREMOVED}
  SHCNE_DRIVEADD = $00000100;
  {$EXTERNALSYM SHCNE_DRIVEADD}
  SHCNE_UPDATEDIR = $00001000;
  {$EXTERNALSYM SHCNE_UPDATEDIR}
  SHCNE_UPDATEITEM = $00002000;
  {$EXTERNALSYM SHCNE_UPDATEITEM}
  SHCNE_ASSOCCHANGED = $08000000;
  {$EXTERNALSYM SHCNE_ASSOCCHANGED}
  SHCNE_ALLEVENTS = $7FFFFFFF;
  {$EXTERNALSYM SHCNE_ALLEVENTS}
  SHCNF_IDLIST = $0000;
  {$EXTERNALSYM SHCNF_IDLIST}
  SHCNF_PATHA = $0001;
  {$EXTERNALSYM SHCNF_PATHA}
  SHCNF_PRINTERA = $0002;
  {$EXTERNALSYM SHCNF_PRINTERA}
  SHCNF_DWORD = $0003;
  {$EXTERNALSYM SHCNF_DWORD}
  SHCNF_PATHW = $0005;
  {$EXTERNALSYM SHCNF_PATHW}
  SHCNF_PRINTERW = $0006;
  {$EXTERNALSYM SHCNF_PRINTERW}
  SHCNF_FLUSH = $1000;
  {$EXTERNALSYM SHCNF_FLUSH}
  SHCNF_FLUSHNOWAIT = $2000;
  {$EXTERNALSYM SHCNF_FLUSHNOWAIT}

type
  // Do not assume binary-compatible native packing for these mock records.
  TShellExecuteInfo = record
    cbSize: Cardinal;
    fMask: Cardinal;
    Wnd: NativeUInt;
    lpVerb: PChar;
    lpFile: PChar;
    lpParameters: PChar;
    lpDirectory: PChar;
    nShow: Integer;
    hInstApp: NativeUInt;
    lpIDList: Pointer;
    lpClass: PChar;
    hkeyClass: NativeUInt;
    dwHotKey: Cardinal;
    hIcon: NativeUInt;
    hProcess: NativeUInt;
  end;
  PShellExecuteInfo = ^TShellExecuteInfo;

  TSHFileOpStruct = record
    Wnd: NativeUInt;
    wFunc: Cardinal;
    pFrom: PChar;
    pTo: PChar;
    fFlags: Word;
    fAnyOperationsAborted: LongBool;
    hNameMappings: Pointer;
    lpszProgressTitle: PChar;
  end;
  PSHFileOpStruct = ^TSHFileOpStruct;

  TSHFileInfo = record
    hIcon: NativeUInt;
    iIcon: Integer;
    dwAttributes: Cardinal;
    szDisplayName: array[0..259] of Char;
    szTypeName: array[0..79] of Char;
  end;
  PSHFileInfo = ^TSHFileInfo;

  TSHNameMapping = record
    pszOldPath: PChar;
    pszNewPath: PChar;
    cchOldPath: Integer;
    cchNewPath: Integer;
  end;
  PSHNameMapping = ^TSHNameMapping;

  // Preserve the existing declaration used by DelphiSudoku.
function ShellExecute(hWnd: Integer; Operation: string; FileName: PChar;
  Parameters: PChar; Directory: PChar; ShowCmd: Integer): Integer;
{$EXTERNALSYM ShellExecute}

// Unicode-oriented declaration variants used by newer applications.
// Pascal keeps stub bodies; EXTERNALSYM binds C++ output to the SDK instead.
function ShellExecuteW(hWnd: NativeUInt; Operation, FileName,
  Parameters, Directory: PWideChar; ShowCmd: Integer): NativeUInt;
{$EXTERNALSYM ShellExecuteW}
function ShellExecuteEx(var ExecuteInfo: TShellExecuteInfo): LongBool;
{$EXTERNALSYM ShellExecuteEx}
function SHFileOperation(var FileOp: TSHFileOpStruct): Integer;
{$EXTERNALSYM SHFileOperation}
function SHGetFileInfo(Path: PChar; FileAttributes: Cardinal;
  var FileInfo: TSHFileInfo; FileInfoSize: Cardinal;
  Flags: Cardinal): NativeUInt;
{$EXTERNALSYM SHGetFileInfo}
procedure SHChangeNotify(EventId: Longint; Flags: Cardinal;
  Item1, Item2: Pointer);
{$EXTERNALSYM SHChangeNotify}
procedure SHFreeNameMappings(NameMappings: Pointer);
{$EXTERNALSYM SHFreeNameMappings}

implementation

function ShellExecute(hWnd: Integer; Operation: string; FileName: PChar;
  Parameters: PChar; Directory: PChar; ShowCmd: Integer): Integer;
begin
  Result := 0;
end;

function ShellExecuteW(hWnd: NativeUInt; Operation, FileName,
  Parameters, Directory: PWideChar; ShowCmd: Integer): NativeUInt;
begin
  Result := 0;
end;

function ShellExecuteEx(var ExecuteInfo: TShellExecuteInfo): LongBool;
begin
  Result := False;
end;

function SHFileOperation(var FileOp: TSHFileOpStruct): Integer;
begin
  Result := 0;
end;

function SHGetFileInfo(Path: PChar; FileAttributes: Cardinal;
  var FileInfo: TSHFileInfo; FileInfoSize: Cardinal;
  Flags: Cardinal): NativeUInt;
begin
  Result := 0;
end;

procedure SHChangeNotify(EventId: Longint; Flags: Cardinal;
  Item1, Item2: Pointer);
begin
end;

procedure SHFreeNameMappings(NameMappings: Pointer);
begin
end;

end.
