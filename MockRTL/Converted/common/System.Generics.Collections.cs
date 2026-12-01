using System.Generics.Defaults;
using System.Sysutils;
using System.Types;
using System;
using static System.Generics.Collections.CollectionsImplementation;
using static System.Generics.Collections.CollectionsInterface;
using static System.Generics.Defaults.DefaultsInterface;
using static System.SystemInterface;
using static System.Sysutils.SysutilsInterface;
using static System.Types.TypesInterface;

namespace System
{
namespace Generics
{

namespace Collections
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

  Declaration-oriented mock for Delphi generics translation.
  Independently authored signatures; no collection or comparison logic.
  Methods return neutral placeholders and MUST NOT be used as a runtime RTL.
*/


public class CollectionsInterface
{

	public struct TPair<TKey, TValue>
	{
		public TKey Key;
		public TValue Value;
/* TPair<TKey, TValue> */
		public TPair(TKey AKey, TValue AValue)
		{
			Key = AKey;
			Value = AValue;
		}
		public void Create(TKey AKey, TValue AValue)
		{
			Key = AKey;
			Value = AValue;
		}
		public static TPair<TKey, TValue> CreateRecord(){return new TPair<TKey, TValue>();}
	}	

	abstract public class TEnumerator<T> : TObject
	{
		abstract protected T DoGetCurrent();
		abstract protected bool DoMoveNext();

/* TEnumerator<T> */
		public bool MoveNext()
		{
			bool result = false;
			result = false;
			return result;
		}
		/*property Current : T read DoGetCurrent;*/
		public T Current
		{
			get
			{
				return DoGetCurrent();
			}
		}

		public TEnumerator() {}
	}	

	abstract public class TEnumerable<T> : TObject
	{
		abstract protected TEnumerator<T> DoGetEnumerator();

/* TEnumerable<T> */
		public TEnumerator<T> GetEnumerator()
		{
			TEnumerator<T> result = default;
			result = default;
			return result;
		}

/* TEnumerable<T> */
		public virtual T[] ToArray()
		{
			T[] result = default;
			result = default;
			return result;
		}

		public TEnumerable() {}
	}	

	public class TList<T> : TEnumerable<T>
	{

		public class TEnumerator : TEnumerator<T>
		{


/* TList<T>.TEnumerator */
			protected override T DoGetCurrent()
			{
				T result = default(T);
				result = default(T);
				return result;
			}

/* TList<T>.TEnumerator */
			protected override bool DoMoveNext()
			{
				bool result = false;
				result = false;
				return result;
			}

/* TList<T>.TEnumerator */
			public TEnumerator(TList<T> AList)
			{
				;
			}

