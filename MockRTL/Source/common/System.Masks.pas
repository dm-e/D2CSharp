{
  D2CSharp Runtime Library (RTL)

  Declaration-oriented mock of System.Masks.
  The unit provides API declarations for Delphi-to-C# translation.
  It intentionally does not perform wildcard matching or validate masks.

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

  Part of the D2CSharp project by t2t-soft. See LICENSE and NOTICE.
}

unit System.Masks;

interface

uses
  System.SysUtils;

type
  EMaskException = class(Exception);

  TMask = class(TObject)
  private
    FMaskValue: string;
  protected
    function InitMaskStates(const Mask: string): Integer;
    procedure DoneMaskStates;
    function MatchesMaskStates(const Filename: string): Boolean;
  public
    constructor Create(const MaskValue: string);
    destructor Destroy; override;
    function Matches(const Filename: string): Boolean;
  end;

function MatchesMask(const Filename, Mask: string): Boolean;

implementation

{ TMask }

constructor TMask.Create(const MaskValue: string);
begin
  inherited Create;
  FMaskValue := MaskValue;
end;

destructor TMask.Destroy;
begin
  inherited Destroy;
end;

function TMask.InitMaskStates(const Mask: string): Integer;
begin
  Result := 0;
end;

procedure TMask.DoneMaskStates;
begin
end;

function TMask.MatchesMaskStates(const Filename: string): Boolean;
begin
  Result := False;
end;

function TMask.Matches(const Filename: string): Boolean;
begin
  Result := False;
end;

{ Global routines }

function MatchesMask(const Filename, Mask: string): Boolean;
begin
  Result := False;
end;

end.
