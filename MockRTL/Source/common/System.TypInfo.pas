// Copyright (c) 2026 Dr. Detlef Meyer-Eltz, t2t-soft
// SPDX-License-Identifier: Apache-2.0
unit System.TypInfo;

interface

type
  TTypeKind = System.TTypeKind;
  TTypeKinds = set of TTypeKind;
  PTypeInfo = Pointer;
  PPropInfo = ^TPropInfo;
  TPropInfo = record
    Name: string;
  end;
  TPropList = array[0..16379] of PPropInfo;
  PPropList = ^TPropList;

const
  tkAny: TTypeKinds = [tkUnknown..tkProcedure];

function GetPropInfo(TypeInfo: PTypeInfo; const PropName: string): PPropInfo; overload;
function GetPropInfo(TypeInfo: PTypeInfo; const PropName: string; AKinds: TTypeKinds): PPropInfo; overload;
function GetPropInfo(AClass: TClass; const PropName: string; AKinds: TTypeKinds): PPropInfo; overload;
function GetPropInfo(Instance: TObject; const PropName: string; AKinds: TTypeKinds): PPropInfo; overload;
function IsPublishedProp(AClass: TClass; const PropName: string): Boolean; overload;
function IsPublishedProp(Instance: TObject; const PropName: string): Boolean; overload;
procedure GetPropInfos(TypeInfo: PTypeInfo; PropList: PPropList);
function GetPropList(TypeInfo: PTypeInfo; TypeKinds: TTypeKinds; PropList: PPropList;
  SortList: Boolean = True): Integer; overload;
function GetPropList(TypeInfo: PTypeInfo; out PropList: PPropList): Integer; overload;
function GetPropList(Instance: TObject; out PropList: PPropList): Integer; overload;

implementation

function GetPropInfo(TypeInfo: PTypeInfo; const PropName: string): PPropInfo;
begin
  Result := nil;
end;

function GetPropInfo(TypeInfo: PTypeInfo; const PropName: string; AKinds: TTypeKinds): PPropInfo;
begin
  Result := nil;
end;

function GetPropInfo(AClass: TClass; const PropName: string; AKinds: TTypeKinds): PPropInfo;
begin
  Result := nil;
end;

function GetPropInfo(Instance: TObject; const PropName: string; AKinds: TTypeKinds): PPropInfo;
begin
  Result := nil;
end;

function IsPublishedProp(AClass: TClass; const PropName: string): Boolean;
begin
  Result := False;
end;

function IsPublishedProp(Instance: TObject; const PropName: string): Boolean;
begin
  Result := False;
end;

procedure GetPropInfos(TypeInfo: PTypeInfo; PropList: PPropList);
begin
end;

function GetPropList(TypeInfo: PTypeInfo; TypeKinds: TTypeKinds; PropList: PPropList;
  SortList: Boolean): Integer;
begin
  Result := 0;
end;

function GetPropList(TypeInfo: PTypeInfo; out PropList: PPropList): Integer;
begin
  PropList := nil;
  Result := 0;
end;

function GetPropList(Instance: TObject; out PropList: PPropList): Integer;
begin
  PropList := nil;
  Result := 0;
end;

end.
