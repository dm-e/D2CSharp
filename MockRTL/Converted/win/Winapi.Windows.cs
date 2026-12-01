using System;
using static System.SystemInterface;
using static Winapi.Windows.WindowsImplementation;
using static Winapi.Windows.WindowsInterface;

namespace Winapi
{

namespace Windows
{

/*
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
*/

/*
  Unit-specific notes:

  Mocking declarations for Delphi Winapi.Windows.
  Target compatibility: RAD Studio XE3.

  This file intentionally contains declarations and empty implementations
  only. It is not a replacement for the Windows API and is intended as input
  for source code translation and type resolution.
*/


public class WindowsInterface
{

	public struct TPoint
	{
		public int X;
		public int Y;
		public static TPoint CreateRecord(){return new TPoint();}
	}	

	public struct TSize
	{
		public int cx;
		public int cy;
		public static TSize CreateRecord(){return new TSize();}
	}	

	public struct TRect
	{
		public int Left;
		public int Top;
		public int Right;
		public int Bottom;
		public static TRect CreateRecord(){return new TRect();}
	}	

  /* Notification header used by Winapi.Messages.TWMNotify. */

	public struct TNMHdr
	{
		public ulong hwndFrom;
		public ulong idFrom;
		public uint code;
		public static TNMHdr CreateRecord(){return new TNMHdr();}
	}	

	public struct TPointL
	{
		public int x;
		public int y;
		public static TPointL CreateRecord(){return new TPointL();}
	}	

	public struct TVSFixedFileInfo
	{
		public uint dwSignature;
		public uint dwStrucVersion;
		public uint dwFileVersionMS;
		public uint dwFileVersionLS;
		public uint dwProductVersionMS;
		public uint dwProductVersionLS;
		public uint dwFileFlagsMask;
		public uint dwFileFlags;
		public uint dwFileOS;
		public uint dwFileType;
		public uint dwFileSubtype;
		public uint dwFileDateMS;
		public uint dwFileDateLS;
		public static TVSFixedFileInfo CreateRecord(){return new TVSFixedFileInfo();}
	}	

	public struct TFileTime
	{
		public uint dwLowDateTime;
		public uint dwHighDateTime;
		public static TFileTime CreateRecord(){return new TFileTime();}
	}	

	public struct TSystemTime
	{
		public ushort wYear;
		public ushort wMonth;
		public ushort wDayOfWeek;
		public ushort wDay;
		public ushort wHour;
		public ushort wMinute;
		public ushort wSecond;
		public ushort wMilliseconds;
		public static TSystemTime CreateRecord(){return new TSystemTime();}
	}	

	public struct TTimeZoneInformation
	{
		public int Bias;
		public char[] StandardName;
		public TSystemTime StandardDate;
		public int StandardBias;
		public char[] DaylightName;
		public TSystemTime DaylightDate;
		public int DaylightBias;
		public static TTimeZoneInformation D2CCloneValue(TTimeZoneInformation value)
		{
			value.DaylightName = DelphiStaticArrayInfo.Create<char>(new int[] { 0 }, new int[] { 32 }).Clone(value.DaylightName);
			value.StandardName = DelphiStaticArrayInfo.Create<char>(new int[] { 0 }, new int[] { 32 }).Clone(value.StandardName);
			return value;
		}
		public void CreateRecordMembers()
		{
			StandardName = new char[32/*# range 0..31*/];
			StandardDate = TSystemTime.CreateRecord();
			DaylightName = new char[32/*# range 0..31*/];
			DaylightDate = TSystemTime.CreateRecord();
		}
		public static TTimeZoneInformation CreateRecord()
		{
			TTimeZoneInformation tmp = new TTimeZoneInformation();
			tmp.CreateRecordMembers();
			return tmp;
		}
	}	

	public struct TSecurityAttributes
	{
		public uint nLength;
		public Pointer lpSecurityDescriptor;
		public int bInheritHandle;
		public static TSecurityAttributes CreateRecord(){return new TSecurityAttributes();}
	}	

	public struct TOverlapped
	{
		public ulong Internal;
		public ulong InternalHigh;
		public uint Offset;
		public uint OffsetHigh;
		public ulong hEvent;
		public static TOverlapped CreateRecord(){return new TOverlapped();}
	}	

	public struct TMsg
	{
		public ulong hwnd;
		public uint message;
		public ulong wParam;
		public long lParam;
		public uint time;
		public TPoint pt;
		public void CreateRecordMembers()
		{
			pt = TPoint.CreateRecord();
		}
		public static TMsg CreateRecord()
		{
			TMsg tmp = new TMsg();
			tmp.CreateRecordMembers();
			return tmp;
		}
	}	

	public struct TWndClass
	{
		public uint style;
		public TFNWndProc lpfnWndProc;
		public int cbClsExtra;
		public int cbWndExtra;
		public ulong hInstance;
		public ulong hIcon;
		public ulong hCursor;
		public ulong hbrBackground;
		public PChar lpszMenuName;
		public PChar lpszClassName;
		public static TWndClass CreateRecord(){return new TWndClass();}
	}	

	public struct TWndClassEx
	{
		public uint cbSize;
		public uint style;
		public TFNWndProc lpfnWndProc;
		public int cbClsExtra;
		public int cbWndExtra;
		public ulong hInstance;
		public ulong hIcon;
		public ulong hCursor;
		public ulong hbrBackground;
		public PChar lpszMenuName;
		public PChar lpszClassName;
		public ulong hIconSm;
		public static TWndClassEx CreateRecord(){return new TWndClassEx();}
	}	

