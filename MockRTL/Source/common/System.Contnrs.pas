{
  D2CSharp Runtime Library (RTL)

  Declaration-oriented mock of System.Contnrs.
  Methods do not implement container or ownership behavior.
  This is an independently written translation skeleton, not RTL source code.

  Copyright (c) 2026 Dr. Detlef Meyer-Eltz, t2t-soft
  SPDX-License-Identifier: Apache-2.0

  Part of the D2CSharp project by t2t-soft. See LICENSE and NOTICE.
}

unit System.Contnrs;

interface

uses
  System.SysUtils,
  System.Classes;

type
  TBucketListSizes = (bl2, bl4, bl8, bl16, bl32, bl64, bl128, bl256);

  TBucketItem = record
    Item: Pointer;
    Data: Pointer;
  end;
  TBucketItemArray = array of TBucketItem;

  TBucket = record
    Count: Integer;
    Items: TBucketItemArray;
  end;
  TBucketArray = array of TBucket;

  TBucketProc = procedure(AInfo, AItem, AData: Pointer;
    out AContinue: Boolean);
  TBucketEvent = procedure(AItem, AData: Pointer;
    out AContinue: Boolean) of object;

  TCustomBucketList = class;

  TObjectList = class(TList)
  private
      FOwnsObjects: Boolean;
  protected
      function GetItem(Index: NativeInt): TObject;
      procedure SetItem(Index: NativeInt; AObject: TObject);
      procedure Notify(Ptr: Pointer; Action: TListNotification); override;
  public
      constructor Create; overload;
      constructor Create(AOwnsObjects: Boolean); overload;
      function Add(AObject: TObject): Integer; reintroduce;
      function Extract(AObject: TObject): TObject; reintroduce;
      function FindInstanceOf(AClass: TClass; AExact: Boolean = True; AStartAt: NativeInt = 0): NativeInt;
      function First: TObject; reintroduce;
      function IndexOf(AObject: TObject): Integer; reintroduce;
      procedure Insert(Index: Integer; AObject: TObject); reintroduce;
      function Last: TObject; reintroduce;
      function Remove(AObject: TObject): Integer; reintroduce; overload;
      property Items[Index: NativeInt]: TObject read GetItem write SetItem; default;
      property OwnsObjects: Boolean read FOwnsObjects write FOwnsObjects;
  end;

  TComponentList = class(TObjectList)
  protected
      function GetItems(Index: NativeInt): TComponent;
      procedure SetItems(Index: NativeInt; AComponent: TComponent);
      procedure Notify(Ptr: Pointer; Action: TListNotification); override;
      procedure HandleFreeNotify(Sender: TObject; AComponent: TComponent);
  public
      constructor Create; overload;
      constructor Create(AOwnsObjects: Boolean); overload;
      destructor Destroy; override;
      function Add(AComponent: TComponent): Integer; reintroduce;
      function Extract(AComponent: TComponent): TComponent; reintroduce;
      function First: TComponent; reintroduce;
      function IndexOf(AComponent: TComponent): Integer; reintroduce;
      procedure Insert(Index: Integer; AComponent: TComponent); reintroduce;
      function Last: TComponent; reintroduce;
      function Remove(AComponent: TComponent): Integer; reintroduce;
      property Items[Index: NativeInt]: TComponent read GetItems write SetItems; default;
  end;

  TClassList = class(TList)
  private
      function GetItem(Index: Integer): TClass;
      procedure SetItem(Index: Integer; AClass: TClass);
  public
      function Add(AClass: TClass): Integer; reintroduce;
      function Extract(AClass: TClass): TClass; reintroduce;
      function First: TClass; reintroduce;
      function IndexOf(AClass: TClass): Integer; reintroduce;
      procedure Insert(Index: Integer; AClass: TClass); reintroduce;
      function Last: TClass; reintroduce;
      function Remove(AClass: TClass): Integer; reintroduce;
      property Items[Index: Integer]: TClass read GetItem write SetItem; default;
  end;

  TOrderedList = class(TObject)
  private
      FList: TList;
  protected
      function PeekItem: Pointer; virtual;
      function PopItem: Pointer; virtual;
      procedure PushItem(AItem: Pointer); virtual; abstract;
      property List: TList read FList;
  public
      constructor Create;
      destructor Destroy; override;
      function AtLeast(ACount: NativeInt): Boolean;
      function Count: NativeInt;
      function Peek: Pointer;
      function Pop: Pointer;
      function Push(AItem: Pointer): Pointer;
  end;

  TStack = class(TOrderedList)
  protected
      procedure PushItem(AItem: Pointer); override;
  end;

  TQueue = class(TOrderedList)
  protected
      procedure PushItem(AItem: Pointer); override;
  end;

  TObjectStack = class(TStack)
  public
      destructor Destroy; override;
      function Peek: TObject; reintroduce;
      function Pop: TObject; reintroduce;
      function Push(AObject: TObject): TObject; reintroduce;
  end;

  TObjectQueue = class(TQueue)
  public
      destructor Destroy; override;
      function Peek: TObject; reintroduce;
      function Pop: TObject; reintroduce;
      function Push(AObject: TObject): TObject; reintroduce;
  end;

  TCustomBucketList = class(TObject)
  private
      FBuckets: TBucketArray;
      FBucketCount: Integer;
      function GetData(AItem: Pointer): Pointer;
      procedure SetData(AItem: Pointer; AData: Pointer);
  protected
      function AddItem(ABucket: Integer; AItem, AData: Pointer): Pointer; virtual;
      function BucketFor(AItem: Pointer): Integer; virtual; abstract;
      function DeleteItem(ABucket: Integer; AIndex: Integer): Pointer; virtual;
      function FindItem(AItem: Pointer; out ABucket, AIndex: Integer): Boolean; virtual;
      property BucketCount: Integer read FBucketCount;
      property Buckets: TBucketArray read FBuckets;
  public
      destructor Destroy; override;
      function Add(AItem, AData: Pointer): Pointer;
      procedure Assign(AList: TCustomBucketList);
      procedure Clear;
      function Exists(AItem: Pointer): Boolean;
      function Find(AItem: Pointer; out AData: Pointer): Boolean;
      function ForEach(AProc: TBucketProc; AInfo: Pointer = nil): Boolean; overload;
      function ForEach(AEvent: TBucketEvent): Boolean; overload;
      function Remove(AItem: Pointer): Pointer;
      property Data[AItem: Pointer]: Pointer read GetData write SetData; default;
  end;

  TBucketList = class(TCustomBucketList)
  protected
      function BucketFor(AItem: Pointer): Integer; override;
  public
      constructor Create(ABuckets: TBucketListSizes = bl16);
  end;

  TObjectBucketList = class(TBucketList)
  protected
      function GetData(AItem: TObject): TObject;
      procedure SetData(AItem: TObject; const AData: TObject);
  public
      function Add(AItem, AData: TObject): TObject; reintroduce;
      function Find(AItem: TObject; out AData: TObject): Boolean; reintroduce;
      function Exists(AItem: TObject): Boolean; reintroduce;
      function Remove(AItem: TObject): TObject; reintroduce;
      property Data[AItem: TObject]: TObject read GetData write SetData; default;
  end;

  TIntegerBucketList = class(TBucketList)
  protected
      function GetData(AItem: NativeInt): NativeInt;
      procedure SetData(AItem: NativeInt; const AData: NativeInt);
  public
      function Add(AItem, AData: NativeInt): NativeInt; reintroduce;
      function Find(AItem: NativeInt; out AData: NativeInt): Boolean; reintroduce;
      function Exists(AItem: NativeInt): Boolean; reintroduce;
      function Remove(AItem: NativeInt): NativeInt; reintroduce;
      property Data[AItem: NativeInt]: NativeInt read GetData write SetData; default;
  end;

