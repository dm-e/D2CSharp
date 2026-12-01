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

  Mocking declarations for Delphi Winapi.Windows.
  Target compatibility: RAD Studio XE3.

  This file intentionally contains declarations and empty implementations
  only. It is not a replacement for the Windows API and is intended as input
  for source code translation and type resolution.
}

unit Winapi.Windows;

interface



type
  { Basic Win32 scalar types. }
  BOOL = LongBool;
  BYTE = System.Byte;
  PBYTE = ^BYTE;
  LPBYTE = PBYTE;

  WORD = System.Word;
  PWORD = ^WORD;
  LPWORD = PWORD;

  DWORD = LongWord;
  PDWORD = ^DWORD;
  LPDWORD = PDWORD;

  INT = Integer;
  PINT = ^INT;
  UINT = Cardinal;
  PUINT = ^UINT;

  LONG = LongInt;
  PLONG = ^LONG;
  ULONG = LongWord;
  PULONG = ^ULONG;

  SHORT = SmallInt;
  USHORT = Word;

  DWORD_PTR = NativeUInt;
  ULONG_PTR = NativeUInt;
  LONG_PTR = NativeInt;
  UINT_PTR = NativeUInt;
  INT_PTR = NativeInt;
  SIZE_T = NativeUInt;
  SSIZE_T = NativeInt;

  WPARAM = NativeUInt;
  LPARAM = NativeInt;
  LRESULT = NativeInt;

  ATOM = Word;
  LANGID = Word;
  LCID = DWORD;
  LCTYPE = DWORD;
  COLORREF = DWORD;

  THandle = System.THandle;
  HANDLE = THandle;
  PHANDLE = ^HANDLE;

  HWND = type THandle;
  PHWND = ^HWND;
  HDC = type THandle;
  HGDIOBJ = type THandle;
  HBITMAP = type THandle;
  HBRUSH = type THandle;
  HFONT = type THandle;
  HPEN = type THandle;
  HRGN = type THandle;
  HPALETTE = type THandle;
  HICON = type THandle;
  HCURSOR = type THandle;
  HMENU = type THandle;
  HINSTANCE = type THandle;
  HINST = HINSTANCE;
  HMODULE = type THandle;
  HGLOBAL = type THandle;
  HLOCAL = type THandle;
  HRSRC = type THandle;
  HHOOK = type THandle;
  HMONITOR = type THandle;
  HKEY = type THandle;

  PHKEY = ^HKEY;

  PVOID = Pointer;
  LPVOID = Pointer;
  LPCVOID = Pointer;

  PCHARA = PAnsiChar;
  LPSTR = PAnsiChar;
  LPCSTR = PAnsiChar;

  WCHAR = WideChar;
  PWCHAR = PWideChar;
  LPWSTR = PWideChar;
  LPCWSTR = PWideChar;

  LPTSTR = PChar;
  LPCTSTR = PChar;

  FARPROC = Pointer;
  PROC = Pointer;

  TPoint = record
    X: LONG;
    Y: LONG;
  end;
  PPoint = ^TPoint;
  POINT = TPoint;
  PPOINT = ^POINT;

  TSize = record
    cx: LONG;
    cy: LONG;
  end;
  PSize = ^TSize;
  SIZE = TSize;
  PSIZE = ^SIZE;

  TRect = record
    Left: LONG;
    Top: LONG;
    Right: LONG;
    Bottom: LONG;
  end;
  PRect = ^TRect;
  RECT = TRect;
  PRECT = ^RECT;
  LPRECT = PRECT;
  LPCRECT = ^RECT;

  { Notification header used by Winapi.Messages.TWMNotify. }
  TNMHdr = record
    hwndFrom: HWND;
    idFrom: UINT_PTR;
    code: UINT;
  end;
  PNMHdr = ^TNMHdr;

  TPointL = record
    x, y: LONG;
  end;

  TVSFixedFileInfo = record
    dwSignature, dwStrucVersion: DWORD;
    dwFileVersionMS, dwFileVersionLS: DWORD;
    dwProductVersionMS, dwProductVersionLS: DWORD;
    dwFileFlagsMask, dwFileFlags, dwFileOS, dwFileType, dwFileSubtype: DWORD;
    dwFileDateMS, dwFileDateLS: DWORD;
  end;
  PVSFixedFileInfo = ^TVSFixedFileInfo;

  TFileTime = record
    dwLowDateTime: DWORD;
    dwHighDateTime: DWORD;
  end;
  PFileTime = ^TFileTime;
  FILETIME = TFileTime;
  PFILETIME = ^FILETIME;

  TSystemTime = record
    wYear: WORD;
    wMonth: WORD;
    wDayOfWeek: WORD;
    wDay: WORD;
    wHour: WORD;
    wMinute: WORD;
    wSecond: WORD;
    wMilliseconds: WORD;
  end;
  PSystemTime = ^TSystemTime;
  SYSTEMTIME = TSystemTime;

  TTimeZoneInformation = record
    Bias: LONG;
    StandardName: array[0..31] of WideChar;
    StandardDate: TSystemTime;
    StandardBias: LONG;
    DaylightName: array[0..31] of WideChar;
    DaylightDate: TSystemTime;
    DaylightBias: LONG;
  end;
  TIME_ZONE_INFORMATION = TTimeZoneInformation;
  PSYSTEMTIME = ^SYSTEMTIME;

  TSecurityAttributes = record
    nLength: DWORD;
    lpSecurityDescriptor: Pointer;
    bInheritHandle: BOOL;
  end;
  PSecurityAttributes = ^TSecurityAttributes;
  SECURITY_ATTRIBUTES = TSecurityAttributes;
  PSECURITY_ATTRIBUTES = ^SECURITY_ATTRIBUTES;
  LPSECURITY_ATTRIBUTES = PSECURITY_ATTRIBUTES;

  TOverlapped = record
    Internal: ULONG_PTR;
    InternalHigh: ULONG_PTR;
    Offset: DWORD;
    OffsetHigh: DWORD;
    hEvent: THandle;
  end;
  POverlapped = ^TOverlapped;
  OVERLAPPED = TOverlapped;
  LPOVERLAPPED = ^OVERLAPPED;

  TMsg = record
    hwnd: HWND;
    message: UINT;
    wParam: WPARAM;
    lParam: LPARAM;
    time: DWORD;
    pt: TPoint;
  end;
  PMsg = ^TMsg;
  MSG = TMsg;
  PMSG = ^MSG;
  LPMSG = PMSG;

  TFNWndProc = function(hWnd: HWND; Msg: UINT; wParam: WPARAM;
    lParam: LPARAM): LRESULT; stdcall;
  WNDPROC = TFNWndProc;

  TWndClass = record
    style: UINT;
    lpfnWndProc: WNDPROC;
    cbClsExtra: Integer;
    cbWndExtra: Integer;
    hInstance: HINST;
    hIcon: HICON;
    hCursor: HCURSOR;
    hbrBackground: HBRUSH;
    lpszMenuName: PChar;
    lpszClassName: PChar;
  end;
  PWndClass = ^TWndClass;
  WNDCLASS = TWndClass;
  PWNDCLASS = ^WNDCLASS;

  TWndClassEx = record
    cbSize: UINT;
    style: UINT;
    lpfnWndProc: WNDPROC;
    cbClsExtra: Integer;
    cbWndExtra: Integer;
    hInstance: HINST;
    hIcon: HICON;
    hCursor: HCURSOR;
    hbrBackground: HBRUSH;
    lpszMenuName: PChar;
    lpszClassName: PChar;
    hIconSm: HICON;
  end;
  PWndClassEx = ^TWndClassEx;
  WNDCLASSEX = TWndClassEx;
  PWNDCLASSEX = ^WNDCLASSEX;

  TStartupInfo = record
    cb: DWORD;
    lpReserved: PChar;
    lpDesktop: PChar;
    lpTitle: PChar;
    dwX: DWORD;
    dwY: DWORD;
    dwXSize: DWORD;
    dwYSize: DWORD;
    dwXCountChars: DWORD;
    dwYCountChars: DWORD;
    dwFillAttribute: DWORD;
    dwFlags: DWORD;
    wShowWindow: WORD;
    cbReserved2: WORD;
    lpReserved2: PBYTE;
    hStdInput: THandle;
    hStdOutput: THandle;
    hStdError: THandle;
  end;
  PStartupInfo = ^TStartupInfo;
  STARTUPINFO = TStartupInfo;
  LPSTARTUPINFO = ^STARTUPINFO;

  TProcessInformation = record
    hProcess: THandle;
    hThread: THandle;
    dwProcessId: DWORD;
    dwThreadId: DWORD;
  end;
  PProcessInformation = ^TProcessInformation;
  PROCESS_INFORMATION = TProcessInformation;
  LPPROCESS_INFORMATION = ^PROCESS_INFORMATION;

  TWin32FindData = record
    dwFileAttributes: DWORD;
    ftCreationTime: TFileTime;
    ftLastAccessTime: TFileTime;
    ftLastWriteTime: TFileTime;
    nFileSizeHigh: DWORD;
    nFileSizeLow: DWORD;
    dwReserved0: DWORD;
    dwReserved1: DWORD;
    cFileName: array[0..259] of System.Char;
    cAlternateFileName: array[0..13] of System.Char;
  end;
  PWin32FindData = ^TWin32FindData;