			public TEnumerator() {}
		}		
		private int FCount;
		private int FCapacity;
		private T[] FItems = null;
		private global::System.Collections.Generic.IComparer<T> FComparer;
		private TCollectionNotifyEvent<T> FOnNotify;

/* TList<T> */
		private T GetItem(int Index)
		{
			T result = default(T);
			result = default(T);
			return result;
		}

/* TList<T> */
		private void SetItem(int Index, T Value)
		{
		}

/* TList<T> */
		private void SetCapacity(int Value)
		{
		}

/* TList<T> */
		protected override TEnumerator<T> DoGetEnumerator()
		{
			TEnumerator<T> result = default;
			result = default;
			return result;
		}

/* TList<T> */
		protected virtual void Notify(T Value, TCollectionNotification Action)
		{
		}

/* TList<T> */

/* TList<T> */

/* TList<T> */
		public TList()
		{
			;
		}
		public TList(global::System.Collections.Generic.IComparer<T> AComparer)
		{
			;
		}
		public TList(TEnumerable<T> Collection)
		{
			;
		}

/* TList<T> */
		public override void Destroy()
		{
			if(!FDisposed)
			{
				//# inherited;
			}
		}

/* TList<T> */
		public int Add(T Value)
		{
			int result = 0;
			result = 0;
			return result;
		}

/* TList<T> */

/* TList<T> */
		public void AddRange(T[] Values)
		{
		}
		public void AddRange(TEnumerable<T> Collection)
		{
		}

/* TList<T> */
		public void Clear()
		{
		}

/* TList<T> */
		public bool Contains(T Value)
		{
			bool result = false;
			result = false;
			return result;
		}

/* TList<T> */
		public void Delete(int Index)
		{
		}

/* TList<T> */
		public void DeleteRange(int AIndex, int ACount)
		{
		}

/* TList<T> */
		public void Exchange(int Index1, int Index2)
		{
		}

/* TList<T> */
		public TList<T> Expand()
		{
			TList<T> result = default;
			result = default;
			return result;
		}

/* TList<T> */
		public T Extract(T Value)
		{
			T result = default(T);
			result = default(T);
			return result;
		}

/* TList<T> */
		public T First()
		{
			T result = default(T);
			result = default(T);
			return result;
		}

/* TList<T> */
		public TEnumerator GetEnumerator()/*# reintroduce */
		{
			TEnumerator result = default;
			result = default;
			return result;
		}

/* TList<T> */
		public int IndexOf(T Value)
		{
			int result = 0;
			result = 0;
			return result;
		}

/* TList<T> */
		public void Insert(int Index, T Value)
		{
		}

/* TList<T> */

/* TList<T> */
		public void InsertRange(int Index, T[] Values)
		{
		}
		public void InsertRange(int Index, TEnumerable<T> Collection)
		{
		}

/* TList<T> */
		public T Last()
		{
			T result = default(T);
			result = default(T);
			return result;
		}

/* TList<T> */
		public int LastIndexOf(T Value)
		{
			int result = 0;
			result = 0;
			return result;
		}

/* TList<T> */
		public void Move(int CurIndex, int NewIndex)
		{
		}

/* TList<T> */
		public void Pack()
		{
		}

/* TList<T> */
		public int Remove(T Value)
		{
			int result = 0;
			result = 0;
			return result;
		}

/* TList<T> */
		public void Reverse()
		{
		}

/* TList<T> */

/* TList<T> */
		public void Sort()
		{
		}
		public void Sort(global::System.Collections.Generic.IComparer<T> AComparer)
		{
		}

/* TList<T> */

/* TList<T> */
		public bool BinarySearch(T Item, out int FoundIndex)
		{
			FoundIndex = 0; //# clear out parameter
			bool result = false;

			FoundIndex = -1;
			result = false;
			return result;
		}
		public bool BinarySearch(T Item, out int FoundIndex, global::System.Collections.Generic.IComparer<T> AComparer)
		{
			FoundIndex = 0; //# clear out parameter
			bool result = false;

			FoundIndex = -1;
			result = false;
			return result;
		}

/* TList<T> */
		public void TrimExcess()
		{
		}
		/*property Capacity : int read FCapacity write SetCapacity;*/
		public int Capacity
		{
			get
			{
				return FCapacity;
			}
			set
			{
				SetCapacity(value);
			}
		}
		/*property Count : int read FCount;*/
		public int Count
		{
			get
			{
				return FCount;
			}
		}
		/*property List : TArray read FItems;*/
		public T[] List
		{
			get
			{
				return FItems;
			}
		}
		/*property Items [Index: integer]: T read GetItem write SetItem default ;*/
		public T ReadPropertyItems(int Index) { return GetItem(Index);}
		public void WritePropertyItems(int Index, T Value){SetItem(Index, Value);}
		public T this[int Index]
		{
			get
			{
				return GetItem(Index);
			}
			set
			{
				SetItem(Index, value);
			}
		}
		/*property OnNotify : TCollectionNotifyEvent read FOnNotify write FOnNotify;*/
		public TCollectionNotifyEvent<T> OnNotify
		{
			get
			{
				return FOnNotify;
			}
			set
			{
				FOnNotify = value;
			}
		}
	}	