procedure RaiseListError(const ATemplate: string; const AData: array of const);

implementation

{ TObjectList }

function TObjectList.GetItem(Index: NativeInt): TObject;
begin
  Result := nil;
end;

procedure TObjectList.SetItem(Index: NativeInt; AObject: TObject);
begin
end;

procedure TObjectList.Notify(Ptr: Pointer; Action: TListNotification);
begin
end;

constructor TObjectList.Create;
begin
  inherited Create;
  FOwnsObjects := True;
end;

constructor TObjectList.Create(AOwnsObjects: Boolean);
begin
  inherited Create;
  FOwnsObjects := AOwnsObjects;
end;

function TObjectList.Add(AObject: TObject): Integer;
begin
  Result := 0;
end;

function TObjectList.Extract(AObject: TObject): TObject;
begin
  Result := nil;
end;

function TObjectList.FindInstanceOf(AClass: TClass; AExact: Boolean; AStartAt: NativeInt): NativeInt;
begin
  Result := -1;
end;

function TObjectList.First: TObject;
begin
  Result := nil;
end;

function TObjectList.IndexOf(AObject: TObject): Integer;
begin
  Result := -1;
end;

procedure TObjectList.Insert(Index: Integer; AObject: TObject);
begin
end;

function TObjectList.Last: TObject;
begin
  Result := nil;
