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

  This C# source file is a runtime counterpart of the shared Delphi
  mock interfaces used by the source code converters developed by t2t-soft.
  The shared interfaces serve as the basis for generating mock implementations
  in various target languages. This file targets C# and may contain manually
  completed runtime functionality.

  The shared mock interfaces were originally developed for D2CSharp.
  They are based on publicly available API documentation and independently
  developed declarations, rather than proprietary Embarcadero RTL
  implementation source code.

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

  Unit-specific notes:

  Provides selected Winapi.ShellApi compatibility members, including a managed ShellExecute adapter.
*/


public class ShellapiInterface
{
	public const int SW_SHOWNORMAL = 1;

            public static int ShellExecute(int hWnd, string Operation, PChar FileName,
                PChar Parameters, PChar Directory, int ShowCmd)
            {
                try
                {
                    var startInfo = new global::System.Diagnostics.ProcessStartInfo
	                {
                        FileName = FileName.IsNull() ? string.Empty : FileName.ToString(),
                        UseShellExecute = true,
                        Verb = string.IsNullOrWhiteSpace(Operation) ? "open" : Operation,
                        WindowStyle = ShowCmd == 0
                            ? global::System.Diagnostics.ProcessWindowStyle.Hidden
                            : global::System.Diagnostics.ProcessWindowStyle.Normal
                    };
                    if (!Parameters.IsNull())
                        startInfo.Arguments = Parameters.ToString();
                    if (!Directory.IsNull())
                        startInfo.WorkingDirectory = Directory.ToString();
                    using var process = global::System.Diagnostics.Process.Start(startInfo);
                    return process == null ? 31 : 33;
                }
                catch (global::System.ComponentModel.Win32Exception ex)
                {
                    // ShellExecute returns values > 32 on success.
                    return ex.NativeErrorCode is > 0 and <= 32 ? ex.NativeErrorCode : 31;
                }
                catch (Exception)
                {
                    return 31;
                }
        }

	
} // class ShellapiInterface


file class ShellapiImplementation
{

} // class ShellapiImplementation

}  // namespace Shellapi

}  // namespace Winapi