const
  { SDK names are external in C++ output; Delphi-only vk aliases stay local. }
  { Virtual-key codes; Pascal identifiers are case-insensitive. }
  VK_SHIFT = $10;
  {$EXTERNALSYM VK_SHIFT}
  vkTab = $09;
  vkPrior = $21;
  vkNext = $22;
  vkEnd = $23;
  vkHome = $24;
  vkLeft = $25;
  vkUp = $26;
  vkRight = $27;
  vkDown = $28;
  vkDelete = $2E;

  MAX_PATH = 260;
  {$EXTERNALSYM MAX_PATH}

  INVALID_HANDLE_VALUE = THandle(-1);
  {$EXTERNALSYM INVALID_HANDLE_VALUE}

  INFINITE = DWORD($FFFFFFFF);
  {$EXTERNALSYM INFINITE}
  WAIT_OBJECT_0 = DWORD($00000000);
  {$EXTERNALSYM WAIT_OBJECT_0}
  WAIT_ABANDONED = DWORD($00000080);
  {$EXTERNALSYM WAIT_ABANDONED}
  WAIT_TIMEOUT = DWORD($00000102);
  {$EXTERNALSYM WAIT_TIMEOUT}
  WAIT_FAILED = DWORD($FFFFFFFF);
  {$EXTERNALSYM WAIT_FAILED}

  GENERIC_READ = DWORD($80000000);
  {$EXTERNALSYM GENERIC_READ}
  GENERIC_WRITE = DWORD($40000000);
  {$EXTERNALSYM GENERIC_WRITE}
  GENERIC_EXECUTE = DWORD($20000000);
  {$EXTERNALSYM GENERIC_EXECUTE}
  GENERIC_ALL = DWORD($10000000);
  {$EXTERNALSYM GENERIC_ALL}

  FILE_SHARE_READ = $00000001;
  {$EXTERNALSYM FILE_SHARE_READ}
  FILE_SHARE_WRITE = $00000002;
  {$EXTERNALSYM FILE_SHARE_WRITE}
  FILE_SHARE_DELETE = $00000004;
  {$EXTERNALSYM FILE_SHARE_DELETE}

  CREATE_NEW = 1;
  {$EXTERNALSYM CREATE_NEW}
  CREATE_ALWAYS = 2;
  {$EXTERNALSYM CREATE_ALWAYS}
  OPEN_EXISTING = 3;
  {$EXTERNALSYM OPEN_EXISTING}
  OPEN_ALWAYS = 4;
  {$EXTERNALSYM OPEN_ALWAYS}
  TRUNCATE_EXISTING = 5;
  {$EXTERNALSYM TRUNCATE_EXISTING}

  FILE_ATTRIBUTE_READONLY = $00000001;
  {$EXTERNALSYM FILE_ATTRIBUTE_READONLY}
  FILE_ATTRIBUTE_HIDDEN = $00000002;
  {$EXTERNALSYM FILE_ATTRIBUTE_HIDDEN}
  FILE_ATTRIBUTE_SYSTEM = $00000004;
  {$EXTERNALSYM FILE_ATTRIBUTE_SYSTEM}
  FILE_ATTRIBUTE_DIRECTORY = $00000010;
  {$EXTERNALSYM FILE_ATTRIBUTE_DIRECTORY}
  FILE_ATTRIBUTE_ARCHIVE = $00000020;
  {$EXTERNALSYM FILE_ATTRIBUTE_ARCHIVE}
  FILE_ATTRIBUTE_NORMAL = $00000080;
  {$EXTERNALSYM FILE_ATTRIBUTE_NORMAL}
  FILE_ATTRIBUTE_TEMPORARY = $00000100;
  {$EXTERNALSYM FILE_ATTRIBUTE_TEMPORARY}
  FILE_ATTRIBUTE_COMPRESSED = $00000800;
  {$EXTERNALSYM FILE_ATTRIBUTE_COMPRESSED}
  FILE_ATTRIBUTE_OFFLINE = $00001000;
  {$EXTERNALSYM FILE_ATTRIBUTE_OFFLINE}
  FILE_ATTRIBUTE_NOT_CONTENT_INDEXED = $00002000;
  {$EXTERNALSYM FILE_ATTRIBUTE_NOT_CONTENT_INDEXED}
  FILE_ATTRIBUTE_ENCRYPTED = $00004000;
  {$EXTERNALSYM FILE_ATTRIBUTE_ENCRYPTED}
  INVALID_FILE_ATTRIBUTES = DWORD($FFFFFFFF);
  {$EXTERNALSYM INVALID_FILE_ATTRIBUTES}

  FILE_BEGIN = 0;
  {$EXTERNALSYM FILE_BEGIN}
  FILE_CURRENT = 1;
  {$EXTERNALSYM FILE_CURRENT}
  FILE_END = 2;
  {$EXTERNALSYM FILE_END}

  ERROR_SUCCESS = 0;
  {$EXTERNALSYM ERROR_SUCCESS}
  ERROR_FILE_NOT_FOUND = 2;
  {$EXTERNALSYM ERROR_FILE_NOT_FOUND}
  ERROR_PATH_NOT_FOUND = 3;
  {$EXTERNALSYM ERROR_PATH_NOT_FOUND}
  ERROR_ACCESS_DENIED = 5;
  {$EXTERNALSYM ERROR_ACCESS_DENIED}
  ERROR_INVALID_HANDLE = 6;
  {$EXTERNALSYM ERROR_INVALID_HANDLE}
  ERROR_NOT_ENOUGH_MEMORY = 8;
  {$EXTERNALSYM ERROR_NOT_ENOUGH_MEMORY}
  ERROR_INVALID_DATA = 13;
  {$EXTERNALSYM ERROR_INVALID_DATA}
  ERROR_OUTOFMEMORY = 14;
  {$EXTERNALSYM ERROR_OUTOFMEMORY}
  ERROR_NO_MORE_FILES = 18;
  {$EXTERNALSYM ERROR_NO_MORE_FILES}
  ERROR_SHARING_VIOLATION = 32;
  {$EXTERNALSYM ERROR_SHARING_VIOLATION}
  ERROR_FILE_EXISTS = 80;
  {$EXTERNALSYM ERROR_FILE_EXISTS}
  ERROR_INVALID_PARAMETER = 87;
  {$EXTERNALSYM ERROR_INVALID_PARAMETER}
  ERROR_INSUFFICIENT_BUFFER = 122;
  {$EXTERNALSYM ERROR_INSUFFICIENT_BUFFER}
  ERROR_ALREADY_EXISTS = 183;
  {$EXTERNALSYM ERROR_ALREADY_EXISTS}

  FORMAT_MESSAGE_ALLOCATE_BUFFER = $00000100;
  {$EXTERNALSYM FORMAT_MESSAGE_ALLOCATE_BUFFER}
  FORMAT_MESSAGE_IGNORE_INSERTS = $00000200;
  {$EXTERNALSYM FORMAT_MESSAGE_IGNORE_INSERTS}
  FORMAT_MESSAGE_FROM_STRING = $00000400;
  {$EXTERNALSYM FORMAT_MESSAGE_FROM_STRING}
  FORMAT_MESSAGE_FROM_HMODULE = $00000800;
  {$EXTERNALSYM FORMAT_MESSAGE_FROM_HMODULE}
  FORMAT_MESSAGE_FROM_SYSTEM = $00001000;
  {$EXTERNALSYM FORMAT_MESSAGE_FROM_SYSTEM}

  MB_OK = $00000000;
  {$EXTERNALSYM MB_OK}
  MB_OKCANCEL = $00000001;
  {$EXTERNALSYM MB_OKCANCEL}
  MB_ABORTRETRYIGNORE = $00000002;
  {$EXTERNALSYM MB_ABORTRETRYIGNORE}
  MB_YESNOCANCEL = $00000003;
  {$EXTERNALSYM MB_YESNOCANCEL}
  MB_YESNO = $00000004;
  {$EXTERNALSYM MB_YESNO}
  MB_RETRYCANCEL = $00000005;
  {$EXTERNALSYM MB_RETRYCANCEL}
  MB_ICONERROR = $00000010;
  {$EXTERNALSYM MB_ICONERROR}
  MB_ICONQUESTION = $00000020;
  {$EXTERNALSYM MB_ICONQUESTION}
  MB_ICONWARNING = $00000030;
  {$EXTERNALSYM MB_ICONWARNING}
  MB_ICONINFORMATION = $00000040;
  {$EXTERNALSYM MB_ICONINFORMATION}

  IDOK = 1;
  {$EXTERNALSYM IDOK}
  IDCANCEL = 2;
  {$EXTERNALSYM IDCANCEL}
  IDABORT = 3;
  {$EXTERNALSYM IDABORT}
  IDRETRY = 4;
  {$EXTERNALSYM IDRETRY}
  IDIGNORE = 5;
  {$EXTERNALSYM IDIGNORE}
  IDYES = 6;
  {$EXTERNALSYM IDYES}
  IDNO = 7;
  {$EXTERNALSYM IDNO}

  SW_HIDE = 0;
  {$EXTERNALSYM SW_HIDE}
  SW_SHOWNORMAL = 1;
  {$EXTERNALSYM SW_SHOWNORMAL}
  SW_SHOWMINIMIZED = 2;
  {$EXTERNALSYM SW_SHOWMINIMIZED}
  SW_SHOWMAXIMIZED = 3;
  {$EXTERNALSYM SW_SHOWMAXIMIZED}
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

  SWP_NOSIZE = $0001;
  {$EXTERNALSYM SWP_NOSIZE}
  SWP_NOMOVE = $0002;
  {$EXTERNALSYM SWP_NOMOVE}
  SWP_NOZORDER = $0004;
  {$EXTERNALSYM SWP_NOZORDER}
  SWP_NOREDRAW = $0008;
  {$EXTERNALSYM SWP_NOREDRAW}
  SWP_NOACTIVATE = $0010;
  {$EXTERNALSYM SWP_NOACTIVATE}
  SWP_FRAMECHANGED = $0020;
  {$EXTERNALSYM SWP_FRAMECHANGED}
  SWP_SHOWWINDOW = $0040;
  {$EXTERNALSYM SWP_SHOWWINDOW}
  SWP_HIDEWINDOW = $0080;
  {$EXTERNALSYM SWP_HIDEWINDOW}
  SWP_NOCOPYBITS = $0100;
  {$EXTERNALSYM SWP_NOCOPYBITS}
  SWP_NOOWNERZORDER = $0200;
  {$EXTERNALSYM SWP_NOOWNERZORDER}
  SWP_NOSENDCHANGING = $0400;
  {$EXTERNALSYM SWP_NOSENDCHANGING}

  HWND_TOP = HWND(0);
  {$EXTERNALSYM HWND_TOP}
  HWND_BOTTOM = HWND(1);
  {$EXTERNALSYM HWND_BOTTOM}
  HWND_TOPMOST = HWND(-1);
  {$EXTERNALSYM HWND_TOPMOST}
  HWND_NOTOPMOST = HWND(-2);
  {$EXTERNALSYM HWND_NOTOPMOST}

  GWL_WNDPROC = -4;
  {$EXTERNALSYM GWL_WNDPROC}
  GWL_HINSTANCE = -6;
  {$EXTERNALSYM GWL_HINSTANCE}
  GWL_HWNDPARENT = -8;
  {$EXTERNALSYM GWL_HWNDPARENT}
  GWL_ID = -12;
  {$EXTERNALSYM GWL_ID}
  GWL_STYLE = -16;
  {$EXTERNALSYM GWL_STYLE}
  GWL_EXSTYLE = -20;
  {$EXTERNALSYM GWL_EXSTYLE}
  GWL_USERDATA = -21;
  {$EXTERNALSYM GWL_USERDATA}

  GWLP_WNDPROC = -4;
  {$EXTERNALSYM GWLP_WNDPROC}
  GWLP_HINSTANCE = -6;
  {$EXTERNALSYM GWLP_HINSTANCE}
  GWLP_HWNDPARENT = -8;
  {$EXTERNALSYM GWLP_HWNDPARENT}
  GWLP_ID = -12;
  {$EXTERNALSYM GWLP_ID}
  GWLP_USERDATA = -21;
  {$EXTERNALSYM GWLP_USERDATA}

  WM_NULL = $0000;
  {$EXTERNALSYM WM_NULL}
  WM_CREATE = $0001;
  {$EXTERNALSYM WM_CREATE}
  WM_DESTROY = $0002;
  {$EXTERNALSYM WM_DESTROY}
  WM_MOVE = $0003;
  {$EXTERNALSYM WM_MOVE}
  WM_SIZE = $0005;
  {$EXTERNALSYM WM_SIZE}
  WM_SETFOCUS = $0007;
  {$EXTERNALSYM WM_SETFOCUS}
  WM_KILLFOCUS = $0008;
  {$EXTERNALSYM WM_KILLFOCUS}
  WM_ENABLE = $000A;
  {$EXTERNALSYM WM_ENABLE}
  WM_SETREDRAW = $000B;
  {$EXTERNALSYM WM_SETREDRAW}
  WM_SETTEXT = $000C;
  {$EXTERNALSYM WM_SETTEXT}
  WM_GETTEXT = $000D;
  {$EXTERNALSYM WM_GETTEXT}
  WM_GETTEXTLENGTH = $000E;
  {$EXTERNALSYM WM_GETTEXTLENGTH}
  WM_PAINT = $000F;
  {$EXTERNALSYM WM_PAINT}
  WM_CLOSE = $0010;
  {$EXTERNALSYM WM_CLOSE}
  WM_QUIT = $0012;
  {$EXTERNALSYM WM_QUIT}
  WM_ERASEBKGND = $0014;
  {$EXTERNALSYM WM_ERASEBKGND}
  WM_SHOWWINDOW = $0018;
  {$EXTERNALSYM WM_SHOWWINDOW}
  WM_SETCURSOR = $0020;
  {$EXTERNALSYM WM_SETCURSOR}
  WM_GETMINMAXINFO = $0024;
  {$EXTERNALSYM WM_GETMINMAXINFO}
  WM_COMMAND = $0111;
  {$EXTERNALSYM WM_COMMAND}
  WM_TIMER = $0113;
  {$EXTERNALSYM WM_TIMER}
  WM_HSCROLL = $0114;
  {$EXTERNALSYM WM_HSCROLL}
  WM_VSCROLL = $0115;
  {$EXTERNALSYM WM_VSCROLL}
  WM_MOUSEMOVE = $0200;
  {$EXTERNALSYM WM_MOUSEMOVE}
  WM_LBUTTONDOWN = $0201;
  {$EXTERNALSYM WM_LBUTTONDOWN}
  WM_LBUTTONUP = $0202;
  {$EXTERNALSYM WM_LBUTTONUP}
  WM_RBUTTONDOWN = $0204;
  {$EXTERNALSYM WM_RBUTTONDOWN}
  WM_RBUTTONUP = $0205;
  {$EXTERNALSYM WM_RBUTTONUP}
  WM_MOUSEWHEEL = $020A;
  {$EXTERNALSYM WM_MOUSEWHEEL}
  WM_USER = $0400;
  {$EXTERNALSYM WM_USER}
  WM_APP = $8000;
  {$EXTERNALSYM WM_APP}

  PM_NOREMOVE = $0000;
  {$EXTERNALSYM PM_NOREMOVE}
  PM_REMOVE = $0001;
  {$EXTERNALSYM PM_REMOVE}
  PM_NOYIELD = $0002;
  {$EXTERNALSYM PM_NOYIELD}

  KEY_QUERY_VALUE = $0001;
  {$EXTERNALSYM KEY_QUERY_VALUE}
  KEY_SET_VALUE = $0002;
  {$EXTERNALSYM KEY_SET_VALUE}
  KEY_CREATE_SUB_KEY = $0004;
  {$EXTERNALSYM KEY_CREATE_SUB_KEY}
  KEY_ENUMERATE_SUB_KEYS = $0008;
  {$EXTERNALSYM KEY_ENUMERATE_SUB_KEYS}
  KEY_NOTIFY = $0010;
  {$EXTERNALSYM KEY_NOTIFY}
  KEY_CREATE_LINK = $0020;
  {$EXTERNALSYM KEY_CREATE_LINK}
  KEY_WOW64_64KEY = $0100;
  {$EXTERNALSYM KEY_WOW64_64KEY}
  KEY_WOW64_32KEY = $0200;
  {$EXTERNALSYM KEY_WOW64_32KEY}
  KEY_READ = $20019;
  {$EXTERNALSYM KEY_READ}
  KEY_WRITE = $20006;
  {$EXTERNALSYM KEY_WRITE}
  KEY_ALL_ACCESS = $F003F;
  {$EXTERNALSYM KEY_ALL_ACCESS}

  REG_NONE = 0;
  {$EXTERNALSYM REG_NONE}
  REG_SZ = 1;
  {$EXTERNALSYM REG_SZ}
  REG_EXPAND_SZ = 2;
  {$EXTERNALSYM REG_EXPAND_SZ}
  REG_BINARY = 3;
  {$EXTERNALSYM REG_BINARY}
  REG_DWORD = 4;
  {$EXTERNALSYM REG_DWORD}
  REG_MULTI_SZ = 7;
  {$EXTERNALSYM REG_MULTI_SZ}
  REG_QWORD = 11;
  {$EXTERNALSYM REG_QWORD}

  HKEY_CLASSES_ROOT = HKEY($80000000);
  {$EXTERNALSYM HKEY_CLASSES_ROOT}
  HKEY_CURRENT_USER = HKEY($80000001);
  {$EXTERNALSYM HKEY_CURRENT_USER}
  HKEY_LOCAL_MACHINE = HKEY($80000002);
  {$EXTERNALSYM HKEY_LOCAL_MACHINE}
  HKEY_USERS = HKEY($80000003);
  {$EXTERNALSYM HKEY_USERS}
  HKEY_PERFORMANCE_DATA = HKEY($80000004);
  {$EXTERNALSYM HKEY_PERFORMANCE_DATA}
  HKEY_CURRENT_CONFIG = HKEY($80000005);
  {$EXTERNALSYM HKEY_CURRENT_CONFIG}

