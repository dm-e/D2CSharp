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

unit System.Generics.Collections;

interface

uses
  System.SysUtils,
  System.Generics.Defaults,
  System.Types;

type
  TCollectionNotification = (cnAdded, cnRemoved, cnExtracted);
  TCollectionNotifyEvent<T> = procedure(Sender: TObject; const Item: T;
    Action: TCollectionNotification) of object;

  TDictionaryOwnership = (doOwnsKeys, doOwnsValues);
  TDictionaryOwnerships = set of TDictionaryOwnership;

  TPair<TKey, TValue> = record
  public
    Key: TKey;
    Value: TValue;
    constructor Create(const AKey: TKey; const AValue: TValue);
  end;

  TEnumerator<T> = class(TObject)
  protected
    function DoGetCurrent: T; virtual; abstract;
    function DoMoveNext: Boolean; virtual; abstract;
  public
    function MoveNext: Boolean;
    property Current: T read DoGetCurrent;
  end;

  TEnumerable<T> = class(TObject)
  protected
    function DoGetEnumerator: TEnumerator<T>; virtual; abstract;
  public
    function GetEnumerator: TEnumerator<T>;
    function ToArray: TArray<T>; virtual;
  end;

  TList<T> = class(TEnumerable<T>)
  public type
    TEnumerator = class(System.Generics.Collections.TEnumerator<T>)
    protected
      function DoGetCurrent: T; override;
      function DoMoveNext: Boolean; override;
    public
      constructor Create(const AList: TList<T>);
    end;
  private
    FCount: Integer;
    FCapacity: Integer;
    FItems: TArray<T>;
    FComparer: IComparer<T>;
    FOnNotify: TCollectionNotifyEvent<T>;
    function GetItem(Index: Integer): T;
    procedure SetItem(Index: Integer; const Value: T);
    procedure SetCapacity(Value: Integer);
  protected
    function DoGetEnumerator: System.Generics.Collections.TEnumerator<T>; override;
    procedure Notify(const Value: T; Action: TCollectionNotification); virtual;
  public
    constructor Create; overload;
    constructor Create(const AComparer: IComparer<T>); overload;
    constructor Create(const Collection: TEnumerable<T>); overload;
    destructor Destroy; override;
    function Add(const Value: T): Integer;
    procedure AddRange(const Values: array of T); overload;
    procedure AddRange(const Collection: TEnumerable<T>); overload;
    procedure Clear;
    function Contains(const Value: T): Boolean;
    procedure Delete(Index: Integer);
    procedure DeleteRange(AIndex, ACount: Integer);
    procedure Exchange(Index1, Index2: Integer);
    function Expand: TList<T>;
    function Extract(const Value: T): T;
    function First: T;
    function GetEnumerator: TEnumerator; reintroduce;
    function IndexOf(const Value: T): Integer;
    procedure Insert(Index: Integer; const Value: T);
    procedure InsertRange(Index: Integer; const Values: array of T); overload;
    procedure InsertRange(Index: Integer; const Collection: TEnumerable<T>); overload;
    function Last: T;
    function LastIndexOf(const Value: T): Integer;
    procedure Move(CurIndex, NewIndex: Integer);
    procedure Pack;
    function Remove(const Value: T): Integer;
    procedure Reverse;
    procedure Sort; overload;
    procedure Sort(const AComparer: IComparer<T>); overload;
    function BinarySearch(const Item: T; out FoundIndex: Integer): Boolean; overload;
    function BinarySearch(const Item: T; out FoundIndex: Integer;
      const AComparer: IComparer<T>): Boolean; overload;
    procedure TrimExcess;
    property Capacity: Integer read FCapacity write SetCapacity;
    property Count: Integer read FCount;
    property List: TArray<T> read FItems;
    property Items[Index: Integer]: T read GetItem write SetItem; default;
    property OnNotify: TCollectionNotifyEvent<T> read FOnNotify write FOnNotify;
  end;

  TObjectList<T: class> = class(TList<T>)
  private
    FOwnsObjects: Boolean;
  protected
    procedure Notify(const Value: T; Action: TCollectionNotification); override;
  public
    constructor Create(AOwnsObjects: Boolean = True); overload;
    constructor Create(const AComparer: IComparer<T>;
      AOwnsObjects: Boolean = True); overload;
    constructor Create(const Collection: TEnumerable<T>;
      AOwnsObjects: Boolean = True); overload;
    property OwnsObjects: Boolean read FOwnsObjects write FOwnsObjects;
  end;

  TQueue<T> = class(TEnumerable<T>)
  public type
    TEnumerator = class(System.Generics.Collections.TEnumerator<T>)
    protected
      function DoGetCurrent: T; override;
      function DoMoveNext: Boolean; override;
    public
      constructor Create(const AQueue: TQueue<T>);
    end;
  private
    FCount: Integer;
    FCapacity: Integer;
    FOnNotify: TCollectionNotifyEvent<T>;
  protected
    function DoGetEnumerator: System.Generics.Collections.TEnumerator<T>; override;
    procedure Notify(const Value: T; Action: TCollectionNotification); virtual;
  public
    constructor Create; overload;
    constructor Create(const Collection: TEnumerable<T>); overload;
    destructor Destroy; override;
    procedure Clear;
    function Dequeue: T;
    procedure Enqueue(const Value: T);
    function Extract: T;
    function GetEnumerator: TEnumerator; reintroduce;
    function Peek: T;
    procedure TrimExcess;
    property Capacity: Integer read FCapacity;
    property Count: Integer read FCount;
    property OnNotify: TCollectionNotifyEvent<T> read FOnNotify write FOnNotify;
  end;

  TObjectQueue<T: class> = class(TQueue<T>)
  private
    FOwnsObjects: Boolean;
  protected
    procedure Notify(const Value: T; Action: TCollectionNotification); override;
  public
    constructor Create(AOwnsObjects: Boolean = True); overload;
    constructor Create(const Collection: TEnumerable<T>;
      AOwnsObjects: Boolean = True); overload;
    property OwnsObjects: Boolean read FOwnsObjects write FOwnsObjects;
  end;

  TStack<T> = class(TEnumerable<T>)
  public type
    TEnumerator = class(System.Generics.Collections.TEnumerator<T>)
    protected
      function DoGetCurrent: T; override;
      function DoMoveNext: Boolean; override;
    public
      constructor Create(const AStack: TStack<T>);
    end;
  private
    FCount: Integer;
    FCapacity: Integer;
    FOnNotify: TCollectionNotifyEvent<T>;
  protected
    function DoGetEnumerator: System.Generics.Collections.TEnumerator<T>; override;
    procedure Notify(const Value: T; Action: TCollectionNotification); virtual;
  public
    constructor Create; overload;
    constructor Create(const Collection: TEnumerable<T>); overload;
    destructor Destroy; override;
    procedure Clear;
    function Extract: T;
    function GetEnumerator: TEnumerator; reintroduce;
    function Peek: T;
    function Pop: T;
    procedure Push(const Value: T);
    procedure TrimExcess;
    property Capacity: Integer read FCapacity;
    property Count: Integer read FCount;
    property OnNotify: TCollectionNotifyEvent<T> read FOnNotify write FOnNotify;
  end;

  TObjectStack<T: class> = class(TStack<T>)
  private
    FOwnsObjects: Boolean;
  protected
    procedure Notify(const Value: T; Action: TCollectionNotification); override;
  public
    constructor Create(AOwnsObjects: Boolean = True); overload;
    constructor Create(const Collection: TEnumerable<T>;
      AOwnsObjects: Boolean = True); overload;
    property OwnsObjects: Boolean read FOwnsObjects write FOwnsObjects;
  end;

  TDictionary<TKey, TValue> = class(TEnumerable<TPair<TKey, TValue>>)
  public type
    TPairEnumerator = class(System.Generics.Collections.TEnumerator<TPair<TKey, TValue>>)
    protected
      function DoGetCurrent: TPair<TKey, TValue>; override;
      function DoMoveNext: Boolean; override;
    public
      constructor Create(const ADictionary: TDictionary<TKey, TValue>);
    end;
    TKeyEnumerator = class(System.Generics.Collections.TEnumerator<TKey>)
    protected
      function DoGetCurrent: TKey; override;
      function DoMoveNext: Boolean; override;
    public
      constructor Create(const ADictionary: TDictionary<TKey, TValue>);
    end;
    TValueEnumerator = class(System.Generics.Collections.TEnumerator<TValue>)
    protected
      function DoGetCurrent: TValue; override;
      function DoMoveNext: Boolean; override;
    public
      constructor Create(const ADictionary: TDictionary<TKey, TValue>);
    end;
    TKeyCollection = class(TEnumerable<TKey>)
    protected
      function DoGetEnumerator: System.Generics.Collections.TEnumerator<TKey>; override;
    public
      constructor Create(const ADictionary: TDictionary<TKey, TValue>);
      function GetEnumerator: TKeyEnumerator; reintroduce;
    end;
    TValueCollection = class(TEnumerable<TValue>)
    protected
      function DoGetEnumerator: System.Generics.Collections.TEnumerator<TValue>; override;
    public
      constructor Create(const ADictionary: TDictionary<TKey, TValue>);
      function GetEnumerator: TValueEnumerator; reintroduce;
    end;
  private
    FCount: Integer;
    FKeys: TKeyCollection;
    FValues: TValueCollection;
    FOnKeyNotify: TCollectionNotifyEvent<TKey>;
    FOnValueNotify: TCollectionNotifyEvent<TValue>;
    function GetItem(const Key: TKey): TValue;
    procedure SetItem(const Key: TKey; const Value: TValue);
  protected
    function DoGetEnumerator: System.Generics.Collections.TEnumerator<TPair<TKey, TValue>>; override;
    procedure KeyNotify(const Key: TKey; Action: TCollectionNotification); virtual;
    procedure ValueNotify(const Value: TValue; Action: TCollectionNotification); virtual;
  public
    constructor Create; overload;
    constructor Create(ACapacity: Integer); overload;
    constructor Create(const AComparer: IEqualityComparer<TKey>); overload;
    constructor Create(ACapacity: Integer; const AComparer: IEqualityComparer<TKey>); overload;
    constructor Create(const Collection: TEnumerable<TPair<TKey, TValue>>); overload;
    constructor Create(const Collection: TEnumerable<TPair<TKey, TValue>>;
      const AComparer: IEqualityComparer<TKey>); overload;
    destructor Destroy; override;
    procedure Add(const Key: TKey; const Value: TValue);
    procedure AddOrSetValue(const Key: TKey; const Value: TValue);
    procedure Clear;
    function ContainsKey(const Key: TKey): Boolean;
    function ContainsValue(const Value: TValue): Boolean;
    function ExtractPair(const Key: TKey): TPair<TKey, TValue>;
    function GetEnumerator: TPairEnumerator; reintroduce;
    procedure Remove(const Key: TKey);
    function TryAdd(const Key: TKey; const Value: TValue): Boolean;
    function TryGetValue(const Key: TKey; out Value: TValue): Boolean;
    procedure TrimExcess;
    property Count: Integer read FCount;
    property Items[const Key: TKey]: TValue read GetItem write SetItem; default;
    property Keys: TKeyCollection read FKeys;
    property Values: TValueCollection read FValues;
    property OnKeyNotify: TCollectionNotifyEvent<TKey> read FOnKeyNotify write FOnKeyNotify;
    property OnValueNotify: TCollectionNotifyEvent<TValue> read FOnValueNotify write FOnValueNotify;
  end;

  TObjectDictionary<TKey, TValue> = class(TDictionary<TKey, TValue>)
  private
    FOwnerships: TDictionaryOwnerships;
  protected
    procedure KeyNotify(const Key: TKey; Action: TCollectionNotification); override;
    procedure ValueNotify(const Value: TValue; Action: TCollectionNotification); override;
  public
    constructor Create(Ownerships: TDictionaryOwnerships; ACapacity: Integer = 0); overload;
    constructor Create(Ownerships: TDictionaryOwnerships;
      const AComparer: IEqualityComparer<TKey>); overload;
    constructor Create(Ownerships: TDictionaryOwnerships; ACapacity: Integer;
      const AComparer: IEqualityComparer<TKey>); overload;
    property Ownerships: TDictionaryOwnerships read FOwnerships;
  end;

  TThreadList<T> = class(TObject)
  private
    FDuplicates: TDuplicates;
  public
    constructor Create;
    destructor Destroy; override;
    procedure Add(const Item: T);
    procedure Clear;
    function LockList: TList<T>;
    procedure Remove(const Item: T);
    procedure UnlockList;
    property Duplicates: TDuplicates read FDuplicates write FDuplicates;
  end;

  TThreadedQueue<T> = class(TObject)
  private
    FQueueDepth: Integer;
    FPushTimeout: Cardinal;
    FPopTimeout: Cardinal;
  public
    constructor Create(AQueueDepth: Integer = 10;
      PushTimeout: Cardinal = $FFFFFFFF; PopTimeout: Cardinal = $FFFFFFFF);
    destructor Destroy; override;
    function PushItem(const AItem: T): TWaitResult; overload;
    function PushItem(const AItem: T; var AQueueSize: Integer): TWaitResult; overload;
    function PopItem: T; overload;
    function PopItem(var AQueueSize: Integer): T; overload;
    function PopItem(var AQueueSize: Integer; var AItem: T): TWaitResult; overload;
    function PopItem(var AItem: T): TWaitResult; overload;
    procedure Grow(ADelta: Integer);
    procedure DoShutDown;
    property QueueDepth: Integer read FQueueDepth;
    property PushTimeout: Cardinal read FPushTimeout write FPushTimeout;
    property PopTimeout: Cardinal read FPopTimeout write FPopTimeout;
  end;

  TArray = class(TObject)
  public
    class procedure Sort<T>(var Values: array of T); overload; static;
    class procedure Sort<T>(var Values: array of T; const Comparer: IComparer<T>); overload; static;
    class procedure Sort<T>(var Values: array of T;
      const Comparer: IComparer<T>; Index, Count: Integer); overload; static;
    class function BinarySearch<T>(const Values: array of T; const Item: T;
      out FoundIndex: Integer): Boolean; overload; static;
    class function BinarySearch<T>(const Values: array of T; const Item: T;
      out FoundIndex: Integer; const Comparer: IComparer<T>): Boolean; overload; static;
    class function BinarySearch<T>(const Values: array of T; const Item: T;
      out FoundIndex: Integer; Index, Count: Integer): Boolean; overload; static;
    class function BinarySearch<T>(const Values: array of T; const Item: T;
      out FoundIndex: Integer; const Comparer: IComparer<T>;
      Index, Count: Integer): Boolean; overload; static;
    class procedure Copy<T>(const Source: array of T; var Destination: array of T;
      SourceIndex, DestIndex, Count: Integer); overload; static;
    class function Concat<T>(const Args: array of TArray<T>): TArray<T>; static;
  end;

