using System.Types;
using System;
using Winapi.Windows;
using static System.SystemInterface;
using static System.Types.TypesInterface;
using static Winapi.Messages.MessagesImplementation;
using static Winapi.Messages.MessagesInterface;
using static Winapi.Windows.WindowsInterface;

namespace Winapi
{

namespace Messages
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

  Declaration-oriented mock of Winapi.Messages.
  This file is independently written using publicly documented interfaces.
  It contains no Windows message processing or native layout guarantees.
  Message records are deliberately simplified for code translation.
  In particular, alternative/overlaid record fields and 64-bit filler
  fields of the native Delphi declarations are not reproduced.
*/


public class MessagesInterface
{

	public struct TMessage
	{
		public uint Msg;
		public ulong WParam;
		public long LParam;
		public long Result;
		public static TMessage CreateRecord(){return new TMessage();}
	}	

	public struct TWMNoParams
	{
		public uint Msg;
		public ulong WParam;
		public long LParam;
		public long Result;
		public static TWMNoParams CreateRecord(){return new TWMNoParams();}
	}	

	public struct TWMEraseBkgnd
	{
		public uint Msg;
		public ulong DC;
		public long Unused;
		public long Result;
		public static TWMEraseBkgnd CreateRecord(){return new TWMEraseBkgnd();}
	}	

	public struct TWMKey
	{
		public uint Msg;
		public ushort CharCode;
		public ushort Unused;
		public int KeyData;
		public long Result;
		public static TWMKey CreateRecord(){return new TWMKey();}
	}	

	public struct TWMCommand
	{
		public uint Msg;
		public ushort ItemID;
		public ushort NotifyCode;
		public ulong Ctl;
		public long Result;
		public static TWMCommand CreateRecord(){return new TWMCommand();}
	}	

	public struct TWMNotify
	{
		public uint Msg;
		public ulong IDCtrl;
		public Pointer<TNMHdr> NMHdr;
		public long Result;
		public static TWMNotify CreateRecord(){return new TWMNotify();}
	}	

	public struct TWMSize
	{
		public uint Msg;
		public ulong SizeType;
		public ushort Width;
		public ushort Height;
		public long Result;
		public static TWMSize CreateRecord(){return new TWMSize();}
	}	

	public struct TWMMove
	{
		public uint Msg;
		public ulong Unused;
		public short XPos;
		public short YPos;
		public long Result;
		public static TWMMove CreateRecord(){return new TWMMove();}
	}	

	public struct TWMMouse
	{
		public uint Msg;
		public int Keys;
		public short XPos;
		public short YPos;
		public TSmallPoint Pos;
		public long Result;
		public void CreateRecordMembers()
		{
			Pos = TSmallPoint.CreateRecord();
		}
		public static TWMMouse CreateRecord()
		{
			TWMMouse tmp = new TWMMouse();
			tmp.CreateRecordMembers();
			return tmp;
		}
	}	

	public struct TWMMouseWheel
	{
		public uint Msg;
		public short Keys;
		public short WheelDelta;
		public short XPos;
		public short YPos;
		public TSmallPoint Pos;
		public long Result;
		public void CreateRecordMembers()
		{
			Pos = TSmallPoint.CreateRecord();
		}
		public static TWMMouseWheel CreateRecord()
		{
			TWMMouseWheel tmp = new TWMMouseWheel();
			tmp.CreateRecordMembers();
			return tmp;
		}
	}	

	public struct TWMTimer
	{
		public uint Msg;
		public ulong TimerID;
		public long TimerProc;
		public long Result;
		public static TWMTimer CreateRecord(){return new TWMTimer();}
	}	

	public struct TWMSetFocus
	{
		public uint Msg;
		public ulong FocusedWnd;
		public long Unused;
		public long Result;
		public static TWMSetFocus CreateRecord(){return new TWMSetFocus();}
	}	

	public struct TWMActivate
	{
		public uint Msg;
		public ushort Active;
		public ushort Minimized;
		public ulong ActiveWindow;
		public long Result;
		public static TWMActivate CreateRecord(){return new TWMActivate();}
	}	

	public struct TWMEnable
	{
		public uint Msg;
		public ulong Enabled;
		public long Unused;
		public long Result;
		public static TWMEnable CreateRecord(){return new TWMEnable();}
	}	

	public struct TWMShowWindow
	{
		public uint Msg;
		public ulong Show;
		public long Status;
		public long Result;
		public static TWMShowWindow CreateRecord(){return new TWMShowWindow();}
	}	

	public struct TWMHScroll
	{
		public uint Msg;
		public ushort ScrollCode;
		public ushort Pos;
		public ulong ScrollBar;
		public long Result;
		public static TWMHScroll CreateRecord(){return new TWMHScroll();}
	}	

	public struct TWMContextMenu
	{
		public uint Msg;
		public ulong HWND;
		public short XPos;
		public short YPos;
		public long Result;
		public static TWMContextMenu CreateRecord(){return new TWMContextMenu();}
	}	

	public struct TWMSysCommand
	{
		public uint Msg;
		public ulong CmdType;
		public long Key;
		public long Result;
		public static TWMSysCommand CreateRecord(){return new TWMSysCommand();}
	}	

  /* Stubs: no message is sent to the Windows message queue. */
  /* These constants are supplied by the Windows SDK in C++ output. */
  /* Pointer and message records for WndProc and message methods. */

  /* Stubs: no message is sent to the Windows message queue. */
	public static long SendTextMessage(ulong Handle, uint Msg, ulong WParam, string LParam)
	{
		long result = 0 /*Native*/;
		result = 0;
		return result;
	}
	public static long SendStructMessage(ulong Handle, uint Msg, ulong WParam, UntypedPointer LParam)
	{
		long result = 0 /*Native*/;
		result = 0;
		return result;
	}
	public static long SendGetStructMessage(ulong Handle, uint Msg, ulong WParam, UntypedPointer LParam, bool Unused = false)
	{
		long result = 0 /*Native*/;
		result = 0;
		return result;
	}
	public static long SendGetIntMessage(ulong Handle, uint Msg, ref int WParam, ref int LParam)
	{
		long result = 0 /*Native*/;
		result = 0;
		return result;
	}
	
} // class MessagesInterface


file class MessagesImplementation
{

} // class MessagesImplementation

}  // namespace Messages

}  // namespace Winapi