	public class TObjectList<T> : TList<T>
		where T: class
	{
		private bool FOwnsObjects;

/* TObjectList<T: class> */
		protected override void Notify(T Value, TCollectionNotification Action)
		{
		}

/* TObjectList<T: class> */

/* TObjectList<T: class> */

/* TObjectList<T: class> */
		public TObjectList(bool AOwnsObjects = true)
		{
			;
		}
		public TObjectList(global::System.Collections.Generic.IComparer<T> AComparer, bool AOwnsObjects = true)
		{
			;
		}
		public TObjectList(TEnumerable<T> Collection, bool AOwnsObjects = true)
		{
			;
		}
		/*property OwnsObjects : bool read FOwnsObjects write FOwnsObjects;*/
		public bool OwnsObjects
		{
			get
			{
				return FOwnsObjects;
			}
			set
			{
				FOwnsObjects = value;
			}
		}

		public TObjectList() {}
		public TObjectList(global::System.Collections.Generic.IComparer<T> AComparer) : base(AComparer) {}
		public TObjectList(TEnumerable<T> Collection) : base(Collection) {}
	}	

	public class TQueue<T> : TEnumerable<T>
	{

		public class TEnumerator : TEnumerator<T>
		{


/* TQueue<T>.TEnumerator */
			protected override T DoGetCurrent()
			{
				T result = default(T);
				result = default(T);
				return result;
			}

/* TQueue<T>.TEnumerator */
			protected override bool DoMoveNext()
			{
				bool result = false;
				result = false;
				return result;
			}

/* TQueue<T>.TEnumerator */
			public TEnumerator(TQueue<T> AQueue)
			{
				;
			}

			public TEnumerator() {}
		}		
		private int FCount;
		private int FCapacity;
		private TCollectionNotifyEvent<T> FOnNotify;

/* TQueue<T> */
		protected override TEnumerator<T> DoGetEnumerator()
		{
			TEnumerator<T> result = default;
			result = default;
			return result;
		}

/* TQueue<T> */
		protected virtual void Notify(T Value, TCollectionNotification Action)
		{
		}

/* TQueue<T> */

/* TQueue<T> */
		public TQueue()
		{
			;
		}
		public TQueue(TEnumerable<T> Collection)
		{
			;
		}

/* TQueue<T> */
		public override void Destroy()
		{
			if(!FDisposed)
			{
				//# inherited;
			}
		}

/* TQueue<T> */
		public void Clear()
		{
		}

/* TQueue<T> */
		public T Dequeue()
		{
			T result = default(T);
			result = default(T);
			return result;
		}

/* TQueue<T> */
		public void Enqueue(T Value)
		{
		}

/* TQueue<T> */
		public T Extract()
		{
			T result = default(T);
			result = default(T);
			return result;
		}

/* TQueue<T> */
		public TEnumerator GetEnumerator()/*# reintroduce */
		{
			TEnumerator result = default;
			result = default;
			return result;
		}

/* TQueue<T> */
		public T Peek()
		{
			T result = default(T);
			result = default(T);
			return result;
		}

/* TQueue<T> */
		public void TrimExcess()
		{
		}
		/*property Capacity : int read FCapacity;*/
		public int Capacity
		{
			get
			{
				return FCapacity;
			}
		}
		/*property Count : int read FCount;*/
		public int Count
		{
			get
			{
				return FCount;
			}
		}
		/*property OnNotify : TCollectionNotifyEvent read FOnNotify write FOnNotify;*/
		public TCollectionNotifyEvent<T> OnNotify
		{
			get
			{
				return FOnNotify;
			}
			set
			{
				FOnNotify = value;
			}
		}
	}	

	public class TObjectQueue<T> : TQueue<T>
		where T: class
	{
		private bool FOwnsObjects;

/* TObjectQueue<T: class> */
		protected override void Notify(T Value, TCollectionNotification Action)
		{
		}

/* TObjectQueue<T: class> */

/* TObjectQueue<T: class> */
		public TObjectQueue(bool AOwnsObjects = true)
		{
			;
		}
		public TObjectQueue(TEnumerable<T> Collection, bool AOwnsObjects = true)
		{
			;
		}
		/*property OwnsObjects : bool read FOwnsObjects write FOwnsObjects;*/
		public bool OwnsObjects
		{
			get
			{
				return FOwnsObjects;
			}
			set
			{
				FOwnsObjects = value;
			}
		}

		public TObjectQueue() {}
		public TObjectQueue(TEnumerable<T> Collection) : base(Collection) {}
	}	