implementation
{ TPair<TKey, TValue> }
constructor TPair<TKey, TValue>.Create(const AKey: TKey; const AValue: TValue);
begin
  Key := AKey;
  Value := AValue;
end;

{ TEnumerator<T> }
function TEnumerator<T>.MoveNext: Boolean;
begin
  Result := False;
end;

{ TEnumerable<T> }
function TEnumerable<T>.GetEnumerator: TEnumerator<T>;
begin
  Result := nil;
end;

{ TEnumerable<T> }
function TEnumerable<T>.ToArray: TArray<T>;
begin
  Result := nil;
end;

{ TList<T>.TEnumerator }
function TList<T>.TEnumerator.DoGetCurrent: T;
begin
  Result := Default(T);
end;

{ TList<T>.TEnumerator }
function TList<T>.TEnumerator.DoMoveNext: Boolean;
begin
  Result := False;
end;

{ TList<T>.TEnumerator }
constructor TList<T>.TEnumerator.Create(const AList: TList<T>);
begin
  inherited Create;
end;

{ TList<T> }
function TList<T>.GetItem(Index: Integer): T;
begin
  Result := Default(T);
end;

{ TList<T> }
procedure TList<T>.SetItem(Index: Integer; const Value: T);
begin
end;

{ TList<T> }
procedure TList<T>.SetCapacity(Value: Integer);
begin
end;

