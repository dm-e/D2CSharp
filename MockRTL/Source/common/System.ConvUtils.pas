{
  D2CSharp Runtime Library (RTL)

  Declaration-oriented mock of System.ConvUtils for Delphi-to-C# translation.
  This is an independently authored API skeleton, not a copy of Delphi RTL.
  All routines contain placeholder implementations, not unit conversion logic.

  Copyright (c) 2026 Dr. Detlef Meyer-Eltz, t2t-soft
  SPDX-License-Identifier: Apache-2.0

  Part of the D2CSharp project by t2t-soft. See LICENSE and NOTICE.
}

unit System.ConvUtils;

interface

uses
  System.SysUtils,
  System.Types;

type
  TConvFamily = type Word;
  TConvType = type Word;

  TConvFamilyArray = array of TConvFamily;
  TConvTypeArray = array of TConvType;
  TConversionProc = function(const AValue: Double): Double;

  EConversionError = class(Exception);

  TConvTypeInfo = class(TObject)
  private
    FConvFamily: TConvFamily;
    FConvType: TConvType;
    FDescription: string;
  public
    constructor Create(const AConvFamily: TConvFamily;
      const ADescription: string);
    function FromCommon(const AValue: Double): Double; virtual; abstract;
    function ToCommon(const AValue: Double): Double; virtual; abstract;
    property ConvFamily: TConvFamily read FConvFamily;
    property ConvType: TConvType read FConvType;
    property Description: string read FDescription;
  end;

  TConvTypeFactor = class(TConvTypeInfo)
  private
    FFactor: Double;
  protected
    property Factor: Double read FFactor;
  public
    constructor Create(const AConvFamily: TConvFamily;
      const ADescription: string; const AFactor: Double); reintroduce;
    function FromCommon(const AValue: Double): Double; override;
    function ToCommon(const AValue: Double): Double; override;
  end;

  TConvTypeProcs = class(TConvTypeInfo)
  private
    FToCommonProc: TConversionProc;
    FFromCommonProc: TConversionProc;
  public
    constructor Create(const AConvFamily: TConvFamily;
      const ADescription: string;
      const AToCommonProc, AFromCommonProc: TConversionProc); reintroduce;
    function FromCommon(const AValue: Double): Double; override;
    function ToCommon(const AValue: Double): Double; override;
  end;

  TConvTypeList = array of TConvTypeInfo;

const
  CIllegalConvFamily: TConvFamily = 0;
  CIllegalConvType: TConvType = 0;

var
  GConvUnitToStrFmt: string = '%f %s';

{ Conversion family and unit registration }
function RegisterConversionFamily(const ADescription: string): TConvFamily;
procedure UnregisterConversionFamily(const AFamily: TConvFamily);
function RegisterConversionType(AConvTypeInfo: TConvTypeInfo;
  out AType: TConvType): Boolean; overload;
function RegisterConversionType(const AFamily: TConvFamily;
  const ADescription: string; const AFactor: Double): TConvType; overload;
function RegisterConversionType(const AFamily: TConvFamily;
  const ADescription: string; const AToCommonProc,
  AFromCommonProc: TConversionProc): TConvType; overload;
procedure UnregisterConversionType(const AType: TConvType);
procedure GetConvFamilies(out AFamilies: TConvFamilyArray);
procedure GetConvTypes(const AFamily: TConvFamily;
  out ATypes: TConvTypeArray);
function ConvFamilyToDescription(const AFamily: TConvFamily): string;
function ConvTypeToDescription(const AType: TConvType): string;
function DescriptionToConvFamily(const ADescription: string;
  out AFamily: TConvFamily): Boolean;
function DescriptionToConvType(const ADescription: string;
  out AType: TConvType): Boolean; overload;
function DescriptionToConvType(const AFamily: TConvFamily;
  const ADescription: string; out AType: TConvType): Boolean; overload;
function ConvTypeToFamily(const AType: TConvType): TConvFamily; overload;
function ConvTypeToFamily(const AFrom, ATo: TConvType): TConvFamily; overload;
function TryConvTypeToFamily(const AType: TConvType;
  out AFamily: TConvFamily): Boolean; overload;
function TryConvTypeToFamily(const AFrom, ATo: TConvType;
  out AFamily: TConvFamily): Boolean; overload;
function CompatibleConversionType(const AType: TConvType;
  const AFamily: TConvFamily): Boolean;
function CompatibleConversionTypes(const AFrom, ATo: TConvType): Boolean;

{ Conversion and measurement operations }
function ConvertFrom(const AFrom: TConvType; const AValue: Double): Double;
function ConvertTo(const AValue: Double; const ATo: TConvType): Double;
function Convert(const AValue: Double;
  const AFrom, ATo: TConvType): Double; overload;
