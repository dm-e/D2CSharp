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

  Declaration-oriented mock of System.Diagnostics for source code translation.
  Provides the public TStopwatch API without performing time measurements.
  The method bodies return default values and intentionally have no
  runtime stopwatch behavior.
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
			TTimeSpan result = TTimeSpan.CreateRecord();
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
			result.FElapsed = 0;
			result.FRunning = false;
			result.FStartTimeStamp = 0;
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