{ TList<T> }
function TList<T>.DoGetEnumerator: System.Generics.Collections.TEnumerator<T>;
begin
  Result := nil;
end;

{ TList<T> }
procedure TList<T>.Notify(const Value: T; Action: TCollectionNotification);
begin
end;

{ TList<T> }
constructor TList<T>.Create;
begin
  inherited Create;
end;

{ TList<T> }
constructor TList<T>.Create(const AComparer: IComparer<T>);
begin
  inherited Create;
end;

{ TList<T> }
constructor TList<T>.Create(const Collection: TEnumerable<T>);
begin
  inherited Create;
end;

{ TList<T> }
destructor TList<T>.Destroy;
begin
  inherited;
end;

{ TList<T> }
function TList<T>.Add(const Value: T): Integer;
begin
  Result := 0;
end;

{ TList<T> }
procedure TList<T>.AddRange(const Values: array of T);
begin
end;

{ TList<T> }
procedure TList<T>.AddRange(const Collection: TEnumerable<T>);
begin
end;

{ TList<T> }
procedure TList<T>.Clear;
begin
end;

{ TList<T> }
function TList<T>.Contains(const Value: T): Boolean;
begin
  Result := False;
end;

{ TList<T> }
procedure TList<T>.Delete(Index: Integer);
begin
end;

