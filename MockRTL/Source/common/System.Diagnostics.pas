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

  Declaration-oriented mock of System.Diagnostics for source code translation.
  Provides the public TStopwatch API without performing time measurements.
  The method bodies return default values and intentionally have no
  runtime stopwatch behavior.
}

unit System.Diagnostics;

interface

uses
  System.TimeSpan;

type
  TStopwatch = record
  private
    class var FFrequency: Int64;
    class var FIsHighResolution: Boolean;
    FElapsed: Int64;
    FRunning: Boolean;
    FStartTimeStamp: Int64;
    function GetElapsed: TTimeSpan;
    function GetElapsedMilliseconds: Int64;
    function GetElapsedTicks: Int64;
  public
    class function Create: TStopwatch; static;
    class function GetTimeStamp: Int64; static;
    class function StartNew: TStopwatch; static;
    procedure Reset;
    procedure Start;
    procedure Stop;
    property Elapsed: TTimeSpan read GetElapsed;
    property ElapsedMilliseconds: Int64 read GetElapsedMilliseconds;
    property ElapsedTicks: Int64 read GetElapsedTicks;
    property IsRunning: Boolean read FRunning;
    class property Frequency: Int64 read FFrequency;
    class property IsHighResolution: Boolean read FIsHighResolution;
  end;

implementation

function TStopwatch.GetElapsed: TTimeSpan;
begin
  Result := Default(TTimeSpan);
end;

function TStopwatch.GetElapsedMilliseconds: Int64;
begin
  Result := 0;
end;

function TStopwatch.GetElapsedTicks: Int64;
begin
  Result := 0;
end;

class function TStopwatch.Create: TStopwatch;
begin
  Result.FElapsed := 0;
  Result.FRunning := False;
  Result.FStartTimeStamp := 0;
end;

class function TStopwatch.GetTimeStamp: Int64;
begin
  Result := 0;
end;

class function TStopwatch.StartNew: TStopwatch;
begin
  Result := Create;
end;

procedure TStopwatch.Reset;
begin
end;

procedure TStopwatch.Start;
begin
end;

procedure TStopwatch.Stop;
begin
end;

end.
