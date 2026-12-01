using System;
using static System.Internal.Excutils.ExcutilsImplementation;
using static System.Internal.Excutils.ExcutilsInterface;
using static System.SystemInterface;

namespace System
{
namespace Internal
{

namespace Excutils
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

  This Delphi source file provides a declaration-oriented mock of
  System.Internal.ExcUtils required for source code translation.

  System.Internal.ExcUtils is an internal RTL support unit used by
  System.SysUtils and the Delphi exception runtime. It is not modeled here
  as a public application-level API. The unit currently exists so that
  the source code converters can resolve RTL dependencies without relying on proprietary
  Delphi RTL source code.

  Additional declarations should only be added when translated source or
  another MockRTL unit requires a specific symbol and its public signature
  can be established independently.
*/


public class ExcutilsInterface
{
	
} // class ExcutilsInterface


file class ExcutilsImplementation
{

} // class ExcutilsImplementation

}  // namespace Excutils

}  // namespace Internal

}  // namespace System