end;

function TObjectList.Remove(AObject: TObject): Integer;
begin
  Result := -1;
end;

{ TComponentList }

function TComponentList.GetItems(Index: NativeInt): TComponent;
begin
  Result := nil;
end;

procedure TComponentList.SetItems(Index: NativeInt; AComponent: TComponent);
begin
end;

procedure TComponentList.Notify(Ptr: Pointer; Action: TListNotification);
begin
end;

procedure TComponentList.HandleFreeNotify(Sender: TObject; AComponent: TComponent);
begin
end;

constructor TComponentList.Create;
begin
  inherited Create;
end;

constructor TComponentList.Create(AOwnsObjects: Boolean);
begin
  inherited Create(AOwnsObjects);
end;

destructor TComponentList.Destroy;
begin
  inherited Destroy;
end;

function TComponentList.Add(AComponent: TComponent): Integer;
begin
  Result := 0;
end;

function TComponentList.Extract(AComponent: TComponent): TComponent;
begin
  Result := nil;
end;

function TComponentList.First: TComponent;
begin
  Result := nil;
end;

function TComponentList.IndexOf(AComponent: TComponent): Integer;
begin
  Result := -1;
end;

procedure TComponentList.Insert(Index: Integer; AComponent: TComponent);
begin
end;

function TComponentList.Last: TComponent;
begin
  Result := nil;
end;

function TComponentList.Remove(AComponent: TComponent): Integer;
begin
  Result := -1;
end;

{ TClassList }

function TClassList.GetItem(Index: Integer): TClass;
begin
  Result := nil;
end;

procedure TClassList.SetItem(Index: Integer; AClass: TClass);
begin
end;

function TClassList.Add(AClass: TClass): Integer;
begin
  Result := 0;
end;

function TClassList.Extract(AClass: TClass): TClass;
begin
  Result := nil;
end;

function TClassList.First: TClass;
begin
  Result := nil;
end;

function TClassList.IndexOf(AClass: TClass): Integer;
begin
  Result := -1;
end;

procedure TClassList.Insert(Index: Integer; AClass: TClass);
begin
end;

function TClassList.Last: TClass;
begin
  Result := nil;
end;

function TClassList.Remove(AClass: TClass): Integer;
begin
  Result := -1;
end;

{ TOrderedList }

function TOrderedList.PeekItem: Pointer;
begin
  Result := nil;
end;

function TOrderedList.PopItem: Pointer;
begin
  Result := nil;
end;

constructor TOrderedList.Create;
begin
  inherited Create;
end;

destructor TOrderedList.Destroy;
begin
  inherited Destroy;
end;

function TOrderedList.AtLeast(ACount: NativeInt): Boolean;
begin
  Result := False;
end;

function TOrderedList.Count: NativeInt;
begin
  Result := 0;
end;

function TOrderedList.Peek: Pointer;
begin
  Result := nil;
end;

function TOrderedList.Pop: Pointer;
begin
  Result := nil;
end;

function TOrderedList.Push(AItem: Pointer): Pointer;
begin
  Result := AItem;
end;

{ TStack }

procedure TStack.PushItem(AItem: Pointer);
begin
end;

{ TQueue }

procedure TQueue.PushItem(AItem: Pointer);
begin
end;

{ TObjectStack }