	public class TStack<T> : TEnumerable<T>
	{

		public class TEnumerator : TEnumerator<T>
		{


/* TStack<T>.TEnumerator */
			protected override T DoGetCurrent()
			{
				T result = default(T);
				result = default(T);
				return result;
			}

/* TStack<T>.TEnumerator */
			protected override bool DoMoveNext()
			{
				bool result = false;
				result = false;
				return result;
			}

/* TStack<T>.TEnumerator */
			public TEnumerator(TStack<T> AStack)
			{
				;
			}

			public TEnumerator() {}
		}		
		private int FCount;
		private int FCapacity;
		private TCollectionNotifyEvent<T> FOnNotify;

/* TStack<T> */
		protected override TEnumerator<T> DoGetEnumerator()
		{
			TEnumerator<T> result = default;
			result = default;
			return result;
		}

/* TStack<T> */
		protected virtual void Notify(T Value, TCollectionNotification Action)
		{
		}

/* TStack<T> */

/* TStack<T> */
		public TStack()
		{
			;
		}
		public TStack(TEnumerable<T> Collection)
		{
			;
		}

/* TStack<T> */
		public override void Destroy()
		{
			if(!FDisposed)
			{
				//# inherited;
			}
		}

/* TStack<T> */
		public void Clear()
		{
		}

/* TStack<T> */
		public T Extract()
		{
			T result = default(T);
			result = default(T);
			return result;
		}

/* TStack<T> */
		public TEnumerator GetEnumerator()/*# reintroduce */
		{
			TEnumerator result = default;
			result = default;
			return result;
		}

/* TStack<T> */
		public T Peek()
		{
			T result = default(T);
			result = default(T);
			return result;
		}

/* TStack<T> */
		public T Pop()
		{
			T result = default(T);
			result = default(T);
			return result;
		}

/* TStack<T> */
		public void Push(T Value)
		{
		}

/* TStack<T> */
		public void TrimExcess()
		{
		}
		/*property Capacity : int read FCapacity;*/
		public int Capacity
		{
			get
			{
				return FCapacity;
			}
		}
		/*property Count : int read FCount;*/
		public int Count
		{
			get
			{
				return FCount;
			}
		}
		/*property OnNotify : TCollectionNotifyEvent read FOnNotify write FOnNotify;*/
		public TCollectionNotifyEvent<T> OnNotify
		{
			get
			{
				return FOnNotify;
			}
			set
			{
				FOnNotify = value;
			}
		}
	}	

	public class TObjectStack<T> : TStack<T>
		where T: class
	{
		private bool FOwnsObjects;

/* TObjectStack<T: class> */
		protected override void Notify(T Value, TCollectionNotification Action)
		{
		}

/* TObjectStack<T: class> */

/* TObjectStack<T: class> */
		public TObjectStack(bool AOwnsObjects = true)
		{
			;
		}
		public TObjectStack(TEnumerable<T> Collection, bool AOwnsObjects = true)
		{
			;
		}
		/*property OwnsObjects : bool read FOwnsObjects write FOwnsObjects;*/
		public bool OwnsObjects
		{
			get
			{
				return FOwnsObjects;
			}
			set
			{
				FOwnsObjects = value;
			}
		}

		public TObjectStack() {}
		public TObjectStack(TEnumerable<T> Collection) : base(Collection) {}
	}	

	public class TDictionary<TKey, TValue> : TEnumerable<TPair<TKey, TValue>>
	{

		public class TPairEnumerator : TEnumerator<TPair<TKey, TValue>>
		{


/* TDictionary<TKey, TValue>.TPairEnumerator */
			protected override TPair<TKey, TValue> DoGetCurrent()
			{
				TPair<TKey, TValue> result = TPair<TKey, TValue>.CreateRecord();
				result = default(TPair<TKey, TValue>);
				return result;
			}

/* TDictionary<TKey, TValue>.TPairEnumerator */
			protected override bool DoMoveNext()
			{
				bool result = false;
				result = false;
				return result;
			}

/* TDictionary<TKey, TValue>.TPairEnumerator */
			public TPairEnumerator(TDictionary<TKey, TValue> ADictionary)
			{
				;
			}