{ Error handling and timing }
{ EXTERNALSYM also suppresses the paired Pascal stub body in C++ output. }

function GetLastError: DWORD; stdcall;
{$EXTERNALSYM GetLastError}
function CharLower(lpsz: LPWSTR): LPWSTR; stdcall;
{$EXTERNALSYM CharLower}
function CharLowerW(lpsz: LPWSTR): LPWSTR; stdcall;
{$EXTERNALSYM CharLowerW}
function CharUpper(lpsz: LPWSTR): LPWSTR; stdcall;
{$EXTERNALSYM CharUpper}
function CharUpperW(lpsz: LPWSTR): LPWSTR; stdcall;
{$EXTERNALSYM CharUpperW}
procedure SetLastError(dwErrCode: DWORD); stdcall;
{$EXTERNALSYM SetLastError}
function GetTickCount: DWORD; stdcall;
{$EXTERNALSYM GetTickCount}
procedure Sleep(dwMilliseconds: DWORD); stdcall;
{$EXTERNALSYM Sleep}
function QueryPerformanceCounter(var lpPerformanceCount: Int64): BOOL; stdcall;
{$EXTERNALSYM QueryPerformanceCounter}
function QueryPerformanceFrequency(var lpFrequency: Int64): BOOL; stdcall;
{$EXTERNALSYM QueryPerformanceFrequency}