{ TList<T> }
procedure TList<T>.DeleteRange(AIndex, ACount: Integer);
begin
end;

{ TList<T> }
procedure TList<T>.Exchange(Index1, Index2: Integer);
begin
end;

{ TList<T> }
function TList<T>.Expand: TList<T>;
begin
  Result := nil;
end;

{ TList<T> }
function TList<T>.Extract(const Value: T): T;
begin
  Result := Default(T);
end;

{ TList<T> }
function TList<T>.First: T;
begin
  Result := Default(T);
end;

{ TList<T> }
function TList<T>.GetEnumerator: TEnumerator;
begin
  Result := nil;
end;

{ TList<T> }
function TList<T>.IndexOf(const Value: T): Integer;
begin
  Result := 0;
end;

{ TList<T> }
procedure TList<T>.Insert(Index: Integer; const Value: T);
begin
end;

{ TList<T> }
procedure TList<T>.InsertRange(Index: Integer; const Values: array of T);
begin
end;

{ TList<T> }
procedure TList<T>.InsertRange(Index: Integer; const Collection: TEnumerable<T>);
begin
end;

{ TList<T> }
function TList<T>.Last: T;
begin
  Result := Default(T);
end;

{ TList<T> }
function TList<T>.LastIndexOf(const Value: T): Integer;
begin
  Result := 0;