			public TPairEnumerator() {}
		}		

		public class TKeyEnumerator : TEnumerator<TKey>
		{


/* TDictionary<TKey, TValue>.TKeyEnumerator */
			protected override TKey DoGetCurrent()
			{
				TKey result = default(TKey);
				result = default(TKey);
				return result;
			}

/* TDictionary<TKey, TValue>.TKeyEnumerator */
			protected override bool DoMoveNext()
			{
				bool result = false;
				result = false;
				return result;
			}

/* TDictionary<TKey, TValue>.TKeyEnumerator */
			public TKeyEnumerator(TDictionary<TKey, TValue> ADictionary)
			{
				;
			}

			public TKeyEnumerator() {}
		}		

		public class TValueEnumerator : TEnumerator<TValue>
		{


/* TDictionary<TKey, TValue>.TValueEnumerator */
			protected override TValue DoGetCurrent()
			{
				TValue result = default(TValue);
				result = default(TValue);
				return result;
			}

/* TDictionary<TKey, TValue>.TValueEnumerator */
			protected override bool DoMoveNext()
			{
				bool result = false;
				result = false;
				return result;
			}

/* TDictionary<TKey, TValue>.TValueEnumerator */
			public TValueEnumerator(TDictionary<TKey, TValue> ADictionary)
			{
				;
			}

			public TValueEnumerator() {}
		}		

		public class TKeyCollection : TEnumerable<TKey>
		{


/* TDictionary<TKey, TValue>.TKeyCollection */
			protected override TEnumerator<TKey> DoGetEnumerator()
			{
				TEnumerator<TKey> result = default;
				result = default;
				return result;
			}

/* TDictionary<TKey, TValue>.TKeyCollection */
			public TKeyCollection(TDictionary<TKey, TValue> ADictionary)
			{
				;
			}

/* TDictionary<TKey, TValue>.TKeyCollection */
			public TKeyEnumerator GetEnumerator()/*# reintroduce */
			{
				TKeyEnumerator result = default;
				result = default;
				return result;
			}

			public TKeyCollection() {}
		}		

		public class TValueCollection : TEnumerable<TValue>
		{


/* TDictionary<TKey, TValue>.TValueCollection */
			protected override TEnumerator<TValue> DoGetEnumerator()
			{
				TEnumerator<TValue> result = default;
				result = default;
				return result;
			}

/* TDictionary<TKey, TValue>.TValueCollection */
			public TValueCollection(TDictionary<TKey, TValue> ADictionary)
			{
				;
			}

/* TDictionary<TKey, TValue>.TValueCollection */
			public TValueEnumerator GetEnumerator()/*# reintroduce */
			{
				TValueEnumerator result = default;
				result = default;
				return result;
			}