destructor TObjectStack.Destroy;
begin
  inherited Destroy;
end;

function TObjectStack.Peek: TObject;
begin
  Result := nil;
end;

function TObjectStack.Pop: TObject;
begin
  Result := nil;
end;

function TObjectStack.Push(AObject: TObject): TObject;
begin
  Result := AObject;
end;

{ TObjectQueue }

destructor TObjectQueue.Destroy;
begin
  inherited Destroy;
end;

function TObjectQueue.Peek: TObject;
begin
  Result := nil;
end;

function TObjectQueue.Pop: TObject;
begin
  Result := nil;
end;

function TObjectQueue.Push(AObject: TObject): TObject;
begin
  Result := AObject;
end;

{ TCustomBucketList }

function TCustomBucketList.GetData(AItem: Pointer): Pointer;
begin
  Result := nil;
end;

procedure TCustomBucketList.SetData(AItem: Pointer; AData: Pointer);
begin
end;

function TCustomBucketList.AddItem(ABucket: Integer; AItem, AData: Pointer): Pointer;
begin
  Result := nil;
end;

function TCustomBucketList.DeleteItem(ABucket: Integer; AIndex: Integer): Pointer;
begin
  Result := nil;
end;

function TCustomBucketList.FindItem(AItem: Pointer; out ABucket, AIndex: Integer): Boolean;
begin
  ABucket := 0;
  AIndex := 0;
  Result := False;
end;

destructor TCustomBucketList.Destroy;
begin
  inherited Destroy;
end;

function TCustomBucketList.Add(AItem, AData: Pointer): Pointer;
begin
  Result := AData;
end;

procedure TCustomBucketList.Assign(AList: TCustomBucketList);
begin
end;

procedure TCustomBucketList.Clear;
begin
end;

function TCustomBucketList.Exists(AItem: Pointer): Boolean;
begin
  Result := False;
end;

function TCustomBucketList.Find(AItem: Pointer; out AData: Pointer): Boolean;
begin
  AData := nil;
  Result := False;
end;

function TCustomBucketList.ForEach(AProc: TBucketProc; AInfo: Pointer): Boolean;
begin
  Result := False;
end;

function TCustomBucketList.ForEach(AEvent: TBucketEvent): Boolean;
begin
  Result := False;
end;

function TCustomBucketList.Remove(AItem: Pointer): Pointer;
begin
  Result := nil;
end;

{ TBucketList }

function TBucketList.BucketFor(AItem: Pointer): Integer;
begin
  Result := 0;
end;

constructor TBucketList.Create(ABuckets: TBucketListSizes);
begin
  inherited Create;
end;

{ TObjectBucketList }

function TObjectBucketList.GetData(AItem: TObject): TObject;
begin
  Result := nil;
end;

procedure TObjectBucketList.SetData(AItem: TObject; const AData: TObject);
begin
end;

function TObjectBucketList.Add(AItem, AData: TObject): TObject;
begin
  Result := AData;
end;

function TObjectBucketList.Find(AItem: TObject; out AData: TObject): Boolean;
begin
  AData := nil;
  Result := False;
end;

function TObjectBucketList.Exists(AItem: TObject): Boolean;
begin
  Result := False;
end;

function TObjectBucketList.Remove(AItem: TObject): TObject;
begin
  Result := nil;
end;

{ TIntegerBucketList }

function TIntegerBucketList.GetData(AItem: NativeInt): NativeInt;
begin
  Result := 0;
end;

procedure TIntegerBucketList.SetData(AItem: NativeInt; const AData: NativeInt);
begin
end;

function TIntegerBucketList.Add(AItem, AData: NativeInt): NativeInt;
begin
  Result := AData;
end;

function TIntegerBucketList.Find(AItem: NativeInt; out AData: NativeInt): Boolean;
begin
  AData := 0;
  Result := False;
end;

function TIntegerBucketList.Exists(AItem: NativeInt): Boolean;
begin
  Result := False;
end;

function TIntegerBucketList.Remove(AItem: NativeInt): NativeInt;
begin
  Result := 0;
end;

procedure RaiseListError(const ATemplate: string; const AData: array of const);
begin
end;

end.
