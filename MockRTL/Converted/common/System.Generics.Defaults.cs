using System;
using static System.Generics.Defaults.DefaultsImplementation;
using static System.Generics.Defaults.DefaultsInterface;
using static System.SystemInterface;

namespace System
{
namespace Generics
{

namespace Defaults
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


public class DefaultsInterface
{
	public interface IComparer<T> : IInterface
	{
		int Compare(T Left, T Right);
	}	
	public interface IEqualityComparer<T> : IInterface
	{
		bool Equals(T Left, T Right);
		int GetHashCode(T Value);
	}	

	abstract public class TComparer<T> : TInterfacedObject, IComparer<T>
	{


/* TComparer<T> */
		public static global::System.Collections.Generic.IComparer<T> Default()
		{
			global::System.Collections.Generic.IComparer<T> result = default;
			result = default;
			return result;
		}
		public static global::System.Collections.Generic.IComparer<T> Construct(TComparison<T> Comparison)
		{
			global::System.Collections.Generic.IComparer<T> result = default;
			result = default;
			return result;
		}
		abstract public int Compare(T Left, T Right);

		public TComparer() {}
	}	

	abstract public class TEqualityComparer<T> : TInterfacedObject, IEqualityComparer<T>
	{


/* TEqualityComparer<T> */
		public static global::System.Collections.Generic.IEqualityComparer<T> Default()
		{
			global::System.Collections.Generic.IEqualityComparer<T> result = default;
			result = default;
			return result;
		}
		public static global::System.Collections.Generic.IEqualityComparer<T> Construct(TEqualityComparison<T> EqualityComparison, THasher<T> Hasher)
		{
			global::System.Collections.Generic.IEqualityComparer<T> result = default;
			result = default;
			return result;
		}
		public static global::System.Collections.Generic.IEqualityComparer<T> Construct(TEqualityComparison<T> EqualityComparison)
		{
			global::System.Collections.Generic.IEqualityComparer<T> result = default;
			result = default;
			return result;
		}
		abstract public bool Equals(T Left, T Right)/*# reintroduce */;
		abstract public int GetHashCode(T Value)/*# reintroduce */;

		public TEqualityComparer() {}
	}	

	public class TDelegatedComparer<T> : TComparer<T>
	{
		private TComparison<T> FComparison;

/* TDelegatedComparer<T> */
		public TDelegatedComparer(TComparison<T> ACompare)
		{
			;
			FComparison = ACompare;
		}
		public override int Compare(T Left, T Right)
		{
			int result = 0;
			result = 0;
			return result;
		}

		public TDelegatedComparer() {}
	}	

	public class TDelegatedEqualityComparer<T> : TEqualityComparer<T>
	{
		private TEqualityComparison<T> FEquals;
		private THasher<T> FHash;

/* TDelegatedEqualityComparer<T> */
		public TDelegatedEqualityComparer(TEqualityComparison<T> AEquals, THasher<T> AGetHashCode)
		{
			;
			FEquals = AEquals;
			FHash = AGetHashCode;
		}
		public override bool Equals(T Left, T Right)
		{
			bool result = false;
			result = false;
			return result;
		}
		public override int GetHashCode(T Value)
		{
			int result = 0;
			result = 0;
			return result;
		}

		public TDelegatedEqualityComparer() {}
	}	

  /* The actual RTL uses a special non-reference-counted singleton base. */

	public class TSingletonImplementation : TInterfacedObject
	{


		public TSingletonImplementation() {}
	}	

	abstract public class TCustomComparer<T> : TSingletonImplementation, IComparer<T>, IEqualityComparer<T>
	{
		abstract public int Compare(T Left, T Right);
		abstract public bool Equals(T Left, T Right)/*# reintroduce */;
		abstract public int GetHashCode(T Value)/*# reintroduce */;

		public TCustomComparer() {}
	}	

	public class TStringComparer : TCustomComparer<string>
	{


/* TStringComparer */
		public static TStringComparer Ordinal()
		{
			TStringComparer result = default;
			result = default;
			return result;
		}
		public override int Compare(string Left, string Right)
		{
			int result = 0;
			result = 0;
			return result;
		}
		public override bool Equals(string Left, string Right)
		{
			bool result = false;
			result = false;
			return result;
		}
		public override int GetHashCode(string Value)
		{
			int result = 0;
			result = 0;
			return result;
		}

		public TStringComparer() {}
	}	/*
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
public delegate int TComparison<T>(T Left, T Right);
public delegate bool TEqualityComparison<T>(T Left, T Right);
public delegate int THasher<T>(T Value);
	
} // class DefaultsInterface


file class DefaultsImplementation
{

} // class DefaultsImplementation

}  // namespace Defaults

}  // namespace Generics

}  // namespace System