			public TValueCollection() {}
		}		
		private int FCount;
		private TKeyCollection FKeys;
		private TValueCollection FValues;
		private TCollectionNotifyEvent<TKey> FOnKeyNotify;
		private TCollectionNotifyEvent<TValue> FOnValueNotify;

/* TDictionary<TKey, TValue> */
		private TValue GetItem(TKey Key)
		{
			TValue result = default(TValue);
			result = default(TValue);
			return result;
		}

/* TDictionary<TKey, TValue> */
		private void SetItem(TKey Key, TValue Value)
		{
		}

/* TDictionary<TKey, TValue> */
		protected override TEnumerator<TPair<TKey, TValue>> DoGetEnumerator()
		{
			TEnumerator<TPair<TKey, TValue>> result = default;
			result = default;
			return result;
		}

/* TDictionary<TKey, TValue> */
		protected virtual void KeyNotify(TKey Key, TCollectionNotification Action)
		{
		}

/* TDictionary<TKey, TValue> */
		protected virtual void ValueNotify(TValue Value, TCollectionNotification Action)
		{
		}

/* TDictionary<TKey, TValue> */

/* TDictionary<TKey, TValue> */

/* TDictionary<TKey, TValue> */

/* TDictionary<TKey, TValue> */

/* TDictionary<TKey, TValue> */

/* TDictionary<TKey, TValue> */
		public TDictionary()
		{
			;
		}
		public TDictionary(int ACapacity)
		{
			;
		}
		public TDictionary(global::System.Collections.Generic.IEqualityComparer<TKey> AComparer)
		{
			;
		}
		public TDictionary(int ACapacity, global::System.Collections.Generic.IEqualityComparer<TKey> AComparer)
		{
			;
		}
		public TDictionary(TEnumerable<TPair<TKey, TValue>> Collection)
		{
			;
		}
		public TDictionary(TEnumerable<TPair<TKey, TValue>> Collection, global::System.Collections.Generic.IEqualityComparer<TKey> AComparer)
		{
			;
		}

/* TDictionary<TKey, TValue> */
		public override void Destroy()
		{
			if(!FDisposed)
			{
				//# inherited;
			}
		}

/* TDictionary<TKey, TValue> */
		public void Add(TKey Key, TValue Value)
		{
		}

/* TDictionary<TKey, TValue> */
		public void AddOrSetValue(TKey Key, TValue Value)
		{
		}

/* TDictionary<TKey, TValue> */
		public void Clear()
		{
		}

/* TDictionary<TKey, TValue> */
		public bool ContainsKey(TKey Key)
		{
			bool result = false;
			result = false;
			return result;
		}

/* TDictionary<TKey, TValue> */
		public bool ContainsValue(TValue Value)
		{
			bool result = false;
			result = false;
			return result;
		}

/* TDictionary<TKey, TValue> */
		public TPair<TKey, TValue> ExtractPair(TKey Key)
		{
			TPair<TKey, TValue> result = TPair<TKey, TValue>.CreateRecord();
			result = default(TPair<TKey, TValue>);
			return result;
		}

/* TDictionary<TKey, TValue> */
		public TPairEnumerator GetEnumerator()/*# reintroduce */
		{
			TPairEnumerator result = default;
			result = default;
			return result;
		}

/* TDictionary<TKey, TValue> */
		public void Remove(TKey Key)
		{
		}

/* TDictionary<TKey, TValue> */
		public bool TryAdd(TKey Key, TValue Value)
		{
			bool result = false;
			result = false;
			return result;
		}

/* TDictionary<TKey, TValue> */
		public bool TryGetValue(TKey Key, out TValue Value)
		{
			Value = default(TValue); //# clear out parameter
			bool result = false;

			Value = default(TValue);
			result = false;
			return result;
		}

/* TDictionary<TKey, TValue> */
		public void TrimExcess()
		{
		}
		/*property Count : int read FCount;*/
		public int Count
		{
			get
			{
				return FCount;
			}
		}
		/*property Items [Key: TKey]: TValue read GetItem write SetItem default ;*/
		public TValue ReadPropertyItems(TKey Key) { return GetItem(Key);}
		public void WritePropertyItems(TKey Key, TValue Value){SetItem(Key, Value);}
		public TValue this[TKey Key]
		{
			get
			{
				return GetItem(Key);
			}
			set
			{
				SetItem(Key, value);
			}
		}
		/*property Keys : TKeyCollection read FKeys;*/
		public TKeyCollection Keys
		{
			get
			{
				return FKeys;
			}
		}
		/*property Values : TValueCollection read FValues;*/
		public TValueCollection Values
		{
			get
			{
				return FValues;
			}
		}
		/*property OnKeyNotify : TCollectionNotifyEvent read FOnKeyNotify write FOnKeyNotify;*/
		public TCollectionNotifyEvent<TKey> OnKeyNotify
		{
			get
			{
				return FOnKeyNotify;
			}
			set
			{
				FOnKeyNotify = value;
			}
		}
		/*property OnValueNotify : TCollectionNotifyEvent read FOnValueNotify write FOnValueNotify;*/
		public TCollectionNotifyEvent<TValue> OnValueNotify
		{
			get
			{
				return FOnValueNotify;
			}
			set
			{
				FOnValueNotify = value;
			}
		}
	}	

