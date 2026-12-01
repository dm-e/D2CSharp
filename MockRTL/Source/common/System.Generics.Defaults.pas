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

  Declaration-oriented mock for Delphi generics translation.
  Independently authored signatures; no collection or comparison logic.
  Methods return neutral placeholders and MUST NOT be used as a runtime RTL.
}

unit System.Generics.Defaults;

interface

type
  TComparison<T> = reference to function(const Left, Right: T): Integer;
  TEqualityComparison<T> = reference to function(const Left, Right: T): Boolean;
  THasher<T> = reference to function(const Value: T): Integer;

  IComparer<T> = interface
    function Compare(const Left, Right: T): Integer;
  end;

  IEqualityComparer<T> = interface
    function Equals(const Left, Right: T): Boolean;
    function GetHashCode(const Value: T): Integer;
  end;

  TComparer<T> = class(TInterfacedObject, IComparer<T>)
  public
    class function Default: IComparer<T>; static;
    class function Construct(const Comparison: TComparison<T>): IComparer<T>; static;
    function Compare(const Left, Right: T): Integer; virtual; abstract;
  end;

  TEqualityComparer<T> = class(TInterfacedObject, IEqualityComparer<T>)
  public
    class function Default: IEqualityComparer<T>; static;
    class function Construct(const EqualityComparison: TEqualityComparison<T>;
      const Hasher: THasher<T>): IEqualityComparer<T>; overload; static;
    class function Construct(const EqualityComparison: TEqualityComparison<T>):
      IEqualityComparer<T>; overload; static;
    function Equals(const Left, Right: T): Boolean; reintroduce; virtual; abstract;
    function GetHashCode(const Value: T): Integer; reintroduce; virtual; abstract;
  end;

  TDelegatedComparer<T> = class(TComparer<T>)
  private
    FComparison: TComparison<T>;
  public
    constructor Create(const ACompare: TComparison<T>);
    function Compare(const Left, Right: T): Integer; override;
  end;

  TDelegatedEqualityComparer<T> = class(TEqualityComparer<T>)
  private
    FEquals: TEqualityComparison<T>;
    FHash: THasher<T>;
  public
    constructor Create(const AEquals: TEqualityComparison<T>;
      const AGetHashCode: THasher<T>);
    function Equals(const Left, Right: T): Boolean; override;
    function GetHashCode(const Value: T): Integer; override;
  end;

  { The actual RTL uses a special non-reference-counted singleton base. }
  TSingletonImplementation = class(TInterfacedObject)
  end;

  TCustomComparer<T> = class(TSingletonImplementation, IComparer<T>, IEqualityComparer<T>)
  public
    function Compare(const Left, Right: T): Integer; virtual; abstract;
    function Equals(const Left, Right: T): Boolean; reintroduce; virtual; abstract;
    function GetHashCode(const Value: T): Integer; reintroduce; virtual; abstract;
  end;

  TStringComparer = class(TCustomComparer<string>)
  public
    class function Ordinal: TStringComparer; static;
    function Compare(const Left, Right: string): Integer; override;
    function Equals(const Left, Right: string): Boolean; override;
    function GetHashCode(const Value: string): Integer; override;
  end;


implementation

{ TComparer<T> }
class function TComparer<T>.Default: IComparer<T>;
begin
  Result := nil;
end;

class function TComparer<T>.Construct(const Comparison: TComparison<T>): IComparer<T>;
begin
  Result := nil;
end;

{ TEqualityComparer<T> }
class function TEqualityComparer<T>.Default: IEqualityComparer<T>;
begin
  Result := nil;
end;

class function TEqualityComparer<T>.Construct(
  const EqualityComparison: TEqualityComparison<T>;
  const Hasher: THasher<T>): IEqualityComparer<T>;
begin
  Result := nil;
end;

class function TEqualityComparer<T>.Construct(
  const EqualityComparison: TEqualityComparison<T>): IEqualityComparer<T>;
begin
  Result := nil;
end;

{ TDelegatedComparer<T> }
constructor TDelegatedComparer<T>.Create(const ACompare: TComparison<T>);
begin
  inherited Create;
  FComparison := ACompare;
end;

function TDelegatedComparer<T>.Compare(const Left, Right: T): Integer;
begin
  Result := 0;
end;

{ TDelegatedEqualityComparer<T> }
constructor TDelegatedEqualityComparer<T>.Create(
  const AEquals: TEqualityComparison<T>; const AGetHashCode: THasher<T>);
begin
  inherited Create;
  FEquals := AEquals;
  FHash := AGetHashCode;
end;

function TDelegatedEqualityComparer<T>.Equals(const Left, Right: T): Boolean;
begin
  Result := False;
end;

function TDelegatedEqualityComparer<T>.GetHashCode(const Value: T): Integer;
begin
  Result := 0;
end;

{ TStringComparer }
class function TStringComparer.Ordinal: TStringComparer;
begin
  Result := nil;
end;

function TStringComparer.Compare(const Left, Right: string): Integer;
begin
  Result := 0;
end;

function TStringComparer.Equals(const Left, Right: string): Boolean;
begin
  Result := False;
end;

function TStringComparer.GetHashCode(const Value: string): Integer;
begin
  Result := 0;
end;


end.