end;

{ TList<T> }
procedure TList<T>.Move(CurIndex, NewIndex: Integer);
begin
end;

{ TList<T> }
procedure TList<T>.Pack;
begin
end;

{ TList<T> }
function TList<T>.Remove(const Value: T): Integer;
begin
  Result := 0;
end;

{ TList<T> }
procedure TList<T>.Reverse;
begin
end;

{ TList<T> }
procedure TList<T>.Sort;
begin
end;

{ TList<T> }
procedure TList<T>.Sort(const AComparer: IComparer<T>);
begin
end;

{ TList<T> }
function TList<T>.BinarySearch(const Item: T; out FoundIndex: Integer): Boolean;
begin
  FoundIndex := -1;
  Result := False;
end;

{ TList<T> }
function TList<T>.BinarySearch(const Item: T; out FoundIndex: Integer; const AComparer: IComparer<T>): Boolean;
begin
  FoundIndex := -1;
  Result := False;
end;

{ TList<T> }
procedure TList<T>.TrimExcess;
begin
end;

{ TObjectList<T: class> }
procedure TObjectList<T>.Notify(const Value: T; Action: TCollectionNotification);
begin
end;

{ TObjectList<T: class> }
constructor TObjectList<T>.Create(AOwnsObjects: Boolean);
begin
  inherited Create;
end;

{ TObjectList<T: class> }
constructor TObjectList<T>.Create(const AComparer: IComparer<T>; AOwnsObjects: Boolean);
begin
  inherited Create;
end;

{ TObjectList<T: class> }
constructor TObjectList<T>.Create(const Collection: TEnumerable<T>; AOwnsObjects: Boolean);
begin
  inherited Create;
end;

{ TQueue<T>.TEnumerator }
function TQueue<T>.TEnumerator.DoGetCurrent: T;
begin
  Result := Default(T);
end;

{ TQueue<T>.TEnumerator }
function TQueue<T>.TEnumerator.DoMoveNext: Boolean;
begin
  Result := False;
end;

{ TQueue<T>.TEnumerator }
constructor TQueue<T>.TEnumerator.Create(const AQueue: TQueue<T>);
begin
  inherited Create;
end;

{ TQueue<T> }
function TQueue<T>.DoGetEnumerator: System.Generics.Collections.TEnumerator<T>;
begin
  Result := nil;
end;

{ TQueue<T> }
procedure TQueue<T>.Notify(const Value: T; Action: TCollectionNotification);
begin
end;

{ TQueue<T> }
constructor TQueue<T>.Create;
begin
  inherited Create;
end;

{ TQueue<T> }
constructor TQueue<T>.Create(const Collection: TEnumerable<T>);
begin
  inherited Create;
end;

{ TQueue<T> }
destructor TQueue<T>.Destroy;
begin
  inherited;
end;

{ TQueue<T> }
procedure TQueue<T>.Clear;
begin
end;

{ TQueue<T> }
function TQueue<T>.Dequeue: T;
begin
  Result := Default(T);
end;

{ TQueue<T> }
procedure TQueue<T>.Enqueue(const Value: T);
begin
end;

{ TQueue<T> }
function TQueue<T>.Extract: T;
begin
  Result := Default(T);
end;

{ TQueue<T> }
function TQueue<T>.GetEnumerator: TEnumerator;
begin
  Result := nil;
end;

{ TQueue<T> }
function TQueue<T>.Peek: T;
begin
  Result := Default(T);
end;

{ TQueue<T> }
procedure TQueue<T>.TrimExcess;
begin
end;

{ TObjectQueue<T: class> }
procedure TObjectQueue<T>.Notify(const Value: T; Action: TCollectionNotification);
begin
end;

{ TObjectQueue<T: class> }
constructor TObjectQueue<T>.Create(AOwnsObjects: Boolean);
begin
  inherited Create;
end;

{ TObjectQueue<T: class> }
constructor TObjectQueue<T>.Create(const Collection: TEnumerable<T>; AOwnsObjects: Boolean);
begin
  inherited Create;
end;

{ TStack<T>.TEnumerator }
function TStack<T>.TEnumerator.DoGetCurrent: T;
begin
  Result := Default(T);
end;

{ TStack<T>.TEnumerator }
function TStack<T>.TEnumerator.DoMoveNext: Boolean;
begin
  Result := False;
end;

{ TStack<T>.TEnumerator }
constructor TStack<T>.TEnumerator.Create(const AStack: TStack<T>);
begin
  inherited Create;