function FormatMessage(dwFlags: DWORD; lpSource: Pointer; dwMessageId: DWORD;
  dwLanguageId: DWORD; lpBuffer: PChar; nSize: DWORD;
  Arguments: Pointer): DWORD; stdcall;
{$EXTERNALSYM FormatMessage}

{ Process, thread and module functions }

function GetCurrentProcess: THandle; stdcall;
{$EXTERNALSYM GetCurrentProcess}
function GetCurrentProcessId: DWORD; stdcall;
{$EXTERNALSYM GetCurrentProcessId}
function GetCurrentThread: THandle; stdcall;
{$EXTERNALSYM GetCurrentThread}
function GetCurrentThreadId: DWORD; stdcall;
{$EXTERNALSYM GetCurrentThreadId}

function LoadLibrary(lpLibFileName: PChar): HMODULE; stdcall;
{$EXTERNALSYM LoadLibrary}
function LoadLibraryA(lpLibFileName: PAnsiChar): HMODULE; stdcall;
{$EXTERNALSYM LoadLibraryA}
function LoadLibraryW(lpLibFileName: PWideChar): HMODULE; stdcall;
{$EXTERNALSYM LoadLibraryW}
function FreeLibrary(hLibModule: HMODULE): BOOL; stdcall;
{$EXTERNALSYM FreeLibrary}
function GetProcAddress(hModule: HMODULE; lpProcName: PAnsiChar): FARPROC; stdcall;
{$EXTERNALSYM GetProcAddress}
function GetModuleHandle(lpModuleName: PChar): HMODULE; stdcall;
{$EXTERNALSYM GetModuleHandle}
function GetModuleHandleA(lpModuleName: PAnsiChar): HMODULE; stdcall;
{$EXTERNALSYM GetModuleHandleA}
function GetModuleHandleW(lpModuleName: PWideChar): HMODULE; stdcall;
{$EXTERNALSYM GetModuleHandleW}
function GetModuleFileName(hModule: HMODULE; lpFilename: PChar;
  nSize: DWORD): DWORD; stdcall;
{$EXTERNALSYM GetModuleFileName}

function CreateProcess(lpApplicationName: PChar; lpCommandLine: PChar;
  lpProcessAttributes: PSecurityAttributes;
  lpThreadAttributes: PSecurityAttributes; bInheritHandles: BOOL;
  dwCreationFlags: DWORD; lpEnvironment: Pointer;
  lpCurrentDirectory: PChar; const lpStartupInfo: TStartupInfo;
  var lpProcessInformation: TProcessInformation): BOOL; stdcall;
{$EXTERNALSYM CreateProcess}

function TerminateProcess(hProcess: THandle; uExitCode: UINT): BOOL; stdcall;
{$EXTERNALSYM TerminateProcess}
function GetExitCodeProcess(hProcess: THandle; var lpExitCode: DWORD): BOOL; stdcall;
{$EXTERNALSYM GetExitCodeProcess}
function CloseHandle(hObject: THandle): BOOL; stdcall;
{$EXTERNALSYM CloseHandle}