	public class TObjectDictionary<TKey, TValue> : TDictionary<TKey, TValue>
	{
		private TSet FOwnerships = new TSet();

/* TObjectDictionary<TKey, TValue> */
		protected override void KeyNotify(TKey Key, TCollectionNotification Action)
		{
		}

/* TObjectDictionary<TKey, TValue> */
		protected override void ValueNotify(TValue Value, TCollectionNotification Action)
		{
		}

/* TObjectDictionary<TKey, TValue> */

/* TObjectDictionary<TKey, TValue> */

/* TObjectDictionary<TKey, TValue> */
		public TObjectDictionary(TSet Ownerships, int ACapacity = 0)
		{
			;
		}
		public TObjectDictionary(TSet Ownerships, global::System.Collections.Generic.IEqualityComparer<TKey> AComparer)
		{
			;
		}
		public TObjectDictionary(TSet Ownerships, int ACapacity, global::System.Collections.Generic.IEqualityComparer<TKey> AComparer)
		{
			;
		}
		/*property Ownerships : TDictionaryOwnerships read FOwnerships;*/
		public TSet Ownerships
		{
			get
			{
				return FOwnerships;
			}
		}

		public TObjectDictionary() {}
		public TObjectDictionary(int ACapacity) : base(ACapacity) {}
		public TObjectDictionary(global::System.Collections.Generic.IEqualityComparer<TKey> AComparer) : base(AComparer) {}
		public TObjectDictionary(int ACapacity, global::System.Collections.Generic.IEqualityComparer<TKey> AComparer) : base(ACapacity, AComparer) {}
		public TObjectDictionary(TEnumerable<TPair<TKey, TValue>> Collection) : base(Collection) {}
		public TObjectDictionary(TEnumerable<TPair<TKey, TValue>> Collection, global::System.Collections.Generic.IEqualityComparer<TKey> AComparer) : base(Collection, AComparer) {}
	}	

	public class TThreadList<T> : TObject
	{
		private TDuplicates FDuplicates;

/* TThreadList<T> */
		public TThreadList()
		{
			;
		}

/* TThreadList<T> */
		public override void Destroy()
		{
			if(!FDisposed)
			{
				//# inherited;
			}
		}

/* TThreadList<T> */
		public void Add(T Item)
		{
		}

/* TThreadList<T> */
		public void Clear()
		{
		}

/* TThreadList<T> */
		public TList<T> LockList()
		{
			TList<T> result = default;
			result = default;
			return result;
		}

/* TThreadList<T> */
		public void Remove(T Item)
		{
		}

/* TThreadList<T> */
		public void UnlockList()
		{
		}
		/*property Duplicates : TDuplicates read FDuplicates write FDuplicates;*/
		public TDuplicates Duplicates
		{
			get
			{
				return FDuplicates;
			}
			set
			{
				FDuplicates = value;
			}
		}
	}	

