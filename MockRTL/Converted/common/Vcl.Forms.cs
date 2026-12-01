using System.Classes;
using System;
using Winapi.Windows;
using static System.Classes.ClassesInterface;
using static System.SystemInterface;
using static Vcl.Forms.FormsImplementation;
using static Vcl.Forms.FormsInterface;
using static Winapi.Windows.WindowsInterface;

namespace Vcl
{

namespace Forms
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

  Declaration-oriented mock of the Screen cursor API, originally used by TestVcl.
*/


public class FormsInterface
{

	public class TScreen : TComponent
	{
		private ulong GetCursors(int Index)
		{
			ulong result = 0 /*Native*/;
			result = 0;
			return result;
		}
		/*property Cursors [Index: integer]: HCURSOR read GetCursors;*/
		public ulong ReadPropertyCursors(int Index) { return GetCursors(Index);}

		public TScreen(TComponent AOwner) : base(AOwner) {}
		public TScreen() {}
	}	
	public static TScreen Screen = default;
	
} // class FormsInterface


file class FormsImplementation
{

} // class FormsImplementation

}  // namespace Forms

}  // namespace Vcl