{ Synchronization }

function CreateEvent(lpEventAttributes: PSecurityAttributes;
  bManualReset, bInitialState: BOOL; lpName: PChar): THandle; stdcall;
{$EXTERNALSYM CreateEvent}
function OpenEvent(dwDesiredAccess: DWORD; bInheritHandle: BOOL;
  lpName: PChar): THandle; stdcall;
{$EXTERNALSYM OpenEvent}
function SetEvent(hEvent: THandle): BOOL; stdcall;
{$EXTERNALSYM SetEvent}
function ResetEvent(hEvent: THandle): BOOL; stdcall;
{$EXTERNALSYM ResetEvent}

function CreateMutex(lpMutexAttributes: PSecurityAttributes;
  bInitialOwner: BOOL; lpName: PChar): THandle; stdcall;
{$EXTERNALSYM CreateMutex}
function ReleaseMutex(hMutex: THandle): BOOL; stdcall;
{$EXTERNALSYM ReleaseMutex}

function CreateSemaphore(lpSemaphoreAttributes: PSecurityAttributes;
  lInitialCount, lMaximumCount: LONG; lpName: PChar): THandle; stdcall;
{$EXTERNALSYM CreateSemaphore}
function ReleaseSemaphore(hSemaphore: THandle; lReleaseCount: LONG;
  lpPreviousCount: PLONG): BOOL; stdcall;
{$EXTERNALSYM ReleaseSemaphore}

function WaitForSingleObject(hHandle: THandle; dwMilliseconds: DWORD): DWORD; stdcall;
{$EXTERNALSYM WaitForSingleObject}
function WaitForMultipleObjects(nCount: DWORD; lpHandles: PHANDLE;
  bWaitAll: BOOL; dwMilliseconds: DWORD): DWORD; stdcall;
{$EXTERNALSYM WaitForMultipleObjects}

function InterlockedIncrement(var Addend: LONG): LONG; stdcall;
{$EXTERNALSYM InterlockedIncrement}
function InterlockedDecrement(var Addend: LONG): LONG; stdcall;
{$EXTERNALSYM InterlockedDecrement}
function InterlockedExchange(var Target: LONG; Value: LONG): LONG; stdcall;
{$EXTERNALSYM InterlockedExchange}
function InterlockedCompareExchange(var Destination: LONG;
  Exchange, Comparand: LONG): LONG; stdcall;
{$EXTERNALSYM InterlockedCompareExchange}

{ File system }

function CreateFile(lpFileName: PChar; dwDesiredAccess, dwShareMode: DWORD;
  lpSecurityAttributes: PSecurityAttributes; dwCreationDisposition,
  dwFlagsAndAttributes: DWORD; hTemplateFile: THandle): THandle; stdcall;
{$EXTERNALSYM CreateFile}

function ReadFile(hFile: THandle; var Buffer; nNumberOfBytesToRead: DWORD;
  var lpNumberOfBytesRead: DWORD; lpOverlapped: POverlapped): BOOL; stdcall;
{$EXTERNALSYM ReadFile}
function WriteFile(hFile: THandle; const Buffer; nNumberOfBytesToWrite: DWORD;
  var lpNumberOfBytesWritten: DWORD; lpOverlapped: POverlapped): BOOL; stdcall;
{$EXTERNALSYM WriteFile}

function SetFilePointer(hFile: THandle; lDistanceToMove: LONG;
  lpDistanceToMoveHigh: PLONG; dwMoveMethod: DWORD): DWORD; stdcall;
{$EXTERNALSYM SetFilePointer}
function SetEndOfFile(hFile: THandle): BOOL; stdcall;
{$EXTERNALSYM SetEndOfFile}
function FlushFileBuffers(hFile: THandle): BOOL; stdcall;
{$EXTERNALSYM FlushFileBuffers}
function GetFileSize(hFile: THandle; lpFileSizeHigh: PDWORD): DWORD; stdcall;
{$EXTERNALSYM GetFileSize}

function DeleteFile(lpFileName: PChar): BOOL; stdcall;
{$EXTERNALSYM DeleteFile}
function MoveFile(lpExistingFileName, lpNewFileName: PChar): BOOL; stdcall;
{$EXTERNALSYM MoveFile}
function CopyFile(lpExistingFileName, lpNewFileName: PChar;
  bFailIfExists: BOOL): BOOL; stdcall;
{$EXTERNALSYM CopyFile}
function GetFileAttributes(lpFileName: PChar): DWORD; stdcall;
{$EXTERNALSYM GetFileAttributes}
function SetFileAttributes(lpFileName: PChar; dwFileAttributes: DWORD): BOOL; stdcall;
{$EXTERNALSYM SetFileAttributes}

function CreateDirectory(lpPathName: PChar;
  lpSecurityAttributes: PSecurityAttributes): BOOL; stdcall;
{$EXTERNALSYM CreateDirectory}
function RemoveDirectory(lpPathName: PChar): BOOL; stdcall;
{$EXTERNALSYM RemoveDirectory}
function GetCurrentDirectory(nBufferLength: DWORD; lpBuffer: PChar): DWORD; stdcall;
{$EXTERNALSYM GetCurrentDirectory}
function SetCurrentDirectory(lpPathName: PChar): BOOL; stdcall;
{$EXTERNALSYM SetCurrentDirectory}
function GetTempPath(nBufferLength: DWORD; lpBuffer: PChar): DWORD; stdcall;
{$EXTERNALSYM GetTempPath}
function GetTempFileName(lpPathName, lpPrefixString: PChar;
  uUnique: UINT; lpTempFileName: PChar): UINT; stdcall;
{$EXTERNALSYM GetTempFileName}

function FindFirstFile(lpFileName: PChar;
  var lpFindFileData: TWin32FindData): THandle; stdcall;
{$EXTERNALSYM FindFirstFile}
function FindNextFile(hFindFile: THandle;
  var lpFindFileData: TWin32FindData): BOOL; stdcall;
{$EXTERNALSYM FindNextFile}
function FindClose(hFindFile: THandle): BOOL; stdcall;
{$EXTERNALSYM FindClose}

{ Date and time }

procedure GetSystemTime(var lpSystemTime: TSystemTime); stdcall;
{$EXTERNALSYM GetSystemTime}
procedure GetLocalTime(var lpSystemTime: TSystemTime); stdcall;
{$EXTERNALSYM GetLocalTime}
function SystemTimeToFileTime(const lpSystemTime: TSystemTime;
  var lpFileTime: TFileTime): BOOL; stdcall;
{$EXTERNALSYM SystemTimeToFileTime}
function FileTimeToSystemTime(const lpFileTime: TFileTime;
  var lpSystemTime: TSystemTime): BOOL; stdcall;
{$EXTERNALSYM FileTimeToSystemTime}
function LocalFileTimeToFileTime(const lpLocalFileTime: TFileTime;
  var lpFileTime: TFileTime): BOOL; stdcall;
{$EXTERNALSYM LocalFileTimeToFileTime}
function FileTimeToLocalFileTime(const lpFileTime: TFileTime;
  var lpLocalFileTime: TFileTime): BOOL; stdcall;


{ Windows and messages }

function MessageBox(hWnd: HWND; lpText, lpCaption: PChar;
  uType: UINT): Integer; stdcall;
{$EXTERNALSYM MessageBox}
function MessageBoxA(hWnd: HWND; lpText, lpCaption: PAnsiChar;
  uType: UINT): Integer; stdcall;
{$EXTERNALSYM MessageBoxA}
function MessageBoxW(hWnd: HWND; lpText, lpCaption: PWideChar;
  uType: UINT): Integer; stdcall;
{$EXTERNALSYM MessageBoxW}