	public class TThreadedQueue<T> : TObject
	{
		private int FQueueDepth;
		private uint FPushTimeout;
		private uint FPopTimeout;

/* TThreadedQueue<T> */
		public TThreadedQueue(int AQueueDepth = 10, uint PushTimeout = 0xFFFFFFFF, uint PopTimeout = 0xFFFFFFFF)
		{
			;
		}

/* TThreadedQueue<T> */
		public override void Destroy()
		{
			if(!FDisposed)
			{
				//# inherited;
			}
		}

/* TThreadedQueue<T> */

/* TThreadedQueue<T> */
		public TWaitResult PushItem(T AItem)
		{
			TWaitResult result = TWaitResult.wrSignaled;
			result = System.Types.TypesInterface.TWaitResult.wrTimeout;
			return result;
		}
		public TWaitResult PushItem(T AItem, ref int AQueueSize)
		{
			TWaitResult result = TWaitResult.wrSignaled;
			result = System.Types.TypesInterface.TWaitResult.wrTimeout;
			return result;
		}

/* TThreadedQueue<T> */

/* TThreadedQueue<T> */

/* TThreadedQueue<T> */

/* TThreadedQueue<T> */
		public T PopItem()
		{
			T result = default(T);
			result = default(T);
			return result;
		}
		public T PopItem(ref int AQueueSize)
		{
			T result = default(T);
			result = default(T);
			return result;
		}
		public TWaitResult PopItem(ref int AQueueSize, ref T AItem)
		{
			TWaitResult result = TWaitResult.wrSignaled;
			result = System.Types.TypesInterface.TWaitResult.wrTimeout;
			return result;
		}
		public TWaitResult PopItem(ref T AItem)
		{
			TWaitResult result = TWaitResult.wrSignaled;
			result = System.Types.TypesInterface.TWaitResult.wrTimeout;
			return result;
		}

/* TThreadedQueue<T> */
		public void Grow(int ADelta)
		{
		}

/* TThreadedQueue<T> */
		public void DoShutDown()
		{
		}
		/*property QueueDepth : int read FQueueDepth;*/
		public int QueueDepth
		{
			get
			{
				return FQueueDepth;
			}
		}
		/*property PushTimeout : uint read FPushTimeout write FPushTimeout;*/
		public uint PushTimeout
		{
			get
			{
				return FPushTimeout;
			}
			set
			{
				FPushTimeout = value;
			}
		}
		/*property PopTimeout : uint read FPopTimeout write FPopTimeout;*/
		public uint PopTimeout
		{
			get
			{
				return FPopTimeout;
			}
			set
			{
				FPopTimeout = value;
			}
		}

		public TThreadedQueue() {}
	}	

	public class TArray : TObject
	{


/* TArray */

/* TArray */

/* TArray */
		public static void Sort<T> (ref T[] Values)
		{
		}
		public static void Sort<T> (ref T[] Values, global::System.Collections.Generic.IComparer<T> Comparer)
		{
		}
		public static void Sort<T> (ref T[] Values, global::System.Collections.Generic.IComparer<T> Comparer, int Index, int Count)
		{
		}

/* TArray */

/* TArray */

/* TArray */

/* TArray */
		public static bool BinarySearch<T> (T[] Values, T Item, out int FoundIndex)
		{
			FoundIndex = 0; //# clear out parameter
			bool result = false;

			FoundIndex = -1;
			result = false;
			return result;
		}
		public static bool BinarySearch<T> (T[] Values, T Item, out int FoundIndex, global::System.Collections.Generic.IComparer<T> Comparer)
		{
			FoundIndex = 0; //# clear out parameter
			bool result = false;

			FoundIndex = -1;
			result = false;
			return result;
		}
		public static bool BinarySearch<T> (T[] Values, T Item, out int FoundIndex, int Index, int Count)
		{
			FoundIndex = 0; //# clear out parameter
			bool result = false;

			FoundIndex = -1;
			result = false;
			return result;
		}
		public static bool BinarySearch<T> (T[] Values, T Item, out int FoundIndex, global::System.Collections.Generic.IComparer<T> Comparer, int Index, int Count)
		{
			FoundIndex = 0; //# clear out parameter
			bool result = false;

			FoundIndex = -1;
			result = false;
			return result;
		}

/* TArray */
		public static void Copy<T> (T[] Source, ref T[] Destination, int SourceIndex, int DestIndex, int Count)
		{
		}

/* TArray */
		public static T[] Concat<T> (T[][] Args)
		{
			T[] result = default;
			result = default;
			return result;
		}

		public TArray() {}
	}	
	public enum TCollectionNotification : byte {cnAdded,
                              cnRemoved,
                              cnExtracted };
public delegate void TCollectionNotifyEvent<T>(TObject Sender, T Item, TCollectionNotification Action);
	public enum TDictionaryOwnership : byte {doOwnsKeys,
                           doOwnsValues };
	
} // class CollectionsInterface


file class CollectionsImplementation
{

} // class CollectionsImplementation

}  // namespace Collections

}  // namespace Generics

}  // namespace System