	public struct TStartupInfo
	{
		public uint cb;
		public PChar lpReserved;
		public PChar lpDesktop;
		public PChar lpTitle;
		public uint dwX;
		public uint dwY;
		public uint dwXSize;
		public uint dwYSize;
		public uint dwXCountChars;
		public uint dwYCountChars;
		public uint dwFillAttribute;
		public uint dwFlags;
		public ushort wShowWindow;
		public ushort cbReserved2;
		public Pointer<byte> lpReserved2;
		public ulong hStdInput;
		public ulong hStdOutput;
		public ulong hStdError;
		public static TStartupInfo CreateRecord(){return new TStartupInfo();}
	}	

	public struct TProcessInformation
	{
		public ulong hProcess;
		public ulong hThread;
		public uint dwProcessId;
		public uint dwThreadId;
		public static TProcessInformation CreateRecord(){return new TProcessInformation();}
	}	

	public struct TWin32FindData
	{
		public uint dwFileAttributes;
		public TFileTime ftCreationTime;
		public TFileTime ftLastAccessTime;
		public TFileTime ftLastWriteTime;
		public uint nFileSizeHigh;
		public uint nFileSizeLow;
		public uint dwReserved0;
		public uint dwReserved1;
		public char[] cFileName;
		public char[] cAlternateFileName;
		public static TWin32FindData D2CCloneValue(TWin32FindData value)
		{
			value.cAlternateFileName = DelphiStaticArrayInfo.Create<char>(new int[] { 0 }, new int[] { 14 }).Clone(value.cAlternateFileName);
			value.cFileName = DelphiStaticArrayInfo.Create<char>(new int[] { 0 }, new int[] { 260 }).Clone(value.cFileName);
			return value;
		}
		public void CreateRecordMembers()
		{
			ftCreationTime = TFileTime.CreateRecord();
			ftLastAccessTime = TFileTime.CreateRecord();
			ftLastWriteTime = TFileTime.CreateRecord();
			cFileName = new char[260/*# range 0..259*/];
			cAlternateFileName = new char[14/*# range 0..13*/];
		}
		public static TWin32FindData CreateRecord()
		{
			TWin32FindData tmp = new TWin32FindData();
			tmp.CreateRecordMembers();
			return tmp;
		}
	}	
  /* SDK names are external in C++ output; Delphi-only vk aliases stay local. */
  /* Virtual-key codes; Pascal identifiers are case-insensitive. *//*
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
*/

/*
  Unit-specific notes:

  Mocking declarations for Delphi Winapi.Windows.
  Target compatibility: RAD Studio XE3.

  This file intentionally contains declarations and empty implementations
  only. It is not a replacement for the Windows API and is intended as input
  for source code translation and type resolution.
*/
  /* Basic Win32 scalar types. */
public delegate long TFNWndProc(ulong hWnd, uint Msg, ulong wParam, long lParam);
  /* SDK names are external in C++ output; Delphi-only vk aliases stay local. */
  /* Virtual-key codes; Pascal identifiers are case-insensitive. */
	public const int vkTab = 0x09;
	public const int vkPrior = 0x21;
	public const int vkNext = 0x22;
	public const int vkEnd = 0x23;
	public const int vkHome = 0x24;
	public const int vkLeft = 0x25;
	public const int vkUp = 0x26;
	public const int vkRight = 0x27;
	public const int vkDown = 0x28;
	public const int vkDelete = 0x2E;

/* Error handling and timing */
/* EXTERNALSYM also suppresses the paired Pascal stub body in C++ output. */

/* Process, thread and module functions */

/* Synchronization */

/* File system */

/* Date and time */
	public static int /*stdcall*/ FileTimeToLocalFileTime(TFileTime lpFileTime, ref TFileTime lpLocalFileTime)
	{
		int result = 0;
		return result;
	}


/* Windows and messages */

/* Registry */

/* Returns the key state, including the high-order pressed bit. */
	public static uint GetTimeZoneInformation(ref TTimeZoneInformation Zone)
	{
		uint result = 0;
		result = 0;
		return result;
	}
	public static uint GetFileVersionInfoSize(PChar FileName, ref uint Handle)
	{
		uint result = 0;
		result = 0;
		return result;
	}
	public static int GetFileVersionInfo(PChar FileName, uint Handle, uint Size, Pointer Data)
	{
		int result = 0;
		result = 0/*#false*/;
		return result;
	}
	public static int VerQueryValue(Pointer Data, PChar SubBlock, ref Pointer Value, ref uint Size)
	{
		int result = 0;
		result = 0/*#false*/;
		return result;
	}
	public static ulong CreateCompatibleDC(ulong DC)
	{
		ulong result = 0 /*Native*/;
		result = 0;
		return result;
	}
	public static int DeleteDC(ulong DC)
	{
		int result = 0;
		result = 0/*#false*/;
		return result;
	}
	public static int Polygon(ulong DC, UntypedPointer Points, int Count)
	{
		int result = 0;
		result = 0/*#false*/;
		return result;
	}
	
} // class WindowsInterface


file class WindowsImplementation
{

} // class WindowsImplementation

}  // namespace Windows

}  // namespace Winapi