function FindWindow(lpClassName, lpWindowName: PChar): HWND; stdcall;
{$EXTERNALSYM FindWindow}
function GetDesktopWindow: HWND; stdcall;
{$EXTERNALSYM GetDesktopWindow}
function GetForegroundWindow: HWND; stdcall;
{$EXTERNALSYM GetForegroundWindow}
function SetForegroundWindow(hWnd: HWND): BOOL; stdcall;
{$EXTERNALSYM SetForegroundWindow}
function GetActiveWindow: HWND; stdcall;
{$EXTERNALSYM GetActiveWindow}
function GetFocus: HWND; stdcall;
{$EXTERNALSYM GetFocus}
function SetFocus(hWnd: HWND): HWND; stdcall;
{$EXTERNALSYM SetFocus}
function IsWindow(hWnd: HWND): BOOL; stdcall;
{$EXTERNALSYM IsWindow}
function IsWindowVisible(hWnd: HWND): BOOL; stdcall;
{$EXTERNALSYM IsWindowVisible}
function IsWindowEnabled(hWnd: HWND): BOOL; stdcall;
{$EXTERNALSYM IsWindowEnabled}
function ShowWindow(hWnd: HWND; nCmdShow: Integer): BOOL; stdcall;
{$EXTERNALSYM ShowWindow}
function EnableWindow(hWnd: HWND; bEnable: BOOL): BOOL; stdcall;
{$EXTERNALSYM EnableWindow}
function DestroyWindow(hWnd: HWND): BOOL; stdcall;
{$EXTERNALSYM DestroyWindow}

function GetWindowRect(hWnd: HWND; var lpRect: TRect): BOOL; stdcall;
{$EXTERNALSYM GetWindowRect}
function GetClientRect(hWnd: HWND; var lpRect: TRect): BOOL; stdcall;
{$EXTERNALSYM GetClientRect}
function ClientToScreen(hWnd: HWND; var lpPoint: TPoint): BOOL; stdcall;
{$EXTERNALSYM ClientToScreen}
function ScreenToClient(hWnd: HWND; var lpPoint: TPoint): BOOL; stdcall;
{$EXTERNALSYM ScreenToClient}
function MoveWindow(hWnd: HWND; X, Y, nWidth, nHeight: Integer;
  bRepaint: BOOL): BOOL; stdcall;
{$EXTERNALSYM MoveWindow}
function SetWindowPos(hWnd, hWndInsertAfter: HWND; X, Y, cx, cy: Integer;
  uFlags: UINT): BOOL; stdcall;
{$EXTERNALSYM SetWindowPos}

function GetWindowText(hWnd: HWND; lpString: PChar; nMaxCount: Integer): Integer; stdcall;
{$EXTERNALSYM GetWindowText}
function GetWindowTextLength(hWnd: HWND): Integer; stdcall;
{$EXTERNALSYM GetWindowTextLength}
function SetWindowText(hWnd: HWND; lpString: PChar): BOOL; stdcall;
{$EXTERNALSYM SetWindowText}

function SendMessage(hWnd: HWND; Msg: UINT; wParam: WPARAM;
  lParam: LPARAM): LRESULT; stdcall;
{$EXTERNALSYM SendMessage}
function PostMessage(hWnd: HWND; Msg: UINT; wParam: WPARAM;
  lParam: LPARAM): BOOL; stdcall;
{$EXTERNALSYM PostMessage}
function DefWindowProc(hWnd: HWND; Msg: UINT; wParam: WPARAM;
  lParam: LPARAM): LRESULT; stdcall;
{$EXTERNALSYM DefWindowProc}
procedure PostQuitMessage(nExitCode: Integer); stdcall;
{$EXTERNALSYM PostQuitMessage}

function PeekMessage(var lpMsg: TMsg; hWnd: HWND; wMsgFilterMin,
  wMsgFilterMax, wRemoveMsg: UINT): BOOL; stdcall;
{$EXTERNALSYM PeekMessage}
function GetMessage(var lpMsg: TMsg; hWnd: HWND; wMsgFilterMin,
  wMsgFilterMax: UINT): BOOL; stdcall;
{$EXTERNALSYM GetMessage}
function TranslateMessage(const lpMsg: TMsg): BOOL; stdcall;
{$EXTERNALSYM TranslateMessage}
function DispatchMessage(const lpMsg: TMsg): LRESULT; stdcall;
{$EXTERNALSYM DispatchMessage}
function RegisterWindowMessage(lpString: PChar): UINT; stdcall;
{$EXTERNALSYM RegisterWindowMessage}

function GetWindowLong(hWnd: HWND; nIndex: Integer): LONG; stdcall;
{$EXTERNALSYM GetWindowLong}
function SetWindowLong(hWnd: HWND; nIndex: Integer; dwNewLong: LONG): LONG; stdcall;
{$EXTERNALSYM SetWindowLong}
function GetWindowLongPtr(hWnd: HWND; nIndex: Integer): LONG_PTR; stdcall;
{$EXTERNALSYM GetWindowLongPtr}
function SetWindowLongPtr(hWnd: HWND; nIndex: Integer;
  dwNewLong: LONG_PTR): LONG_PTR; stdcall;
{$EXTERNALSYM SetWindowLongPtr}

function RegisterClass(const lpWndClass: TWndClass): ATOM; stdcall;
{$EXTERNALSYM RegisterClass}
function RegisterClassEx(const lpWndClass: TWndClassEx): ATOM; stdcall;
{$EXTERNALSYM RegisterClassEx}
function UnregisterClass(lpClassName: PChar; hInstance: HINST): BOOL; stdcall;
{$EXTERNALSYM UnregisterClass}

function CreateWindowEx(dwExStyle: DWORD; lpClassName, lpWindowName: PChar;
  dwStyle: DWORD; X, Y, nWidth, nHeight: Integer; hWndParent: HWND;
  hMenu: HMENU; hInstance: HINST; lpParam: Pointer): HWND; stdcall;
{$EXTERNALSYM CreateWindowEx}

function InvalidateRect(hWnd: HWND; lpRect: PRect; bErase: BOOL): BOOL; stdcall;
{$EXTERNALSYM InvalidateRect}
function UpdateWindow(hWnd: HWND): BOOL; stdcall;
{$EXTERNALSYM UpdateWindow}

function SetCursor(hCursor: HCURSOR): HCURSOR; stdcall;
{$EXTERNALSYM SetCursor}
function GetCursor: HCURSOR; stdcall;
{$EXTERNALSYM GetCursor}
function GetDC(hWnd: HWND): HDC; stdcall;
{$EXTERNALSYM GetDC}
function ReleaseDC(hWnd: HWND; hDC: HDC): Integer; stdcall;
{$EXTERNALSYM ReleaseDC}

{ Registry }

function RegOpenKeyEx(hKey: HKEY; lpSubKey: PChar; ulOptions: DWORD;
  samDesired: DWORD; var phkResult: HKEY): LONG; stdcall;
{$EXTERNALSYM RegOpenKeyEx}
function RegCreateKeyEx(hKey: HKEY; lpSubKey: PChar; Reserved: DWORD;
  lpClass: PChar; dwOptions, samDesired: DWORD;
  lpSecurityAttributes: PSecurityAttributes; var phkResult: HKEY;
  lpdwDisposition: PDWORD): LONG; stdcall;
{$EXTERNALSYM RegCreateKeyEx}
function RegCloseKey(hKey: HKEY): LONG; stdcall;
{$EXTERNALSYM RegCloseKey}
function RegQueryValueEx(hKey: HKEY; lpValueName: PChar; lpReserved: PDWORD;
  lpType: PDWORD; lpData: PBYTE; lpcbData: PDWORD): LONG; stdcall;
{$EXTERNALSYM RegQueryValueEx}
function RegSetValueEx(hKey: HKEY; lpValueName: PChar; Reserved, dwType: DWORD;
  lpData: PBYTE; cbData: DWORD): LONG; stdcall;
{$EXTERNALSYM RegSetValueEx}
function RegDeleteValue(hKey: HKEY; lpValueName: PChar): LONG; stdcall;
{$EXTERNALSYM RegDeleteValue}
function RegDeleteKey(hKey: HKEY; lpSubKey: PChar): LONG; stdcall;
{$EXTERNALSYM RegDeleteKey}

