using System;
using static System.SystemInterface;
using static Winapi.Shellapi.ShellapiImplementation;
using static Winapi.Shellapi.ShellapiInterface;

namespace Winapi
{

namespace Shellapi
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

  Declaration-oriented mock of selected Winapi.ShellApi declarations.
  This file is independently written for source translation.
  It does not call Windows and does not implement Shell API behavior.
  The records describe source-level members, not guaranteed native layouts.
*/


public class ShellapiInterface
{

	public struct TShellExecuteInfo
	{
		public uint cbSize;
		public uint fMask;
		public ulong Wnd;
		public PChar lpVerb;
		public PChar lpFile;
		public PChar lpParameters;
		public PChar lpDirectory;
		public int nShow;
		public ulong hInstApp;
		public Pointer lpIDList;
		public PChar lpClass;
		public ulong hkeyClass;
		public uint dwHotKey;
		public ulong hIcon;
		public ulong hProcess;
		public static TShellExecuteInfo CreateRecord(){return new TShellExecuteInfo();}
	}	

	public struct TSHFileOpStruct
	{
		public ulong Wnd;
		public uint wFunc;
		public PChar pFrom;
		public PChar pTo;
		public ushort fFlags;
		public int fAnyOperationsAborted;
		public Pointer hNameMappings;
		public PChar lpszProgressTitle;
		public static TSHFileOpStruct CreateRecord(){return new TSHFileOpStruct();}
	}	

	public struct TSHFileInfo
	{
		public ulong hIcon;
		public int iIcon;
		public uint dwAttributes;
		public char[] szDisplayName;
		public char[] szTypeName;
		public static TSHFileInfo D2CCloneValue(TSHFileInfo value)
		{
			value.szDisplayName = DelphiStaticArrayInfo.Create<char>(new int[] { 0 }, new int[] { 260 }).Clone(value.szDisplayName);
			value.szTypeName = DelphiStaticArrayInfo.Create<char>(new int[] { 0 }, new int[] { 80 }).Clone(value.szTypeName);
			return value;
		}
		public void CreateRecordMembers()
		{
			szDisplayName = new char[260/*# range 0..259*/];
			szTypeName = new char[80/*# range 0..79*/];
		}
		public static TSHFileInfo CreateRecord()
		{
			TSHFileInfo tmp = new TSHFileInfo();
			tmp.CreateRecordMembers();
			return tmp;
		}
	}	

	public struct TSHNameMapping
	{
		public PChar pszOldPath;
		public PChar pszNewPath;
		public int cchOldPath;
		public int cchNewPath;
		public static TSHNameMapping CreateRecord(){return new TSHNameMapping();}
	}	

  // Preserve the existing declaration used by DelphiSudoku.
	//#include <shellapi.h>
	//#include <shlobj.h>
  // Window display modes (retained here for the original mock's users).


  // ShellExecute error results (values <= 32 indicate failure).


  // ShellExecuteEx mask values.


  // SHFileOperation operation codes.


  // SHFileOperation flags.


  // SHGetFileInfo flags.


  // Shell notification event flags (selected).

  // Do not assume binary-compatible native packing for these mock records.


  // Preserve the existing declaration used by DelphiSudoku.


// Unicode-oriented declaration variants used by newer applications.
// Pascal keeps stub bodies; EXTERNALSYM binds C++ output to the SDK instead.
	
} // class ShellapiInterface


file class ShellapiImplementation
{

} // class ShellapiImplementation

}  // namespace Shellapi

}  // namespace Winapi