end;

{ TStack<T> }
function TStack<T>.DoGetEnumerator: System.Generics.Collections.TEnumerator<T>;
begin
  Result := nil;
end;

{ TStack<T> }
procedure TStack<T>.Notify(const Value: T; Action: TCollectionNotification);
begin
end;

{ TStack<T> }
constructor TStack<T>.Create;
begin
  inherited Create;
end;

{ TStack<T> }
constructor TStack<T>.Create(const Collection: TEnumerable<T>);
begin
  inherited Create;
end;

{ TStack<T> }
destructor TStack<T>.Destroy;
begin
  inherited;
end;

{ TStack<T> }
procedure TStack<T>.Clear;
begin
end;

{ TStack<T> }
function TStack<T>.Extract: T;
begin
  Result := Default(T);
end;

{ TStack<T> }
function TStack<T>.GetEnumerator: TEnumerator;
begin
  Result := nil;
end;

{ TStack<T> }
function TStack<T>.Peek: T;
begin
  Result := Default(T);
end;

{ TStack<T> }
function TStack<T>.Pop: T;
begin
  Result := Default(T);
end;

{ TStack<T> }
procedure TStack<T>.Push(const Value: T);
begin
end;

{ TStack<T> }
procedure TStack<T>.TrimExcess;
begin
end;

{ TObjectStack<T: class> }
procedure TObjectStack<T>.Notify(const Value: T; Action: TCollectionNotification);
begin
end;

{ TObjectStack<T: class> }
constructor TObjectStack<T>.Create(AOwnsObjects: Boolean);
begin
  inherited Create;
end;

{ TObjectStack<T: class> }
constructor TObjectStack<T>.Create(const Collection: TEnumerable<T>; AOwnsObjects: Boolean);
begin
  inherited Create;
end;

{ TDictionary<TKey, TValue>.TPairEnumerator }
function TDictionary<TKey, TValue>.TPairEnumerator.DoGetCurrent: TPair<TKey, TValue>;
begin
  Result := Default(TPair<TKey, TValue>);
end;

{ TDictionary<TKey, TValue>.TPairEnumerator }
function TDictionary<TKey, TValue>.TPairEnumerator.DoMoveNext: Boolean;
begin
  Result := False;
end;

{ TDictionary<TKey, TValue>.TPairEnumerator }
constructor TDictionary<TKey, TValue>.TPairEnumerator.Create(const ADictionary: TDictionary<TKey, TValue>);
begin
  inherited Create;
end;

{ TDictionary<TKey, TValue>.TKeyEnumerator }
function TDictionary<TKey, TValue>.TKeyEnumerator.DoGetCurrent: TKey;
begin
  Result := Default(TKey);
end;

{ TDictionary<TKey, TValue>.TKeyEnumerator }
function TDictionary<TKey, TValue>.TKeyEnumerator.DoMoveNext: Boolean;
begin
  Result := False;
end;

{ TDictionary<TKey, TValue>.TKeyEnumerator }
constructor TDictionary<TKey, TValue>.TKeyEnumerator.Create(const ADictionary: TDictionary<TKey, TValue>);
begin
  inherited Create;
end;

{ TDictionary<TKey, TValue>.TValueEnumerator }
function TDictionary<TKey, TValue>.TValueEnumerator.DoGetCurrent: TValue;
begin
  Result := Default(TValue);
end;

{ TDictionary<TKey, TValue>.TValueEnumerator }
function TDictionary<TKey, TValue>.TValueEnumerator.DoMoveNext: Boolean;
begin
  Result := False;
end;

{ TDictionary<TKey, TValue>.TValueEnumerator }
constructor TDictionary<TKey, TValue>.TValueEnumerator.Create(const ADictionary: TDictionary<TKey, TValue>);
begin
  inherited Create;
end;

{ TDictionary<TKey, TValue>.TKeyCollection }
function TDictionary<TKey, TValue>.TKeyCollection.DoGetEnumerator: System.Generics.Collections.TEnumerator<TKey>;
begin
  Result := nil;
end;

{ TDictionary<TKey, TValue>.TKeyCollection }
constructor TDictionary<TKey, TValue>.TKeyCollection.Create(const ADictionary: TDictionary<TKey, TValue>);
begin
  inherited Create;
end;

{ TDictionary<TKey, TValue>.TKeyCollection }
function TDictionary<TKey, TValue>.TKeyCollection.GetEnumerator: TKeyEnumerator;
begin
  Result := nil;
end;

{ TDictionary<TKey, TValue>.TValueCollection }
function TDictionary<TKey, TValue>.TValueCollection.DoGetEnumerator: System.Generics.Collections.TEnumerator<TValue>;
begin
  Result := nil;
end;

