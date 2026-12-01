using System.Timespan;
using System;
using static System.Diagnostics.DiagnosticsImplementation;
using static System.Diagnostics.DiagnosticsInterface;
using static System.SystemInterface;
using static System.Timespan.TimespanInterface;

namespace System
{

namespace Diagnostics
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

  Provides the TStopwatch API. Stopwatch methods are placeholders and do not perform time measurements.
*/


public class DiagnosticsInterface
{

	public struct TStopwatch
	{
		private static long FFrequency;
		private static bool FIsHighResolution;
		private static long FElapsed;
		private static bool FRunning;
		private static long FStartTimeStamp;
		private TTimeSpan GetElapsed()
		{
			TTimeSpan result;
			result = default(TTimeSpan);
			return result;
		}
		private long GetElapsedMilliseconds()
		{
			long result = 0;
			result = 0;
			return result;
		}
		private long GetElapsedTicks()
		{
			long result = 0;
			result = 0;
			return result;
		}
		public static TStopwatch Create()
		{
			TStopwatch result = TStopwatch.CreateRecord();
			//result.FElapsed = 0;
			//result.FRunning = false;
			//result.FStartTimeStamp = 0;
			return result;
		}
		public static long GetTimeStamp()
		{
			long result = 0;
			result = 0;
			return result;
		}
		public static TStopwatch StartNew()
		{
			TStopwatch result = TStopwatch.CreateRecord();
			result = Create();
			return result;
		}
		public void Reset()
		{
		}
		public void Start()
		{
		}
		public void Stop()
		{
		}
		/*property Elapsed : TTimeSpan read GetElapsed;*/
		public TTimeSpan Elapsed
		{
			get
			{
				return GetElapsed();
			}
		}
		/*property ElapsedMilliseconds : long read GetElapsedMilliseconds;*/
		public long ElapsedMilliseconds
		{
			get
			{
				return GetElapsedMilliseconds();
			}
		}
		/*property ElapsedTicks : long read GetElapsedTicks;*/
		public long ElapsedTicks
		{
			get
			{
				return GetElapsedTicks();
			}
		}
		/*property IsRunning : bool read FRunning;*/
		public bool IsRunning
		{
			get
			{
				return FRunning;
			}
		}
		/*property Frequency : long read FFrequency;*/
		public static long Frequency
		{
			get
			{
				return FFrequency;
			}
		}
		/*property IsHighResolution : bool read FIsHighResolution;*/
		public static bool IsHighResolution
		{
			get
			{
				return FIsHighResolution;
			}
		}
		public static TStopwatch CreateRecord(){return new TStopwatch();}
	}	
	
} // class DiagnosticsInterface


file class DiagnosticsImplementation
{

} // class DiagnosticsImplementation

}  // namespace Diagnostics

}  // namespace System