{ Returns the key state, including the high-order pressed bit. }
function GetKeyState(nVirtKey: Integer): SmallInt; stdcall;
{$EXTERNALSYM GetKeyState}

function GetTimeZoneInformation(var Zone: TTimeZoneInformation): DWORD;
function GetFileVersionInfoSize(FileName: PWideChar; var Handle: DWORD): DWORD;
function GetFileVersionInfo(FileName: PWideChar; Handle, Size: DWORD; Data: Pointer): BOOL;
function VerQueryValue(Data: Pointer; SubBlock: PWideChar;
  var Value: Pointer; var Size: UINT): BOOL;
function CreateCompatibleDC(DC: HDC): HDC;
function DeleteDC(DC: HDC): BOOL;
function Polygon(DC: HDC; const Points; Count: Integer): BOOL;

implementation

function GetTimeZoneInformation(var Zone: TTimeZoneInformation): DWORD;
begin
  Result := 0;
end;

function GetFileVersionInfoSize(FileName: PWideChar; var Handle: DWORD): DWORD;
begin
  Result := 0;
end;

function GetFileVersionInfo(FileName: PWideChar; Handle, Size: DWORD; Data: Pointer): BOOL;
begin
  Result := False;
end;

function VerQueryValue(Data: Pointer; SubBlock: PWideChar;
  var Value: Pointer; var Size: UINT): BOOL;
begin
  Result := False;
end;

function CreateCompatibleDC(DC: HDC): HDC;
begin
  Result := 0;
end;

function DeleteDC(DC: HDC): BOOL;
begin
  Result := False;
end;

function Polygon(DC: HDC; const Points; Count: Integer): BOOL;
begin
  Result := False;
end;

function GetKeyState(nVirtKey: Integer): SmallInt;
begin
  Result := 0;
end;

function GetLastError: DWORD;
begin
end;

function CharLower(lpsz: LPWSTR): LPWSTR;
begin Result := lpsz end;
function CharLowerW(lpsz: LPWSTR): LPWSTR;
begin Result := lpsz end;
function CharUpper(lpsz: LPWSTR): LPWSTR;
begin Result := lpsz end;
function CharUpperW(lpsz: LPWSTR): LPWSTR;
begin Result := lpsz end;

procedure SetLastError(dwErrCode: DWORD);
begin
end;

function GetTickCount: DWORD;
begin
end;

procedure Sleep(dwMilliseconds: DWORD);
begin
end;

function QueryPerformanceCounter(var lpPerformanceCount: Int64): BOOL;
begin
end;

function QueryPerformanceFrequency(var lpFrequency: Int64): BOOL;
begin
end;

function FormatMessage(dwFlags: DWORD; lpSource: Pointer; dwMessageId: DWORD;
  dwLanguageId: DWORD; lpBuffer: PChar; nSize: DWORD;
  Arguments: Pointer): DWORD;
begin
end;

function GetCurrentProcess: THandle;
begin
end;

function GetCurrentProcessId: DWORD;
begin
end;

function GetCurrentThread: THandle;
begin
end;

function GetCurrentThreadId: DWORD;
begin
end;

function LoadLibrary(lpLibFileName: PChar): HMODULE;
begin
end;

function LoadLibraryA(lpLibFileName: PAnsiChar): HMODULE;
begin
end;

function LoadLibraryW(lpLibFileName: PWideChar): HMODULE;
begin
end;

function FreeLibrary(hLibModule: HMODULE): BOOL;
begin
end;

function GetProcAddress(hModule: HMODULE; lpProcName: PAnsiChar): FARPROC;
begin
end;

function GetModuleHandle(lpModuleName: PChar): HMODULE;
begin
end;

function GetModuleHandleA(lpModuleName: PAnsiChar): HMODULE;
begin
end;

function GetModuleHandleW(lpModuleName: PWideChar): HMODULE;
begin
end;

function GetModuleFileName(hModule: HMODULE; lpFilename: PChar;
  nSize: DWORD): DWORD;
begin
end;

function CreateProcess(lpApplicationName: PChar; lpCommandLine: PChar;
  lpProcessAttributes: PSecurityAttributes;
  lpThreadAttributes: PSecurityAttributes; bInheritHandles: BOOL;
  dwCreationFlags: DWORD; lpEnvironment: Pointer;
  lpCurrentDirectory: PChar; const lpStartupInfo: TStartupInfo;
  var lpProcessInformation: TProcessInformation): BOOL;
begin
end;

function TerminateProcess(hProcess: THandle; uExitCode: UINT): BOOL;
begin
end;

function GetExitCodeProcess(hProcess: THandle; var lpExitCode: DWORD): BOOL;
begin
end;

function CloseHandle(hObject: THandle): BOOL;
begin
end;

function CreateEvent(lpEventAttributes: PSecurityAttributes;
  bManualReset, bInitialState: BOOL; lpName: PChar): THandle;
begin
end;

function OpenEvent(dwDesiredAccess: DWORD; bInheritHandle: BOOL;
  lpName: PChar): THandle;
begin
end;

function SetEvent(hEvent: THandle): BOOL;
begin
end;

function ResetEvent(hEvent: THandle): BOOL;
begin
end;

function CreateMutex(lpMutexAttributes: PSecurityAttributes;
  bInitialOwner: BOOL; lpName: PChar): THandle;
begin
end;

function ReleaseMutex(hMutex: THandle): BOOL;
begin
end;

function CreateSemaphore(lpSemaphoreAttributes: PSecurityAttributes;
  lInitialCount, lMaximumCount: LONG; lpName: PChar): THandle;
begin
end;

function ReleaseSemaphore(hSemaphore: THandle; lReleaseCount: LONG;
  lpPreviousCount: PLONG): BOOL;
begin
end;

function WaitForSingleObject(hHandle: THandle; dwMilliseconds: DWORD): DWORD;
begin
end;

function WaitForMultipleObjects(nCount: DWORD; lpHandles: PHANDLE;
  bWaitAll: BOOL; dwMilliseconds: DWORD): DWORD;
begin
end;

function InterlockedIncrement(var Addend: LONG): LONG;
begin
end;

function InterlockedDecrement(var Addend: LONG): LONG;
begin
end;

function InterlockedExchange(var Target: LONG; Value: LONG): LONG;
begin
end;

function InterlockedCompareExchange(var Destination: LONG;
  Exchange, Comparand: LONG): LONG;
begin
end;

function CreateFile(lpFileName: PChar; dwDesiredAccess, dwShareMode: DWORD;
  lpSecurityAttributes: PSecurityAttributes; dwCreationDisposition,
  dwFlagsAndAttributes: DWORD; hTemplateFile: THandle): THandle;
begin
end;

function ReadFile(hFile: THandle; var Buffer; nNumberOfBytesToRead: DWORD;
  var lpNumberOfBytesRead: DWORD; lpOverlapped: POverlapped): BOOL;
begin
end;

function WriteFile(hFile: THandle; const Buffer; nNumberOfBytesToWrite: DWORD;
  var lpNumberOfBytesWritten: DWORD; lpOverlapped: POverlapped): BOOL;
begin
end;

function SetFilePointer(hFile: THandle; lDistanceToMove: LONG;
  lpDistanceToMoveHigh: PLONG; dwMoveMethod: DWORD): DWORD;
begin
end;

function SetEndOfFile(hFile: THandle): BOOL;
begin
end;

function FlushFileBuffers(hFile: THandle): BOOL;
begin
end;

function GetFileSize(hFile: THandle; lpFileSizeHigh: PDWORD): DWORD;
begin
end;

function DeleteFile(lpFileName: PChar): BOOL;
begin
end;

function MoveFile(lpExistingFileName, lpNewFileName: PChar): BOOL;
begin
end;

function CopyFile(lpExistingFileName, lpNewFileName: PChar;
  bFailIfExists: BOOL): BOOL;
begin
end;

function GetFileAttributes(lpFileName: PChar): DWORD;
begin
end;

function SetFileAttributes(lpFileName: PChar; dwFileAttributes: DWORD): BOOL;
begin
end;