function Convert(const AValue: Double;
  const AFrom1, AFrom2, ATo1, ATo2: TConvType): Double; overload;
function ConvUnitAdd(const AValue1: Double; const AType1: TConvType;
  const AValue2: Double; const AType2, AResultType: TConvType): Double;
function ConvUnitDiff(const AValue1: Double; const AType1: TConvType;
  const AValue2: Double; const AType2, AResultType: TConvType): Double;
function ConvUnitInc(const AValue: Double;
  const AType, AAmountType: TConvType): Double; overload;
function ConvUnitInc(const AValue: Double; const AType: TConvType;
  const AAmount: Double; const AAmountType: TConvType): Double; overload;
function ConvUnitDec(const AValue: Double;
  const AType, AAmountType: TConvType): Double; overload;
function ConvUnitDec(const AValue: Double; const AType: TConvType;
  const AAmount: Double; const AAmountType: TConvType): Double; overload;
function ConvUnitCompareValue(const AValue1: Double; const AType1: TConvType;
  const AValue2: Double; const AType2: TConvType): TValueRelationship;
function ConvUnitSameValue(const AValue1: Double; const AType1: TConvType;
  const AValue2: Double; const AType2: TConvType): Boolean;
function ConvUnitWithinNext(const AValue, ATest: Double;
  const AType: TConvType; const AAmount: Double;
  const AAmountType: TConvType): Boolean;
function ConvUnitWithinPrevious(const AValue, ATest: Double;
  const AType: TConvType; const AAmount: Double;
  const AAmountType: TConvType): Boolean;
function ConvUnitToStr(const AValue: Double; const AType: TConvType): string;

{ Formatting and error reporting }
function StrToConvUnit(AText: string; out AType: TConvType): Double;
function TryStrToConvUnit(AText: string; out AValue: Double;
  out AType: TConvType): Boolean;
procedure RaiseConversionError(const AText: string); overload;
procedure RaiseConversionError(const AText: string;
  const AArgs: array of const); overload;
procedure RaiseConversionRegError(AFamily: TConvFamily;
  const ADescription: string);

implementation

{ Conversion type classes }

constructor TConvTypeInfo.Create(const AConvFamily: TConvFamily;
  const ADescription: string);
begin
  inherited Create;
    FConvFamily := AConvFamily;
    FConvType := CIllegalConvType;
    FDescription := ADescription;
end;

constructor TConvTypeFactor.Create(const AConvFamily: TConvFamily;
  const ADescription: string; const AFactor: Double);
begin
  inherited Create(AConvFamily, ADescription);
    FFactor := AFactor;
end;

function TConvTypeFactor.FromCommon(const AValue: Double): Double;
begin
  Result := 0;
end;

function TConvTypeFactor.ToCommon(const AValue: Double): Double;
begin
  Result := 0;
end;

constructor TConvTypeProcs.Create(const AConvFamily: TConvFamily;
  const ADescription: string;
  const AToCommonProc, AFromCommonProc: TConversionProc);
begin
  inherited Create(AConvFamily, ADescription);
    FToCommonProc := AToCommonProc;
    FFromCommonProc := AFromCommonProc;
end;

function TConvTypeProcs.FromCommon(const AValue: Double): Double;
begin
  Result := 0;
end;

function TConvTypeProcs.ToCommon(const AValue: Double): Double;
begin
  Result := 0;
end;


{ Conversion routines (declaration-only placeholders) }

function RegisterConversionFamily(const ADescription: string): TConvFamily;
begin
  Result := CIllegalConvFamily;
end;

procedure UnregisterConversionFamily(const AFamily: TConvFamily);
begin
end;

function RegisterConversionType(AConvTypeInfo: TConvTypeInfo;
  out AType: TConvType): Boolean;
begin
  AType := CIllegalConvType;
    Result := False;
end;

function RegisterConversionType(const AFamily: TConvFamily;
  const ADescription: string; const AFactor: Double): TConvType;
begin
  Result := CIllegalConvType;
end;

function RegisterConversionType(const AFamily: TConvFamily;
  const ADescription: string; const AToCommonProc,
  AFromCommonProc: TConversionProc): TConvType;
begin
  Result := CIllegalConvType;
end;

procedure UnregisterConversionType(const AType: TConvType);
begin
end;

procedure GetConvFamilies(out AFamilies: TConvFamilyArray);
begin
  AFamilies := nil;
end;

procedure GetConvTypes(const AFamily: TConvFamily;
  out ATypes: TConvTypeArray);
begin
  ATypes := nil;