{ TDictionary<TKey, TValue>.TValueCollection }
constructor TDictionary<TKey, TValue>.TValueCollection.Create(const ADictionary: TDictionary<TKey, TValue>);
begin
  inherited Create;
end;

{ TDictionary<TKey, TValue>.TValueCollection }
function TDictionary<TKey, TValue>.TValueCollection.GetEnumerator: TValueEnumerator;
begin
  Result := nil;
end;

{ TDictionary<TKey, TValue> }
function TDictionary<TKey, TValue>.GetItem(const Key: TKey): TValue;
begin
  Result := Default(TValue);
end;

{ TDictionary<TKey, TValue> }
procedure TDictionary<TKey, TValue>.SetItem(const Key: TKey; const Value: TValue);
begin
end;

{ TDictionary<TKey, TValue> }
function TDictionary<TKey, TValue>.DoGetEnumerator: System.Generics.Collections.TEnumerator<TPair<TKey, TValue>>;
begin
  Result := nil;
end;

{ TDictionary<TKey, TValue> }
procedure TDictionary<TKey, TValue>.KeyNotify(const Key: TKey; Action: TCollectionNotification);
begin
end;

{ TDictionary<TKey, TValue> }
procedure TDictionary<TKey, TValue>.ValueNotify(const Value: TValue; Action: TCollectionNotification);
begin
end;

{ TDictionary<TKey, TValue> }
constructor TDictionary<TKey, TValue>.Create;
begin
  inherited Create;
end;

{ TDictionary<TKey, TValue> }
constructor TDictionary<TKey, TValue>.Create(ACapacity: Integer);
begin
  inherited Create;
end;

{ TDictionary<TKey, TValue> }
constructor TDictionary<TKey, TValue>.Create(const AComparer: IEqualityComparer<TKey>);
begin
  inherited Create;
end;

{ TDictionary<TKey, TValue> }
constructor TDictionary<TKey, TValue>.Create(ACapacity: Integer; const AComparer: IEqualityComparer<TKey>);
begin
  inherited Create;
end;

{ TDictionary<TKey, TValue> }
constructor TDictionary<TKey, TValue>.Create(const Collection: TEnumerable<TPair<TKey, TValue>>);
begin
  inherited Create;
end;

{ TDictionary<TKey, TValue> }
constructor TDictionary<TKey, TValue>.Create(const Collection: TEnumerable<TPair<TKey, TValue>>; const AComparer: IEqualityComparer<TKey>);
begin
  inherited Create;
end;

{ TDictionary<TKey, TValue> }
destructor TDictionary<TKey, TValue>.Destroy;
begin
  inherited;
end;

{ TDictionary<TKey, TValue> }
procedure TDictionary<TKey, TValue>.Add(const Key: TKey; const Value: TValue);
begin
end;

{ TDictionary<TKey, TValue> }
procedure TDictionary<TKey, TValue>.AddOrSetValue(const Key: TKey; const Value: TValue);
begin
end;

{ TDictionary<TKey, TValue> }
procedure TDictionary<TKey, TValue>.Clear;
begin
end;

{ TDictionary<TKey, TValue> }
function TDictionary<TKey, TValue>.ContainsKey(const Key: TKey): Boolean;
begin
  Result := False;
end;

{ TDictionary<TKey, TValue> }
function TDictionary<TKey, TValue>.ContainsValue(const Value: TValue): Boolean;
begin
  Result := False;
end;

{ TDictionary<TKey, TValue> }
function TDictionary<TKey, TValue>.ExtractPair(const Key: TKey): TPair<TKey, TValue>;
begin
  Result := Default(TPair<TKey, TValue>);
end;

{ TDictionary<TKey, TValue> }
function TDictionary<TKey, TValue>.GetEnumerator: TPairEnumerator;
begin
  Result := nil;
end;

{ TDictionary<TKey, TValue> }
procedure TDictionary<TKey, TValue>.Remove(const Key: TKey);
begin
end;

{ TDictionary<TKey, TValue> }
function TDictionary<TKey, TValue>.TryAdd(const Key: TKey; const Value: TValue): Boolean;
begin
  Result := False;
end;

{ TDictionary<TKey, TValue> }
function TDictionary<TKey, TValue>.TryGetValue(const Key: TKey; out Value: TValue): Boolean;
begin
  Value := Default(TValue);
  Result := False;
end;

{ TDictionary<TKey, TValue> }
procedure TDictionary<TKey, TValue>.TrimExcess;
begin
end;

{ TObjectDictionary<TKey, TValue> }
procedure TObjectDictionary<TKey, TValue>.KeyNotify(const Key: TKey; Action: TCollectionNotification);
begin
end;

{ TObjectDictionary<TKey, TValue> }
procedure TObjectDictionary<TKey, TValue>.ValueNotify(const Value: TValue; Action: TCollectionNotification);
begin
end;