function CreateDirectory(lpPathName: PChar;
  lpSecurityAttributes: PSecurityAttributes): BOOL;
begin
end;

function RemoveDirectory(lpPathName: PChar): BOOL;
begin
end;

function GetCurrentDirectory(nBufferLength: DWORD; lpBuffer: PChar): DWORD;
begin
end;

function SetCurrentDirectory(lpPathName: PChar): BOOL;
begin
end;

function GetTempPath(nBufferLength: DWORD; lpBuffer: PChar): DWORD;
begin
end;

function GetTempFileName(lpPathName, lpPrefixString: PChar;
  uUnique: UINT; lpTempFileName: PChar): UINT;
begin
end;

function FindFirstFile(lpFileName: PChar;
  var lpFindFileData: TWin32FindData): THandle;
begin
end;

function FindNextFile(hFindFile: THandle;
  var lpFindFileData: TWin32FindData): BOOL;
begin
end;

function FindClose(hFindFile: THandle): BOOL;
begin
end;

procedure GetSystemTime(var lpSystemTime: TSystemTime);
begin
end;

procedure GetLocalTime(var lpSystemTime: TSystemTime);
begin
end;

function SystemTimeToFileTime(const lpSystemTime: TSystemTime;
  var lpFileTime: TFileTime): BOOL;
begin
end;

function FileTimeToSystemTime(const lpFileTime: TFileTime;
  var lpSystemTime: TSystemTime): BOOL;
begin
end;

function LocalFileTimeToFileTime(const lpLocalFileTime: TFileTime;
  var lpFileTime: TFileTime): BOOL;
begin
end;

function FileTimeToLocalFileTime(const lpFileTime: TFileTime;
  var lpLocalFileTime: TFileTime): BOOL;
begin
end;

function MessageBox(hWnd: HWND; lpText, lpCaption: PChar;
  uType: UINT): Integer;
begin
end;

function MessageBoxA(hWnd: HWND; lpText, lpCaption: PAnsiChar;
  uType: UINT): Integer;
begin
end;

function MessageBoxW(hWnd: HWND; lpText, lpCaption: PWideChar;
  uType: UINT): Integer;
begin
end;

function FindWindow(lpClassName, lpWindowName: PChar): HWND;
begin
end;

function GetDesktopWindow: HWND;
begin
end;

function GetForegroundWindow: HWND;
begin
end;

function SetForegroundWindow(hWnd: HWND): BOOL;
begin
end;

function GetActiveWindow: HWND;
begin
end;

function GetFocus: HWND;
begin
end;

function SetFocus(hWnd: HWND): HWND;
begin
end;

function IsWindow(hWnd: HWND): BOOL;
begin
end;

function IsWindowVisible(hWnd: HWND): BOOL;
begin
end;

function IsWindowEnabled(hWnd: HWND): BOOL;
begin
end;

function ShowWindow(hWnd: HWND; nCmdShow: Integer): BOOL;
begin
end;

function EnableWindow(hWnd: HWND; bEnable: BOOL): BOOL;
begin
end;

function DestroyWindow(hWnd: HWND): BOOL;
begin
end;

function GetWindowRect(hWnd: HWND; var lpRect: TRect): BOOL;
begin
end;

function GetClientRect(hWnd: HWND; var lpRect: TRect): BOOL;
begin
end;

function ClientToScreen(hWnd: HWND; var lpPoint: TPoint): BOOL;
begin
end;

function ScreenToClient(hWnd: HWND; var lpPoint: TPoint): BOOL;
begin
end;

function MoveWindow(hWnd: HWND; X, Y, nWidth, nHeight: Integer;
  bRepaint: BOOL): BOOL;
begin
end;

function SetWindowPos(hWnd, hWndInsertAfter: HWND; X, Y, cx, cy: Integer;
  uFlags: UINT): BOOL;
begin
end;

function GetWindowText(hWnd: HWND; lpString: PChar; nMaxCount: Integer): Integer;
begin
end;

function GetWindowTextLength(hWnd: HWND): Integer;
begin
end;

function SetWindowText(hWnd: HWND; lpString: PChar): BOOL;
begin
end;

function SendMessage(hWnd: HWND; Msg: UINT; wParam: WPARAM;
  lParam: LPARAM): LRESULT;
begin
end;

function PostMessage(hWnd: HWND; Msg: UINT; wParam: WPARAM;
  lParam: LPARAM): BOOL;
begin
end;

function DefWindowProc(hWnd: HWND; Msg: UINT; wParam: WPARAM;
  lParam: LPARAM): LRESULT;
begin
end;

procedure PostQuitMessage(nExitCode: Integer);
begin
end;

function PeekMessage(var lpMsg: TMsg; hWnd: HWND; wMsgFilterMin,
  wMsgFilterMax, wRemoveMsg: UINT): BOOL;
begin
end;

function GetMessage(var lpMsg: TMsg; hWnd: HWND; wMsgFilterMin,
  wMsgFilterMax: UINT): BOOL;
begin
end;

function TranslateMessage(const lpMsg: TMsg): BOOL;
begin
end;

function DispatchMessage(const lpMsg: TMsg): LRESULT;
begin
end;

function RegisterWindowMessage(lpString: PChar): UINT;
begin
end;

function GetWindowLong(hWnd: HWND; nIndex: Integer): LONG;
begin
end;

function SetWindowLong(hWnd: HWND; nIndex: Integer; dwNewLong: LONG): LONG;
begin
end;

function GetWindowLongPtr(hWnd: HWND; nIndex: Integer): LONG_PTR;
begin
end;

function SetWindowLongPtr(hWnd: HWND; nIndex: Integer;
  dwNewLong: LONG_PTR): LONG_PTR;
begin
end;

function RegisterClass(const lpWndClass: TWndClass): ATOM;
begin
end;

function RegisterClassEx(const lpWndClass: TWndClassEx): ATOM;
begin
end;

function UnregisterClass(lpClassName: PChar; hInstance: HINST): BOOL;
begin
end;

function CreateWindowEx(dwExStyle: DWORD; lpClassName, lpWindowName: PChar;
  dwStyle: DWORD; X, Y, nWidth, nHeight: Integer; hWndParent: HWND;
  hMenu: HMENU; hInstance: HINST; lpParam: Pointer): HWND;
begin
end;

function InvalidateRect(hWnd: HWND; lpRect: PRect; bErase: BOOL): BOOL;
begin
end;

function UpdateWindow(hWnd: HWND): BOOL;
begin
end;

function SetCursor(hCursor: HCURSOR): HCURSOR;
begin Result := 0; end;

function GetCursor: HCURSOR;
begin Result := 0; end;

function GetDC(hWnd: HWND): HDC;
begin
end;

function ReleaseDC(hWnd: HWND; hDC: HDC): Integer;
begin
end;

function RegOpenKeyEx(hKey: HKEY; lpSubKey: PChar; ulOptions: DWORD;
  samDesired: DWORD; var phkResult: HKEY): LONG;
begin
end;

function RegCreateKeyEx(hKey: HKEY; lpSubKey: PChar; Reserved: DWORD;
  lpClass: PChar; dwOptions, samDesired: DWORD;
  lpSecurityAttributes: PSecurityAttributes; var phkResult: HKEY;
  lpdwDisposition: PDWORD): LONG;
begin
end;

function RegCloseKey(hKey: HKEY): LONG;
begin
end;

function RegQueryValueEx(hKey: HKEY; lpValueName: PChar; lpReserved: PDWORD;
  lpType: PDWORD; lpData: PBYTE; lpcbData: PDWORD): LONG;
begin
end;

function RegSetValueEx(hKey: HKEY; lpValueName: PChar; Reserved, dwType: DWORD;
  lpData: PBYTE; cbData: DWORD): LONG;
begin
end;

function RegDeleteValue(hKey: HKEY; lpValueName: PChar): LONG;
begin
end;

function RegDeleteKey(hKey: HKEY; lpSubKey: PChar): LONG;
begin
end;

end.