end;

function ConvFamilyToDescription(const AFamily: TConvFamily): string;
begin
  Result := '';
end;

function ConvTypeToDescription(const AType: TConvType): string;
begin
  Result := '';
end;

function DescriptionToConvFamily(const ADescription: string;
  out AFamily: TConvFamily): Boolean;
begin
  AFamily := CIllegalConvFamily;
    Result := False;
end;

function DescriptionToConvType(const ADescription: string;
  out AType: TConvType): Boolean;
begin
  AType := CIllegalConvType;
    Result := False;
end;

function DescriptionToConvType(const AFamily: TConvFamily;
  const ADescription: string; out AType: TConvType): Boolean;
begin
  AType := CIllegalConvType;
    Result := False;
end;

function ConvTypeToFamily(const AType: TConvType): TConvFamily;
begin
  Result := CIllegalConvFamily;
end;

function ConvTypeToFamily(const AFrom, ATo: TConvType): TConvFamily;
begin
  Result := CIllegalConvFamily;
end;

function TryConvTypeToFamily(const AType: TConvType;
  out AFamily: TConvFamily): Boolean;
begin
  AFamily := CIllegalConvFamily;
    Result := False;
end;

function TryConvTypeToFamily(const AFrom, ATo: TConvType;
  out AFamily: TConvFamily): Boolean;
begin
  AFamily := CIllegalConvFamily;
    Result := False;
end;

function CompatibleConversionType(const AType: TConvType;
  const AFamily: TConvFamily): Boolean;
begin
  Result := False;
end;

function CompatibleConversionTypes(const AFrom, ATo: TConvType): Boolean;
begin
  Result := False;
end;

function ConvertFrom(const AFrom: TConvType; const AValue: Double): Double;
begin
  Result := 0;
end;

function ConvertTo(const AValue: Double; const ATo: TConvType): Double;
begin
  Result := 0;
end;

function Convert(const AValue: Double;
  const AFrom, ATo: TConvType): Double;
begin
  Result := 0;
end;

function Convert(const AValue: Double;
  const AFrom1, AFrom2, ATo1, ATo2: TConvType): Double;
begin
  Result := 0;
end;

function ConvUnitAdd(const AValue1: Double; const AType1: TConvType;
  const AValue2: Double; const AType2, AResultType: TConvType): Double;
begin
  Result := 0;
end;

function ConvUnitDiff(const AValue1: Double; const AType1: TConvType;
  const AValue2: Double; const AType2, AResultType: TConvType): Double;
begin
  Result := 0;
end;

function ConvUnitInc(const AValue: Double;
  const AType, AAmountType: TConvType): Double;
begin
  Result := 0;
end;

function ConvUnitInc(const AValue: Double; const AType: TConvType;
  const AAmount: Double; const AAmountType: TConvType): Double;
begin
  Result := 0;
end;

function ConvUnitDec(const AValue: Double;
  const AType, AAmountType: TConvType): Double;
begin
  Result := 0;
end;

function ConvUnitDec(const AValue: Double; const AType: TConvType;
  const AAmount: Double; const AAmountType: TConvType): Double;
begin
  Result := 0;
end;

function ConvUnitCompareValue(const AValue1: Double; const AType1: TConvType;
  const AValue2: Double; const AType2: TConvType): TValueRelationship;
begin
  Result := EqualsValue;
end;

function ConvUnitSameValue(const AValue1: Double; const AType1: TConvType;
  const AValue2: Double; const AType2: TConvType): Boolean;
begin
  Result := False;
end;

function ConvUnitWithinNext(const AValue, ATest: Double;
  const AType: TConvType; const AAmount: Double;
  const AAmountType: TConvType): Boolean;
begin
  Result := False;
end;

function ConvUnitWithinPrevious(const AValue, ATest: Double;
  const AType: TConvType; const AAmount: Double;
  const AAmountType: TConvType): Boolean;
begin
  Result := False;
end;

function ConvUnitToStr(const AValue: Double; const AType: TConvType): string;
begin
  Result := '';
end;

function StrToConvUnit(AText: string; out AType: TConvType): Double;
begin
  AType := CIllegalConvType;
    Result := 0;
end;

function TryStrToConvUnit(AText: string; out AValue: Double;
  out AType: TConvType): Boolean;
begin
  AValue := 0;
    AType := CIllegalConvType;
    Result := False;
end;

procedure RaiseConversionError(const AText: string);
begin
end;

procedure RaiseConversionError(const AText: string;
  const AArgs: array of const);
begin
end;

procedure RaiseConversionRegError(AFamily: TConvFamily;
  const ADescription: string);
begin
end;

end.