{ TObjectDictionary<TKey, TValue> }
constructor TObjectDictionary<TKey, TValue>.Create(Ownerships: TDictionaryOwnerships; ACapacity: Integer);
begin
  inherited Create;
end;

{ TObjectDictionary<TKey, TValue> }
constructor TObjectDictionary<TKey, TValue>.Create(Ownerships: TDictionaryOwnerships; const AComparer: IEqualityComparer<TKey>);
begin
  inherited Create;
end;

{ TObjectDictionary<TKey, TValue> }
constructor TObjectDictionary<TKey, TValue>.Create(Ownerships: TDictionaryOwnerships; ACapacity: Integer; const AComparer: IEqualityComparer<TKey>);
begin
  inherited Create;
end;

{ TThreadList<T> }
constructor TThreadList<T>.Create;
begin
  inherited Create;
end;

{ TThreadList<T> }
destructor TThreadList<T>.Destroy;
begin
  inherited;
end;

{ TThreadList<T> }
procedure TThreadList<T>.Add(const Item: T);
begin
end;

{ TThreadList<T> }
procedure TThreadList<T>.Clear;
begin
end;

{ TThreadList<T> }
function TThreadList<T>.LockList: TList<T>;
begin
  Result := nil;
end;

{ TThreadList<T> }
procedure TThreadList<T>.Remove(const Item: T);
begin
end;

{ TThreadList<T> }
procedure TThreadList<T>.UnlockList;
begin
end;

{ TThreadedQueue<T> }
constructor TThreadedQueue<T>.Create(AQueueDepth: Integer; PushTimeout: Cardinal; PopTimeout: Cardinal);
begin
  inherited Create;
end;

{ TThreadedQueue<T> }
destructor TThreadedQueue<T>.Destroy;
begin
  inherited;
end;

{ TThreadedQueue<T> }
function TThreadedQueue<T>.PushItem(const AItem: T): TWaitResult;
begin
  Result := wrTimeout;
end;

{ TThreadedQueue<T> }
function TThreadedQueue<T>.PushItem(const AItem: T; var AQueueSize: Integer): TWaitResult;
begin
  Result := wrTimeout;
end;

{ TThreadedQueue<T> }
function TThreadedQueue<T>.PopItem: T;
begin
  Result := Default(T);
end;

{ TThreadedQueue<T> }
function TThreadedQueue<T>.PopItem(var AQueueSize: Integer): T;
begin
  Result := Default(T);
end;

{ TThreadedQueue<T> }
function TThreadedQueue<T>.PopItem(var AQueueSize: Integer; var AItem: T): TWaitResult;
begin
  Result := wrTimeout;
end;

{ TThreadedQueue<T> }
function TThreadedQueue<T>.PopItem(var AItem: T): TWaitResult;
begin
  Result := wrTimeout;
end;

{ TThreadedQueue<T> }
procedure TThreadedQueue<T>.Grow(ADelta: Integer);
begin
end;

{ TThreadedQueue<T> }
procedure TThreadedQueue<T>.DoShutDown;
begin
end;

{ TArray }
class procedure TArray.Sort<T>(var Values: array of T);
begin
end;

{ TArray }
class procedure TArray.Sort<T>(var Values: array of T; const Comparer: IComparer<T>);
begin
end;

{ TArray }
class procedure TArray.Sort<T>(var Values: array of T; const Comparer: IComparer<T>; Index, Count: Integer);
begin
end;

{ TArray }
class function TArray.BinarySearch<T>(const Values: array of T; const Item: T; out FoundIndex: Integer): Boolean;
begin
  FoundIndex := -1;
  Result := False;
end;

{ TArray }
class function TArray.BinarySearch<T>(const Values: array of T; const Item: T; out FoundIndex: Integer; const Comparer: IComparer<T>): Boolean;
begin
  FoundIndex := -1;
  Result := False;
end;

{ TArray }
class function TArray.BinarySearch<T>(const Values: array of T; const Item: T; out FoundIndex: Integer; Index, Count: Integer): Boolean;
begin
  FoundIndex := -1;
  Result := False;
end;

{ TArray }
class function TArray.BinarySearch<T>(const Values: array of T; const Item: T; out FoundIndex: Integer; const Comparer: IComparer<T>; Index, Count: Integer): Boolean;
begin
  FoundIndex := -1;
  Result := False;
end;

{ TArray }
class procedure TArray.Copy<T>(const Source: array of T; var Destination: array of T; SourceIndex, DestIndex, Count: Integer);
begin
end;

{ TArray }
class function TArray.Concat<T>(const Args: array of TArray<T>): TArray<T>;
begin
  Result := nil;
end;

end.
