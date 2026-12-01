using System;
using static System.SystemInterface;
using static Winapi.Messages.MessagesImplementation;
using static Winapi.Messages.MessagesInterface;

namespace Winapi
{

namespace Messages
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

  Provides selected Winapi.Messages declarations and message record types.
*/

public class MessagesInterface
{
    public const int WM_ERASEBKGND = 0x0014;
    public const int WM_GETDLGCODE = 0x0087;
    public struct TMessage
    {
        public uint Msg;
        public nuint WParam;
        public nint LParam;
        public nint Result;
        public static TMessage CreateRecord() => new TMessage();
    }
    public struct TWMNoParams
    {
        public uint Msg;
        public nuint WParam;
        public nint LParam;
        public nint Result;
        public static TWMNoParams CreateRecord() => new TWMNoParams();
    }
    public struct TWMEraseBkgnd
    {
        public uint Msg;
        public nuint DC;
        public nint Unused;
        public nint Result;
        public static TWMEraseBkgnd CreateRecord() => new TWMEraseBkgnd();
    }
    public struct TWMKey
    {
        public uint Msg;
        public ushort CharCode;
        public ushort Unused;
        public int KeyData;
        public int Result;
    }
}

file class MessagesImplementation
{
}

} // namespace Messages

} // namespace Winapi
