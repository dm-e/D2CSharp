using System.Runtime.InteropServices;
using System;
using static System.SystemInterface;
using static System.Sysutils.SysutilsImplementation;
using static System.Sysutils.SysutilsInterface;

namespace System
{

namespace Sysutils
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

  This Delphi source file provides a declaration-oriented mock of selected
  System.SysUtils functionality required for source code translation.

  The file serves two purposes:
  - it provides symbols and routine signatures used while translating Delphi
    source code;
  - it provides the basis for generating the corresponding mock files
    in the supported target languages.

  The routines below intentionally contain no RTL implementation.  Functions
  return simple default values and procedures have empty bodies.
*/


public static class TStringHelper
{
	public static char GetChars(this string helped, int Index)
	{
		char result = '\0';
		return result;
	}
	public static int GetLength(this string helped)
	{
		int result = 0;
		return result;
	}
	public static string Create(char C, int Count)
	{
		string result = string.Empty;
		return result;
	}
	public static string Create(char[] Value, int StartIndex, int Length)
	{
		string result = string.Empty;
		return result;
	}
	public static string Create(char[] Value)
	{
		string result = string.Empty;
		return result;
	}
	public static int Compare(string StrA, string StrB)
	{
		int result = 0;
		return result;
	}
	public static int Compare(string StrA, string StrB, bool IgnoreCase)
	{
		int result = 0;
		return result;
	}
	public static int Compare(string StrA, int IndexA, string StrB, int IndexB, int Length)
	{
		int result = 0;
		return result;
	}
	public static int Compare(string StrA, int IndexA, string StrB, int IndexB, int Length, bool IgnoreCase)
	{
		int result = 0;
		return result;
	}
	public static int CompareOrdinal(string StrA, string StrB)
	{
		int result = 0;
		return result;
	}
	public static int CompareOrdinal(string StrA, int IndexA, string StrB, int IndexB, int Length)
	{
		int result = 0;
		return result;
	}
	public static int CompareText(string A, string B)
	{
		int result = 0;
		return result;
	}
	public static int CompareTo(this string helped, string StrB)
	{
		int result = 0;
		return result;
	}
	public static bool Contains(this string helped, string Value)
	{
		bool result = false;
		return result;
	}
	public static string Copy(string Str)
	{
		string result = string.Empty;
		return result;
	}
	public static void CopyTo(this string helped, int SourceIndex, ref char[] Destination, int DestinationIndex, int Count)
	{
	}
	public static int CountChar(this string helped, char C)
	{
		int result = 0;
		return result;
	}
	public static string DeQuotedString(this string helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string DeQuotedString(this string helped, char AQuoteChar)
	{
		string result = string.Empty;
		return result;
	}
	public static bool EndsText(string ASubText, string AText)
	{
		bool result = false;
		return result;
	}
	public static bool EndsWith(this string helped, string Value)
	{
		bool result = false;
		return result;
	}
	public static bool EndsWith(this string helped, string Value, bool IgnoreCase)
	{
		bool result = false;
		return result;
	}
	public static bool Equals(this string helped, string Value)
	{
		bool result = false;
		return result;
	}
	//# output of conflicting "Equals" class function suppressed
	public static string Format(string AFormat, params TVarRec[] Args)
	{
		string result = string.Empty;
		return result;
	}
	public static int GetHashCode(this string helped)
	{
		int result = 0;
		return result;
	}
	public static int IndexOf(this string helped, char Value)
	{
		int result = 0;
		return result;
	}
	public static int IndexOf(this string helped, string Value)
	{
		int result = 0;
		return result;
	}
	public static int IndexOf(this string helped, char Value, int StartIndex)
	{
		int result = 0;
		return result;
	}
	public static int IndexOf(this string helped, string Value, int StartIndex)
	{
		int result = 0;
		return result;
	}
	public static int IndexOf(this string helped, char Value, int StartIndex, int Count)
	{
		int result = 0;
		return result;
	}
	public static int IndexOf(this string helped, string Value, int StartIndex, int Count)
	{
		int result = 0;
		return result;
	}
	public static int IndexOfAny(this string helped, char[] AnyOf)
	{
		int result = 0;
		return result;
	}
	public static int IndexOfAny(this string helped, char[] AnyOf, int StartIndex)
	{
		int result = 0;
		return result;
	}
	public static int IndexOfAny(this string helped, char[] AnyOf, int StartIndex, int Count)
	{
		int result = 0;
		return result;
	}
	public static int IndexOfAnyUnquoted(this string helped, char[] AnyOf, char StartQuote, char EndQuote)
	{
		int result = 0;
		return result;
	}
	public static int IndexOfAnyUnquoted(this string helped, char[] AnyOf, char StartQuote, char EndQuote, int StartIndex)
	{
		int result = 0;
		return result;
	}
	public static int IndexOfAnyUnquoted(this string helped, char[] AnyOf, char StartQuote, char EndQuote, int StartIndex, int Count)
	{
		int result = 0;
		return result;
	}
	public static int IndexOfAnyUnquoted(this string helped, string[] AnyOf, char StartQuote, char EndQuote, int StartIndex, out int Matched)
	{
		Matched = 0; //# clear out parameter
		int result = 0;
		return result;
	}
	public static string Insert(this string helped, int StartIndex, string Value)
	{
		string result = string.Empty;
		return result;
	}
	public static bool IsDelimiter(this string helped, string Delimiters, int Index)
	{
		bool result = false;
		return result;
	}
	public static bool IsEmpty(this string helped)
	{
		bool result = false;
		return result;
	}
	public static bool IsNullOrEmpty(string Value)
	{
		bool result = false;
		return result;
	}
	public static bool IsNullOrWhiteSpace(string Value)
	{
		bool result = false;
		return result;
	}
	public static string Join(string Separator, params TVarRec[] Values)
	{
		string result = string.Empty;
		return result;
	}
	public static string Join(string Separator, string[] Values)
	{
		string result = string.Empty;
		return result;
	}
	public static string Join(string Separator, string[] Values, int StartIndex, int Count)
	{
		string result = string.Empty;
		return result;
	}
	public static int LastDelimiter(this string helped, string Delims)
	{
		int result = 0;
		return result;
	}
	public static int LastIndexOf(this string helped, char Value)
	{
		int result = 0;
		return result;
	}
	public static int LastIndexOf(this string helped, string Value)
	{
		int result = 0;
		return result;
	}
	public static int LastIndexOf(this string helped, char Value, int StartIndex)
	{
		int result = 0;
		return result;
	}
	public static int LastIndexOf(this string helped, string Value, int StartIndex)
	{
		int result = 0;
		return result;
	}
	public static int LastIndexOf(this string helped, char Value, int StartIndex, int Count)
	{
		int result = 0;
		return result;
	}
	public static int LastIndexOf(this string helped, string Value, int StartIndex, int Count)
	{
		int result = 0;
		return result;
	}
	public static int LastIndexOfAny(this string helped, char[] AnyOf)
	{
		int result = 0;
		return result;
	}
	public static int LastIndexOfAny(this string helped, char[] AnyOf, int StartIndex)
	{
		int result = 0;
		return result;
	}
	public static int LastIndexOfAny(this string helped, char[] AnyOf, int StartIndex, int Count)
	{
		int result = 0;
		return result;
	}
	public static string PadLeft(this string helped, int TotalWidth)
	{
		string result = string.Empty;
		return result;
	}
	public static string PadLeft(this string helped, int TotalWidth, char PaddingChar)
	{
		string result = string.Empty;
		return result;
	}
	public static string PadRight(this string helped, int TotalWidth)
	{
		string result = string.Empty;
		return result;
	}
	public static string PadRight(this string helped, int TotalWidth, char PaddingChar)
	{
		string result = string.Empty;
		return result;
	}
	public static string Parse(int Value)
	{
		string result = string.Empty;
		return result;
	}
	public static string Parse(long Value)
	{
		string result = string.Empty;
		return result;
	}
	public static string Parse(bool Value)
	{
		string result = string.Empty;
		return result;
	}
	public static string Parse(double Value)
	{
		string result = string.Empty;
		return result;
	}
	public static string QuotedString(this string helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string QuotedString(this string helped, char AQuoteChar)
	{
		string result = string.Empty;
		return result;
	}
	public static string Remove(this string helped, int StartIndex)
	{
		string result = string.Empty;
		return result;
	}
	public static string Remove(this string helped, int StartIndex, int Count)
	{
		string result = string.Empty;
		return result;
	}
	public static string Replace(this string helped, char OldChar, char NewChar)
	{
		string result = string.Empty;
		return result;
	}
	public static string Replace(this string helped, char OldChar, char NewChar, TSet ReplaceFlags)
	{
		string result = string.Empty;
		return result;
	}
	public static string Replace(this string helped, string OldValue, string NewValue)
	{
		string result = string.Empty;
		return result;
	}
	public static string Replace(this string helped, string OldValue, string NewValue, TSet ReplaceFlags)
	{
		string result = string.Empty;
		return result;
	}
	public static string[] Split(this string helped, char[] Separator)
	{
		string[] result = null;
		return result;
	}
	public static string[] Split(this string helped, char[] Separator, int Count)
	{
		string[] result = null;
		return result;
	}
	public static string[] Split(this string helped, char[] Separator, TStringSplitOptions Options)
	{
		string[] result = null;
		return result;
	}
	public static string[] Split(this string helped, char[] Separator, int Count, TStringSplitOptions Options)
	{
		string[] result = null;
		return result;
	}
	public static string[] Split(this string helped, string[] Separator)
	{
		string[] result = null;
		return result;
	}
	public static string[] Split(this string helped, string[] Separator, int Count)
	{
		string[] result = null;
		return result;
	}
	public static string[] Split(this string helped, string[] Separator, TStringSplitOptions Options)
	{
		string[] result = null;
		return result;
	}
	public static string[] Split(this string helped, string[] Separator, int Count, TStringSplitOptions Options)
	{
		string[] result = null;
		return result;
	}
	public static string[] Split(this string helped, char[] Separator, char Quote)
	{
		string[] result = null;
		return result;
	}
	public static string[] Split(this string helped, char[] Separator, char QuoteStart, char QuoteEnd)
	{
		string[] result = null;
		return result;
	}
	public static string[] Split(this string helped, char[] Separator, char QuoteStart, char QuoteEnd, TStringSplitOptions Options)
	{
		string[] result = null;
		return result;
	}
	public static string[] Split(this string helped, char[] Separator, char QuoteStart, char QuoteEnd, int Count)
	{
		string[] result = null;
		return result;
	}
	public static string[] Split(this string helped, char[] Separator, char QuoteStart, char QuoteEnd, int Count, TStringSplitOptions Options)
	{
		string[] result = null;
		return result;
	}
	public static string[] Split(this string helped, string[] Separator, char Quote)
	{
		string[] result = null;
		return result;
	}
	public static string[] Split(this string helped, string[] Separator, char QuoteStart, char QuoteEnd)
	{
		string[] result = null;
		return result;
	}
	public static string[] Split(this string helped, string[] Separator, char QuoteStart, char QuoteEnd, TStringSplitOptions Options)
	{
		string[] result = null;
		return result;
	}
	public static string[] Split(this string helped, string[] Separator, char QuoteStart, char QuoteEnd, int Count)
	{
		string[] result = null;
		return result;
	}
	public static string[] Split(this string helped, string[] Separator, char QuoteStart, char QuoteEnd, int Count, TStringSplitOptions Options)
	{
		string[] result = null;
		return result;
	}
	public static bool StartsText(string ASubText, string AText)
	{
		bool result = false;
		return result;
	}
	public static bool StartsWith(this string helped, string Value)
	{
		bool result = false;
		return result;
	}
	public static bool StartsWith(this string helped, string Value, bool IgnoreCase)
	{
		bool result = false;
		return result;
	}
	public static string Substring(this string helped, int StartIndex)
	{
		string result = string.Empty;
		return result;
	}
	public static string Substring(this string helped, int StartIndex, int Length)
	{
		string result = string.Empty;
		return result;
	}
	public static bool ToBoolean(this string helped)
	{
		bool result = false;
		return result;
	}
	//# output of conflicting "ToBoolean" class function suppressed
	public static char[] ToCharArray(this string helped)
	{
		char[] result = null;
		return result;
	}
	public static char[] ToCharArray(this string helped, int StartIndex, int Length)
	{
		char[] result = null;
		return result;
	}
	public static double ToDouble(this string helped)
	{
		double result = 0.0D;
		return result;
	}
	//# output of conflicting "ToDouble" class function suppressed
	public static double ToExtended(this string helped)
	{
		double result = 0.0D;
		return result;
	}
	//# output of conflicting "ToExtended" class function suppressed
	public static long ToInt64(this string helped)
	{
		long result = 0;
		return result;
	}
	//# output of conflicting "ToInt64" class function suppressed
	public static int ToInteger(this string helped)
	{
		int result = 0;
		return result;
	}
	//# output of conflicting "ToInteger" class function suppressed
	public static float ToSingle(this string helped)
	{
		float result = 0.0F;
		return result;
	}
	//# output of conflicting "ToSingle" class function suppressed
	public static string ToLower(this string helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToLowerInvariant(this string helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToUpper(this string helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToUpperInvariant(this string helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string Trim(this string helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string Trim(this string helped, char[] TrimChars)
	{
		string result = string.Empty;
		return result;
	}
	public static string TrimEnd(this string helped, char[] TrimChars)
	{
		string result = string.Empty;
		return result;
	}
	public static string TrimLeft(this string helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string TrimLeft(this string helped, char[] TrimChars)
	{
		string result = string.Empty;
		return result;
	}
	public static string TrimRight(this string helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string TrimRight(this string helped, char[] TrimChars)
	{
		string result = string.Empty;
		return result;
	}
	public static string TrimStart(this string helped, char[] TrimChars)
	{
		string result = string.Empty;
		return result;
	}
	public static string UpperCase(string S)
	{
		string result = string.Empty;
		return result;
	}
	/*property Chars [Index: integer]: char read GetChars;*/
	public static char ReadPropertyChars(this string helped, int Index) { return GetChars(helped, Index);}
	/*property Length : int read GetLength;*/
	public static int ReadPropertyLength(this string helped) { return GetLength(helped);}
}

public static class TBooleanHelper
{
	public static bool Parse(string S)
	{
		bool result = false;
		return result;
	}
	public static bool TryToParse(string S, out bool Value)
	{
		Value = false; //# clear out parameter
		bool result = false;
		return result;
	}
	public static int Size()
	{
		int result = 0;
		return result;
	}
	public static int ToInteger(this bool helped)
	{
		int result = 0;
		return result;
	}
	public static string ToString(this bool helped)
	{
		string result = string.Empty;
		return result;
	}
}

public static class TByteBoolHelper
{
	public static bool Parse(string S)
	{
		bool result = false;
		return result;
	}
	public static bool TryToParse(string S, out bool Value)
	{
		Value = false; //# clear out parameter
		bool result = false;
		return result;
	}
	public static int Size()
	{
		int result = 0;
		return result;
	}
	public static int ToInteger(this bool helped)
	{
		int result = 0;
		return result;
	}
	public static string ToString(this bool helped)
	{
		string result = string.Empty;
		return result;
	}
}

public static class TWordBoolHelper
{
	public static bool Parse(string S)
	{
		bool result = false;
		return result;
	}
	public static bool TryToParse(string S, out bool Value)
	{
		Value = false; //# clear out parameter
		bool result = false;
		return result;
	}
	public static int Size()
	{
		int result = 0;
		return result;
	}
	public static int ToInteger(this bool helped)
	{
		int result = 0;
		return result;
	}
	public static string ToString(this bool helped)
	{
		string result = string.Empty;
		return result;
	}
}

public static class TLongBoolHelper
{
	public static int Parse(string S)
	{
		int result = 0;
		return result;
	}
	public static bool TryToParse(string S, out int Value)
	{
		Value = 0; //# clear out parameter
		bool result = false;
		return result;
	}
	public static int Size()
	{
		int result = 0;
		return result;
	}
	public static int ToInteger(this int helped)
	{
		int result = 0;
		return result;
	}
	public static string ToString(this int helped)
	{
		string result = string.Empty;
		return result;
	}
}

public static class TShortIntHelper
{
	public static sbyte Parse(string S)
	{
		sbyte result = 0;
		return result;
	}
	public static bool TryParse(string S, out sbyte Value)
	{
		Value = 0; //# clear out parameter
		bool result = false;
		return result;
	}
	public static int Size()
	{
		int result = 0;
		return result;
	}
	public static bool ToBoolean(this sbyte helped)
	{
		bool result = false;
		return result;
	}
	public static float ToSingle(this sbyte helped)
	{
		float result = 0.0F;
		return result;
	}
	public static double ToDouble(this sbyte helped)
	{
		double result = 0.0D;
		return result;
	}
	public static double ToExtended(this sbyte helped)
	{
		double result = 0.0D;
		return result;
	}
	public static string ToHexString(this sbyte helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToHexString(this sbyte helped, int MinDigits)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToString(this sbyte helped)
	{
		string result = string.Empty;
		return result;
	}
}

public static class TByteHelper
{
	public static byte Parse(string S)
	{
		byte result = 0;
		return result;
	}
	public static bool TryParse(string S, out byte Value)
	{
		Value = 0; //# clear out parameter
		bool result = false;
		return result;
	}
	public static int Size()
	{
		int result = 0;
		return result;
	}
	public static bool ToBoolean(this byte helped)
	{
		bool result = false;
		return result;
	}
	public static float ToSingle(this byte helped)
	{
		float result = 0.0F;
		return result;
	}
	public static double ToDouble(this byte helped)
	{
		double result = 0.0D;
		return result;
	}
	public static double ToExtended(this byte helped)
	{
		double result = 0.0D;
		return result;
	}
	public static string ToHexString(this byte helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToHexString(this byte helped, int MinDigits)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToString(this byte helped)
	{
		string result = string.Empty;
		return result;
	}
}

public static class TSmallIntHelper
{
	public static short Parse(string S)
	{
		short result = 0;
		return result;
	}
	public static bool TryParse(string S, out short Value)
	{
		Value = 0; //# clear out parameter
		bool result = false;
		return result;
	}
	public static int Size()
	{
		int result = 0;
		return result;
	}
	public static bool ToBoolean(this short helped)
	{
		bool result = false;
		return result;
	}
	public static float ToSingle(this short helped)
	{
		float result = 0.0F;
		return result;
	}
	public static double ToDouble(this short helped)
	{
		double result = 0.0D;
		return result;
	}
	public static double ToExtended(this short helped)
	{
		double result = 0.0D;
		return result;
	}
	public static string ToHexString(this short helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToHexString(this short helped, int MinDigits)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToString(this short helped)
	{
		string result = string.Empty;
		return result;
	}
}

public static class TWordHelper
{
	public static ushort Parse(string S)
	{
		ushort result = 0;
		return result;
	}
	public static bool TryParse(string S, out ushort Value)
	{
		Value = 0; //# clear out parameter
		bool result = false;
		return result;
	}
	public static int Size()
	{
		int result = 0;
		return result;
	}
	public static bool ToBoolean(this ushort helped)
	{
		bool result = false;
		return result;
	}
	public static float ToSingle(this ushort helped)
	{
		float result = 0.0F;
		return result;
	}
	public static double ToDouble(this ushort helped)
	{
		double result = 0.0D;
		return result;
	}
	public static double ToExtended(this ushort helped)
	{
		double result = 0.0D;
		return result;
	}
	public static string ToHexString(this ushort helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToHexString(this ushort helped, int MinDigits)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToString(this ushort helped)
	{
		string result = string.Empty;
		return result;
	}
}

public static class TIntegerHelper
{
	public static int Parse(string S)
	{
		int result = 0;
		return result;
	}
	public static bool TryParse(string S, out int Value)
	{
		Value = 0; //# clear out parameter
		bool result = false;
		return result;
	}
	public static int Size()
	{
		int result = 0;
		return result;
	}
	public static bool ToBoolean(this int helped)
	{
		bool result = false;
		return result;
	}
	public static float ToSingle(this int helped)
	{
		float result = 0.0F;
		return result;
	}
	public static double ToDouble(this int helped)
	{
		double result = 0.0D;
		return result;
	}
	public static double ToExtended(this int helped)
	{
		double result = 0.0D;
		return result;
	}
	public static string ToHexString(this int helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToHexString(this int helped, int MinDigits)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToString(this int helped)
	{
		string result = string.Empty;
		return result;
	}
}

public static class TCardinalHelper
{
	public static uint Parse(string S)
	{
		uint result = 0;
		return result;
	}
	public static bool TryParse(string S, out uint Value)
	{
		Value = 0; //# clear out parameter
		bool result = false;
		return result;
	}
	public static int Size()
	{
		int result = 0;
		return result;
	}
	public static bool ToBoolean(this uint helped)
	{
		bool result = false;
		return result;
	}
	public static float ToSingle(this uint helped)
	{
		float result = 0.0F;
		return result;
	}
	public static double ToDouble(this uint helped)
	{
		double result = 0.0D;
		return result;
	}
	public static double ToExtended(this uint helped)
	{
		double result = 0.0D;
		return result;
	}
	public static string ToHexString(this uint helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToHexString(this uint helped, int MinDigits)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToString(this uint helped)
	{
		string result = string.Empty;
		return result;
	}
}

public static class TInt64Helper
{
	public static long Parse(string S)
	{
		long result = 0;
		return result;
	}
	public static bool TryParse(string S, out long Value)
	{
		Value = 0; //# clear out parameter
		bool result = false;
		return result;
	}
	public static int Size()
	{
		int result = 0;
		return result;
	}
	public static bool ToBoolean(this long helped)
	{
		bool result = false;
		return result;
	}
	public static float ToSingle(this long helped)
	{
		float result = 0.0F;
		return result;
	}
	public static double ToDouble(this long helped)
	{
		double result = 0.0D;
		return result;
	}
	public static double ToExtended(this long helped)
	{
		double result = 0.0D;
		return result;
	}
	public static string ToHexString(this long helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToHexString(this long helped, int MinDigits)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToString(this long helped)
	{
		string result = string.Empty;
		return result;
	}
}

public static class TUInt64Helper
{
	public static ulong Parse(string S)
	{
		ulong result = 0;
		return result;
	}
	public static bool TryParse(string S, out ulong Value)
	{
		Value = 0; //# clear out parameter
		bool result = false;
		return result;
	}
	public static int Size()
	{
		int result = 0;
		return result;
	}
	public static bool ToBoolean(this ulong helped)
	{
		bool result = false;
		return result;
	}
	public static float ToSingle(this ulong helped)
	{
		float result = 0.0F;
		return result;
	}
	public static double ToDouble(this ulong helped)
	{
		double result = 0.0D;
		return result;
	}
	public static double ToExtended(this ulong helped)
	{
		double result = 0.0D;
		return result;
	}
	public static string ToHexString(this ulong helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToHexString(this ulong helped, int MinDigits)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToString(this ulong helped)
	{
		string result = string.Empty;
		return result;
	}
}

public static class TSingleHelper
{
	public static float Parse(string S)
	{
		float result = 0.0F;
		return result;
	}
	public static bool TryParse(string S, out float Value)
	{
		Value = 0.0F; //# clear out parameter
		bool result = false;
		return result;
	}
	public static int Size()
	{
		int result = 0;
		return result;
	}
	public static void BuildUp(this float helped, bool SignFlag, ulong Mantissa, int Exponent)
	{
	}
	public static int Exponent(this float helped)
	{
		int result = 0;
		return result;
	}
	public static ulong Fraction(this float helped)
	{
		ulong result = 0;
		return result;
	}
	public static ulong Mantissa(this float helped)
	{
		ulong result = 0;
		return result;
	}
	public static TFloatSpecial SpecialType(this float helped)
	{
		TFloatSpecial result = TFloatSpecial.fsZero;
		return result;
	}
	public static bool IsNan(this float helped)
	{
		bool result = false;
		return result;
	}
	public static bool IsInfinity(this float helped)
	{
		bool result = false;
		return result;
	}
	public static bool IsNegativeInfinity(this float helped)
	{
		bool result = false;
		return result;
	}
	public static bool IsPositiveInfinity(this float helped)
	{
		bool result = false;
		return result;
	}
	public static string ToString(this float helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToString(this float helped, TFloatFormat Format, int Precision, int Digits)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToString(this float helped, TFloatFormat Format, int Precision, int Digits, TFormatSettings AFormatSettings)
	{
		string result = string.Empty;
		return result;
	}
}

public static class TDoubleHelper
{
	public static double Parse(string S)
	{
		double result = 0.0D;
		return result;
	}
	public static bool TryParse(string S, out double Value)
	{
		Value = 0.0D; //# clear out parameter
		bool result = false;
		return result;
	}
	public static int Size()
	{
		int result = 0;
		return result;
	}
	public static void BuildUp(this double helped, bool SignFlag, ulong Mantissa, int Exponent)
	{
	}
	public static int Exponent(this double helped)
	{
		int result = 0;
		return result;
	}
	public static ulong Fraction(this double helped)
	{
		ulong result = 0;
		return result;
	}
	public static ulong Mantissa(this double helped)
	{
		ulong result = 0;
		return result;
	}
	public static TFloatSpecial SpecialType(this double helped)
	{
		TFloatSpecial result = TFloatSpecial.fsZero;
		return result;
	}
	public static bool IsNan(this double helped)
	{
		bool result = false;
		return result;
	}
	public static bool IsInfinity(this double helped)
	{
		bool result = false;
		return result;
	}
	public static bool IsNegativeInfinity(this double helped)
	{
		bool result = false;
		return result;
	}
	public static bool IsPositiveInfinity(this double helped)
	{
		bool result = false;
		return result;
	}
	public static string ToString(this double helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToString(this double helped, TFloatFormat Format, int Precision, int Digits)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToString(this double helped, TFloatFormat Format, int Precision, int Digits, TFormatSettings AFormatSettings)
	{
		string result = string.Empty;
		return result;
	}
}

public static class TExtendedHelper
{
	public static double Parse(string S)
	{
		double result = 0.0D;
		return result;
	}
	public static bool TryParse(string S, out double Value)
	{
		Value = 0.0D; //# clear out parameter
		bool result = false;
		return result;
	}
	public static int Size()
	{
		int result = 0;
		return result;
	}
	public static void BuildUp(this double helped, bool SignFlag, ulong Mantissa, int Exponent)
	{
	}
	public static int Exponent(this double helped)
	{
		int result = 0;
		return result;
	}
	public static ulong Fraction(this double helped)
	{
		ulong result = 0;
		return result;
	}
	public static ulong Mantissa(this double helped)
	{
		ulong result = 0;
		return result;
	}
	public static TFloatSpecial SpecialType(this double helped)
	{
		TFloatSpecial result = TFloatSpecial.fsZero;
		return result;
	}
	public static bool IsNan(this double helped)
	{
		bool result = false;
		return result;
	}
	public static bool IsInfinity(this double helped)
	{
		bool result = false;
		return result;
	}
	public static bool IsNegativeInfinity(this double helped)
	{
		bool result = false;
		return result;
	}
	public static bool IsPositiveInfinity(this double helped)
	{
		bool result = false;
		return result;
	}
	public static string ToString(this double helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToString(this double helped, TFloatFormat Format, int Precision, int Digits)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToString(this double helped, TFloatFormat Format, int Precision, int Digits, TFormatSettings AFormatSettings)
	{
		string result = string.Empty;
		return result;
	}
}

public static class TCurrencyHelper
{
	public static Currency Parse(string S)
	{
		Currency result = 0.0M;
		return result;
	}
	public static bool TryParse(string S, out Currency Value)
	{
		Value = 0.0M; //# clear out parameter
		bool result = false;
		return result;
	}
	public static int Size()
	{
		int result = 0;
		return result;
	}
	public static string ToString(this Currency helped)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToString(this Currency helped, TFloatFormat Format, int Digits)
	{
		string result = string.Empty;
		return result;
	}
	public static string ToString(this Currency helped, TFloatFormat Format, int Digits, TFormatSettings AFormatSettings)
	{
		string result = string.Empty;
		return result;
	}
}

public static class TGUIDHelper
{
	public static Guid Create(string S)
	{
		Guid result = new Guid();
		return result;
	}
	public static Guid Create(byte[] B)
	{
		Guid result = new Guid();
		return result;
	}
	public static Guid Create(uint A, ushort B, ushort C, byte D, byte E, byte F, byte G, byte H, byte I, byte J, byte K)
	{
		Guid result = new Guid();
		return result;
	}
	public static Guid NewGuid()
	{
		Guid result = new Guid();
		return result;
	}
	public static byte[] ToByteArray(this ref Guid helped)
	{
		byte[] result = null;
		return result;
	}
	public static string ToString(this ref Guid helped)
	{
		string result = string.Empty;
		return result;
	}
}

public class SysutilsInterface
{

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct TFloatRec
	{
		public short Exponent;
		[MarshalAs(UnmanagedType.U1)]
		public bool Negative;
		public byte[] Digits;
		public static TFloatRec D2CCloneValue(TFloatRec value)
		{
			value.Digits = DelphiStaticArrayInfo.Create<byte>(new int[] { 0 }, new int[] { 21 }).Clone(value.Digits);
			return value;
		}
		public void CreateRecordMembers()
		{
			Digits = new byte[21/*# range 0..20*/];
		}
		public static TFloatRec CreateRecord()
		{
			TFloatRec tmp = new TFloatRec();
			tmp.CreateRecordMembers();
			return tmp;
		}
	}	

  /* Windows API compatibility types required by the public SysUtils records.
    These mirror the publicly documented FILETIME / WIN32_FIND_DATAW layout;
    they are dependencies of TSearchRec and TSymLinkRec, not SysUtils-owned API. */

	public struct TFileTime
	{
		public uint dwLowDateTime;
		public uint dwHighDateTime;
		public static TFileTime CreateRecord(){return new TFileTime();}
	}	

	public struct TSystemTime
	{
		public ushort wYear;
		public ushort wMonth;
		public ushort wDayOfWeek;
		public ushort wDay;
		public ushort wHour;
		public ushort wMinute;
		public ushort wSecond;
		public ushort wMilliseconds;
		public static TSystemTime CreateRecord(){return new TSystemTime();}
	}	

	public struct TWin32FindData
	{
		public uint dwFileAttributes;
		public TFileTime ftCreationTime;
		public TFileTime ftLastAccessTime;
		public TFileTime ftLastWriteTime;
		public uint nFileSizeHigh;
		public uint nFileSizeLow;
		public uint dwReserved0;
		public uint dwReserved1;
		public char[] cFileName;
		public char[] cAlternateFileName;
		public static TWin32FindData D2CCloneValue(TWin32FindData value)
		{
			value.cAlternateFileName = DelphiStaticArrayInfo.Create<char>(new int[] { 0 }, new int[] { 14 }).Clone(value.cAlternateFileName);
			value.cFileName = DelphiStaticArrayInfo.Create<char>(new int[] { 0 }, new int[] { 260 }).Clone(value.cFileName);
			return value;
		}
		public void CreateRecordMembers()
		{
			ftCreationTime = TFileTime.CreateRecord();
			ftLastAccessTime = TFileTime.CreateRecord();
			ftLastWriteTime = TFileTime.CreateRecord();
			cFileName = new char[260/*# range 0..259*/];
			cAlternateFileName = new char[14/*# range 0..13*/];
		}
		public static TWin32FindData CreateRecord()
		{
			TWin32FindData tmp = new TWin32FindData();
			tmp.CreateRecordMembers();
			return tmp;
		}
	}	

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct WordRec
	{
		public byte Lo;
		public byte Hi;
		public static WordRec CreateRecord(){return new WordRec();}
	}	

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct LongRec
	{
		public ushort Lo;
		public ushort Hi;
		public static LongRec CreateRecord(){return new LongRec();}
	}	

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct Int64Rec
	{
		public uint Lo;
		public uint Hi;
		public static Int64Rec CreateRecord(){return new Int64Rec();}
	}	

	public struct TOSVersion
	{
		public enum TArchitecture : byte {arIntelX86,
                    arIntelX64,
                    arARM32,
                    arARM64 };
		public enum TPlatform : byte {pfWindows,
                pfMacOS,
                pfiOS,
                pfAndroid,
                pfWinRT,
                pfLinux };



/* TOSVersion */
		private static System.Sysutils.SysutilsInterface.TArchitecture GetArchitecture()
		{
			System.Sysutils.SysutilsInterface.TArchitecture result = TArchitecture.arIntelX86;
			result = TArchitecture.arIntelX86;
			return result;
		}
		private static int GetBuild()
		{
			int result = 0;
			result = 0;
			return result;
		}
		private static int GetMajor()
		{
			int result = 0;
			result = 0;
			return result;
		}
		private static int GetMinor()
		{
			int result = 0;
			result = 0;
			return result;
		}
		private static string GetName()
		{
			string result = string.Empty;
			result = "";
			return result;
		}
		private static System.Sysutils.SysutilsInterface.TPlatform GetPlatform()
		{
			System.Sysutils.SysutilsInterface.TPlatform result = TPlatform.pfWindows;
			result = TPlatform.pfWindows;
			return result;
		}
		private static int GetServicePackMajor()
		{
			int result = 0;
			result = 0;
			return result;
		}
		private static int GetServicePackMinor()
		{
			int result = 0;
			result = 0;
			return result;
		}
		public static bool Check(int AMajor)
		{
			bool result = false;
			result = false;
			return result;
		}
		public static bool Check(int AMajor, int AMinor)
		{
			bool result = false;
			result = false;
			return result;
		}
		public static bool Check(int AMajor, int AMinor, int AServicePackMajor)
		{
			bool result = false;
			result = false;
			return result;
		}
		public static string ToString()
		{
			string result = string.Empty;
			result = "";
			return result;
		}
		/*property Architecture : TArchitecture read GetArchitecture;*/
		public static TArchitecture Architecture
		{
			get
			{
				return GetArchitecture();
			}
		}
		/*property Build : int read GetBuild;*/
		public static int Build
		{
			get
			{
				return GetBuild();
			}
		}
		/*property Major : int read GetMajor;*/
		public static int Major
		{
			get
			{
				return GetMajor();
			}
		}
		/*property Minor : int read GetMinor;*/
		public static int Minor
		{
			get
			{
				return GetMinor();
			}
		}
		/*property Name : string read GetName;*/
		public static string Name
		{
			get
			{
				return GetName();
			}
		}
		/*property Platform : TPlatform read GetPlatform;*/
		public static TPlatform Platform
		{
			get
			{
				return GetPlatform();
			}
		}
		/*property ServicePackMajor : int read GetServicePackMajor;*/
		public static int ServicePackMajor
		{
			get
			{
				return GetServicePackMajor();
			}
		}
		/*property ServicePackMinor : int read GetServicePackMinor;*/
		public static int ServicePackMinor
		{
			get
			{
				return GetServicePackMinor();
			}
		}
		public static TOSVersion CreateRecord(){return new TOSVersion();}
	}	

	public class TEncoding : TObject
	{
		private int GetCodePage()
		{
			int result = 0;
			result = 0;
			return result;
		}
		private string GetEncodingName()
		{
			string result = string.Empty;
			result = "";
			return result;
		}
		private bool GetIsSingleByte()
		{
			bool result = false;
			result = false;
			return result;
		}
		private string GetMIMEName()
		{
			string result = string.Empty;
			result = "";
			return result;
		}
		private static TEncoding GetANSI()
		{
			TEncoding result = default;
			result = default;
			return result;
		}
		private static TEncoding GetASCII()
		{
			TEncoding result = default;
			result = default;
			return result;
		}
		private static TEncoding GetBigEndianUnicode()
		{
			TEncoding result = default;
			result = default;
			return result;
		}
		private static TEncoding GetDefault()
		{
			TEncoding result = default;
			result = default;
			return result;
		}
		private static TEncoding GetUnicode()
		{
			TEncoding result = default;
			result = default;
			return result;
		}
		private static TEncoding GetUTF7()
		{
			TEncoding result = default;
			result = default;
			return result;
		}
		private static TEncoding GetUTF8()
		{
			TEncoding result = default;
			result = default;
			return result;
		}

/* TEncoding */
		public TEncoding()
		{
			;
		}
		public static byte[] Convert(TEncoding Source, TEncoding Destination, byte[] Bytes)
		{
			byte[] result = null;
			result = default;
			return result;
		}
		public static byte[] Convert(TEncoding Source, TEncoding Destination, byte[] Bytes, int StartIndex, int Count)
		{
			byte[] result = null;
			result = default;
			return result;
		}
		public static void FreeEncodings()
		{
		}
		public static int GetBufferEncoding(byte[] Buffer, ref TEncoding AEncoding)
		{
			int result = 0;
			result = 0;
			return result;
		}
		public static int GetBufferEncoding(byte[] Buffer, ref TEncoding AEncoding, TEncoding ADefaultEncoding)
		{
			int result = 0;
			result = 0;
			return result;
		}
		public static TEncoding GetEncoding(int CodePage)
		{
			TEncoding result = default;
			result = default;
			return result;
		}
		public static TEncoding GetEncoding(string EncodingName)
		{
			TEncoding result = default;
			result = default;
			return result;
		}
		public virtual TEncoding Clone()
		{
			TEncoding result = default;
			result = default;
			return result;
		}
		public virtual int GetByteCount(char[] Chars)
		{
			int result = 0;
			result = 0;
			return result;
		}
		public virtual int GetByteCount(char[] Chars, int CharIndex, int CharCount)
		{
			int result = 0;
			result = 0;
			return result;
		}
		public virtual int GetByteCount(string S)
		{
			int result = 0;
			result = 0;
			return result;
		}
		public virtual byte[] GetBytes(char[] Chars)
		{
			byte[] result = null;
			result = default;
			return result;
		}
		public virtual byte[] GetBytes(char[] Chars, int CharIndex, int CharCount)
		{
			byte[] result = null;
			result = default;
			return result;
		}
		public virtual byte[] GetBytes(string S)
		{
			byte[] result = null;
			result = default;
			return result;
		}
		public virtual int GetCharCount(byte[] Bytes)
		{
			int result = 0;
			result = 0;
			return result;
		}
		public virtual int GetCharCount(byte[] Bytes, int ByteIndex, int ByteCount)
		{
			int result = 0;
			result = 0;
			return result;
		}
		public virtual char[] GetChars(byte[] Bytes)
		{
			char[] result = null;
			result = default;
			return result;
		}
		public virtual char[] GetChars(byte[] Bytes, int ByteIndex, int ByteCount)
		{
			char[] result = null;
			result = default;
			return result;
		}
		public virtual int GetMaxByteCount(int CharCount)
		{
			int result = 0;
			result = 0;
			return result;
		}
		public virtual int GetMaxCharCount(int ByteCount)
		{
			int result = 0;
			result = 0;
			return result;
		}
		public virtual byte[] GetPreamble()
		{
			byte[] result = null;
			result = default;
			return result;
		}
		public virtual string GetString(byte[] Bytes)
		{
			string result = string.Empty;
			result = "";
			return result;
		}
		public virtual string GetString(byte[] Bytes, int ByteIndex, int ByteCount)
		{
			string result = string.Empty;
			result = "";
			return result;
		}
		public virtual bool IsBufferValid(byte[] Buffer)
		{
			bool result = false;
			result = false;
			return result;
		}
		public bool IsStandardEncoding()
		{
			bool result = false;
			result = false;
			return result;
		}
		/*property CodePage : int read GetCodePage;*/
		public int CodePage
		{
			get
			{
				return GetCodePage();
			}
		}
		/*property EncodingName : string read GetEncodingName;*/
		public string EncodingName
		{
			get
			{
				return GetEncodingName();
			}
		}
		/*property IsSingleByte : bool read GetIsSingleByte;*/
		public bool IsSingleByte
		{
			get
			{
				return GetIsSingleByte();
			}
		}
		/*property MIMEName : string read GetMIMEName;*/
		public string MIMEName
		{
			get
			{
				return GetMIMEName();
			}
		}
		/*property ANSI : TEncoding read GetANSI;*/
		public static TEncoding ANSI
		{
			get
			{
				return GetANSI();
			}
		}
		/*property ASCII : TEncoding read GetASCII;*/
		public static TEncoding ASCII
		{
			get
			{
				return GetASCII();
			}
		}
		/*property BigEndianUnicode : TEncoding read GetBigEndianUnicode;*/
		public static TEncoding BigEndianUnicode
		{
			get
			{
				return GetBigEndianUnicode();
			}
		}
		/*property Default : TEncoding read GetDefault;*/
		public static TEncoding Default
		{
			get
			{
				return GetDefault();
			}
		}
		/*property Unicode : TEncoding read GetUnicode;*/
		public static TEncoding Unicode
		{
			get
			{
				return GetUnicode();
			}
		}
		/*property UTF7 : TEncoding read GetUTF7;*/
		public static TEncoding UTF7
		{
			get
			{
				return GetUTF7();
			}
		}
		/*property UTF8 : TEncoding read GetUTF8;*/
		public static TEncoding UTF8
		{
			get
			{
				return GetUTF8();
			}
		}
	}	

	public class TMBCSEncoding : TEncoding
	{


		public TMBCSEncoding() {}
	}	

	public class TUnicodeEncoding : TEncoding
	{


		public TUnicodeEncoding() {}
	}	

	public class TBigEndianUnicodeEncoding : TUnicodeEncoding
	{


		public TBigEndianUnicodeEncoding() {}
	}	

	public class TUTF7Encoding : TEncoding
	{


		public TUTF7Encoding() {}
	}	

	public class TUTF8Encoding : TEncoding
	{


		public TUTF8Encoding() {}
	}	

	public class TStringBuilder : TObject
	{


/* TStringBuilder */
		private int GetCapacity()
		{
			int result = 0;
			result = 0;
			return result;
		}
		private void SetCapacity(int Value)
		{
		}
		private char GetChars(int Index)
		{
			char result = '\0';
			result = '\x00';
			return result;
		}
		private void SetChars(int Index, char Value)
		{
		}
		private int GetLength()
		{
			int result = 0;
			result = 0;
			return result;
		}
		private void SetLength(int Value)
		{
		}
		private int GetMaxCapacity()
		{
			int result = 0;
			result = 0;
			return result;
		}
		public TStringBuilder()
		{
		}
		public TStringBuilder(int ACapacity)
		{
		}
		public TStringBuilder(string Value)
		{
		}
		public TStringBuilder(int ACapacity, int AMaxCapacity)
		{
		}
		public TStringBuilder(string Value, int ACapacity)
		{
		}
		public TStringBuilder(string Value, int StartIndex, int ALength, int ACapacity)
		{
		}
		public TStringBuilder Append(bool Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Append(byte Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Append(char Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Append(Currency Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Append(double Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Append(short Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Append(int Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Append(long Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Append(TObject Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Append(sbyte Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Append(float Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Append(string Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Append(ulong Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Append(char Value, int RepeatCount)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Append(char[] Value, int StartIndex, int CharCount)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Append(string Value, int StartIndex, int Count = -1)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder AppendFormat(string AFormat, params TVarRec[] Args)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder AppendLine()
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder AppendLine(string Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public void Clear()
		{
		}
		public void CopyTo(int SourceIndex, ref char[] Destination, int DestinationIndex, int Count)
		{
		}
		public int EnsureCapacity(int Capacity)
		{
			int result = 0;
			result = 0;
			return result;
		}
		public bool Equals(TStringBuilder Value)/*# reintroduce */
		{
			bool result = false;
			result = false;
			return result;
		}
		public TStringBuilder Insert(int Index, bool Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Insert(int Index, byte Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Insert(int Index, char Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Insert(int Index, Currency Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Insert(int Index, double Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Insert(int Index, short Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Insert(int Index, int Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Insert(int Index, long Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Insert(int Index, TObject Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Insert(int Index, sbyte Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Insert(int Index, float Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Insert(int Index, string Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Insert(int Index, ulong Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Insert(int Index, char[] Value)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Remove(int StartIndex, int RemLength)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Replace(char OldChar, char NewChar)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Replace(string OldValue, string NewValue)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Replace(char OldChar, char NewChar, int StartIndex, int Count)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public TStringBuilder Replace(string OldValue, string NewValue, int StartIndex, int Count)
		{
			TStringBuilder result = default;
			result = this;
			return result;
		}
		public override string ToString()
		{
			string result = string.Empty;
			result = "";
			return result;
		}
		public string ToString(bool UpdateCapacity)/*# reintroduce */
		{
			string result = string.Empty;
			result = "";
			return result;
		}
		public string ToString(int StartIndex, int StrLength)/*# reintroduce */
		{
			string result = string.Empty;
			result = "";
			return result;
		}
		/*property Capacity : int read GetCapacity write SetCapacity;*/
		public int Capacity
		{
			get
			{
				return GetCapacity();
			}
			set
			{
				SetCapacity(value);
			}
		}
		/*property Chars [Index: integer]: char read GetChars write SetChars default ;*/
		public char ReadPropertyChars(int Index) { return GetChars(Index);}
		public void WritePropertyChars(int Index, char Value){SetChars(Index, Value);}
		public char this[int Index]
		{
			get
			{
				return GetChars(Index);
			}
			set
			{
				SetChars(Index, value);
			}
		}
		/*property Length : int read GetLength write SetLength;*/
		public int Length
		{
			get
			{
				return GetLength();
			}
			set
			{
				SetLength(value);
			}
		}
		/*property MaxCapacity : int read GetMaxCapacity;*/
		public int MaxCapacity
		{
			get
			{
				return GetMaxCapacity();
			}
		}
	}	

	public struct TFormatSettings
	{
		public struct TEraInfo
		{
			public string EraName;
			public int EraOffset;
			public TDateTime EraStart;
			public TDateTime EraEnd;
			public void CreateRecordMembers()
			{
				EraName = string.Empty;
				EraStart = new TDateTime();
				EraEnd = new TDateTime();
			}
			public static TEraInfo CreateRecord()
			{
				TEraInfo tmp = new TEraInfo();
				tmp.CreateRecordMembers();
				return tmp;
			}
		}		
		public byte CurrencyFormat;
		public byte NegCurrFormat;
		public char ThousandSeparator;
		public char DecimalSeparator;
		public byte CurrencyDecimals;
		public char DateSeparator;
		public char TimeSeparator;
		public char ListSeparator;
		public string CurrencyString;
		public string ShortDateFormat;
		public string LongDateFormat;
		public string TimeAMString;
		public string TimePMString;
		public string ShortTimeFormat;
		public string LongTimeFormat;
		public string[] ShortMonthNames;
		public string[] LongMonthNames;
		public string[] ShortDayNames;
		public string[] LongDayNames;
		public TEraInfo[] EraInfo;
		public ushort TwoDigitYearCenturyWindow;
		public string NormalizedLocaleName;
		public static TFormatSettings Create()
		{
			TFormatSettings result = TFormatSettings.CreateRecord();
			return result;
		}
		public static TFormatSettings Create(uint Locale)
		{
			TFormatSettings result = TFormatSettings.CreateRecord();
			return result;
		}
		public static TFormatSettings Create(string LocaleName)
		{
			TFormatSettings result = TFormatSettings.CreateRecord();
			return result;
		}
		public static TFormatSettings Invariant()
		{
			TFormatSettings result = TFormatSettings.CreateRecord();
			return result;
		}
		public int GetEraYearOffset(string Name)
		{
			int result = 0;
			return result;
		}
		public void CreateRecordMembers()
		{
			CurrencyString = string.Empty;
			ShortDateFormat = string.Empty;
			LongDateFormat = string.Empty;
			TimeAMString = string.Empty;
			TimePMString = string.Empty;
			ShortTimeFormat = string.Empty;
			LongTimeFormat = string.Empty;
			ShortMonthNames = new string[12/*# range 1..12*/];
			LongMonthNames = new string[12/*# range 1..12*/];
			ShortDayNames = new string[7/*# range 1..7*/];
			LongDayNames = new string[7/*# range 1..7*/];
			NormalizedLocaleName = string.Empty;
		}
		public static TFormatSettings CreateRecord()
		{
			TFormatSettings tmp = new TFormatSettings();
			tmp.CreateRecordMembers();
			return tmp;
		}
	}	

/* Additional System.SysUtils primitive type helpers. */

	public struct TSearchRec
	{
		private TDateTime GetCreationTime()
		{
			TDateTime result = new TDateTime();
			return result;
		}
		private TDateTime GetLastAccessTime()
		{
			TDateTime result = new TDateTime();
			return result;
		}
		private TDateTime GetTimeStamp()
		{
			TDateTime result = new TDateTime();
			return result;
		}
		public int Time;
		public long Size;
		public int Attr;
		public string Name;
		public int ExcludeAttr;
		public ulong FindHandle;
		public TWin32FindData FindData;
		/*property CreationTime : TDateTime read GetCreationTime;*/
		public TDateTime CreationTime
		{
			get
			{
				return GetCreationTime();
			}
		}
		/*property LastAccessTime : TDateTime read GetLastAccessTime;*/
		public TDateTime LastAccessTime
		{
			get
			{
				return GetLastAccessTime();
			}
		}
		/*property TimeStamp : TDateTime read GetTimeStamp;*/
		public TDateTime TimeStamp
		{
			get
			{
				return GetTimeStamp();
			}
		}
		public static TSearchRec D2CCloneValue(TSearchRec value)
		{
			value.FindData = TWin32FindData.D2CCloneValue(value.FindData);
			return value;
		}
		public void CreateRecordMembers()
		{
			Name = string.Empty;
			FindData = TWin32FindData.CreateRecord();
		}
		public static TSearchRec CreateRecord()
		{
			TSearchRec tmp = new TSearchRec();
			tmp.CreateRecordMembers();
			return tmp;
		}
	}	

	public struct TSymLinkRec
	{
		private TDateTime GetTimeStamp()
		{
			TDateTime result = new TDateTime();
			return result;
		}
		public string TargetName;
		public int Attr;
		public long Size;
		public TWin32FindData FindData;
		/*property TimeStamp : TDateTime read GetTimeStamp;*/
		public TDateTime TimeStamp
		{
			get
			{
				return GetTimeStamp();
			}
		}
		public static TSymLinkRec D2CCloneValue(TSymLinkRec value)
		{
			value.FindData = TWin32FindData.D2CCloneValue(value.FindData);
			return value;
		}
		public void CreateRecordMembers()
		{
			TargetName = string.Empty;
			FindData = TWin32FindData.CreateRecord();
		}
		public static TSymLinkRec CreateRecord()
		{
			TSymLinkRec tmp = new TSymLinkRec();
			tmp.CreateRecordMembers();
			return tmp;
		}
	}	

	public struct TDateTimeInfoRec
	{
		private TWin32FindData Data;
		private TDateTime GetCreationTime()
		{
			TDateTime result = new TDateTime();
			return result;
		}
		private TDateTime GetLastAccessTime()
		{
			TDateTime result = new TDateTime();
			return result;
		}
		private TDateTime GetTimeStamp()
		{
			TDateTime result = new TDateTime();
			return result;
		}
		/*property CreationTime : TDateTime read GetCreationTime;*/
		public TDateTime CreationTime
		{
			get
			{
				return GetCreationTime();
			}
		}
		/*property LastAccessTime : TDateTime read GetLastAccessTime;*/
		public TDateTime LastAccessTime
		{
			get
			{
				return GetLastAccessTime();
			}
		}
		/*property TimeStamp : TDateTime read GetTimeStamp;*/
		public TDateTime TimeStamp
		{
			get
			{
				return GetTimeStamp();
			}
		}
		public static TDateTimeInfoRec D2CCloneValue(TDateTimeInfoRec value)
		{
			value.Data = TWin32FindData.D2CCloneValue(value.Data);
			return value;
		}
		public void CreateRecordMembers()
		{
			Data = TWin32FindData.CreateRecord();
		}
		public static TDateTimeInfoRec CreateRecord()
		{
			TDateTimeInfoRec tmp = new TDateTimeInfoRec();
			tmp.CreateRecordMembers();
			return tmp;
		}
	}	

	public struct TTimeStamp
	{
		public int Time;
		public int Date;
		public static TTimeStamp CreateRecord(){return new TTimeStamp();}
	}	

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct TSysLocale
	{
		public uint DefaultLCID;
		public int PriLangID;
		public int SubLangID;
		[MarshalAs(UnmanagedType.U1)]
		public bool FarEast;
		[MarshalAs(UnmanagedType.U1)]
		public bool MiddleEast;
		public static TSysLocale CreateRecord(){return new TSysLocale();}
	}	

  /*
    Delphi exception declarations used as translation metadata.

    D2CSharp/Delphi2C# maps System.SysUtils.Exception to DException in C#.
    The Pascal declarations retain the Delphi names and inheritance hierarchy.
    The C# runtime implementation provides the .NET-specific DException base.
  */

	public class DException : TObject
	{
		private string FMessage = string.Empty;
		private int FHelpContext;
		private DException FInnerException;
		private Pointer FStackInfo;
		protected string GetStackTrace()
		{
			string result = string.Empty;
			return result;
		}
		protected void SetInnerException()
		{
		}
		protected void SetStackInfo(Pointer AStackInfo)
		{
		}
		public static void RaiseOuterException(DException E)
		{
		}
		public static void ThrowOuterException(DException E)
		{
		}
		public DException GetBaseException()
		{
			DException result = default;
			return result;
		}
		public override string ToString()
		{
			string result = string.Empty;
			return result;
		}
		public DException(string Msg)
		{
		}
		public DException(string Msg, params TVarRec[] Args)
		{
		}
		public DException(ulong Ident)
		{
		}
		public DException(Pointer<TResStringRec> ResStringRec)
		{
		}
		public DException(ulong Ident, params TVarRec[] Args)
		{
		}
		public DException(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args)
		{
		}
		public DException(string Msg, int AHelpContext)
		{
		}
		public DException(string Msg, TVarRec[] Args, int AHelpContext)
		{
		}
		public DException(ulong Ident, int AHelpContext)
		{
		}
		public DException(Pointer<TResStringRec> ResStringRec, int AHelpContext)
		{
		}
		public DException(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext)
		{
		}
		public DException(ulong Ident, TVarRec[] Args, int AHelpContext)
		{
		}
		/*property Message : string read FMessage write FMessage;*/
		public string Message
		{
			get
			{
				return FMessage;
			}
			set
			{
				FMessage = value;
			}
		}
		/*property HelpContext : int read FHelpContext write FHelpContext;*/
		public int HelpContext
		{
			get
			{
				return FHelpContext;
			}
			set
			{
				FHelpContext = value;
			}
		}
		/*property InnerException : DException read FInnerException;*/
		public DException InnerException
		{
			get
			{
				return FInnerException;
			}
		}
		/*property BaseException : DException read GetBaseException;*/
		public DException BaseException
		{
			get
			{
				return GetBaseException();
			}
		}
		/*property StackInfo : Pointer read FStackInfo;*/
		public Pointer StackInfo
		{
			get
			{
				return FStackInfo;
			}
		}
		/*property StackTrace : string read GetStackTrace;*/
		public string StackTrace
		{
			get
			{
				return GetStackTrace();
			}
		}
	}	

	public class EArgumentException : DException
	{


		public EArgumentException(string Msg) : base(Msg) {}
		public EArgumentException(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EArgumentException(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EArgumentException(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EArgumentException(ulong Ident) : base(Ident) {}
		public EArgumentException(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EArgumentException(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EArgumentException(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EArgumentException(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EArgumentException(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EArgumentException(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EArgumentException(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EArgumentOutOfRangeException : EArgumentException
	{


		public EArgumentOutOfRangeException(string Msg) : base(Msg) {}
		public EArgumentOutOfRangeException(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EArgumentOutOfRangeException(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EArgumentOutOfRangeException(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EArgumentOutOfRangeException(ulong Ident) : base(Ident) {}
		public EArgumentOutOfRangeException(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EArgumentOutOfRangeException(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EArgumentOutOfRangeException(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EArgumentOutOfRangeException(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EArgumentOutOfRangeException(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EArgumentOutOfRangeException(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EArgumentOutOfRangeException(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EArgumentNilException : EArgumentException
	{


		public EArgumentNilException(string Msg) : base(Msg) {}
		public EArgumentNilException(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EArgumentNilException(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EArgumentNilException(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EArgumentNilException(ulong Ident) : base(Ident) {}
		public EArgumentNilException(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EArgumentNilException(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EArgumentNilException(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EArgumentNilException(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EArgumentNilException(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EArgumentNilException(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EArgumentNilException(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EPathTooLongException : DException
	{


		public EPathTooLongException(string Msg) : base(Msg) {}
		public EPathTooLongException(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EPathTooLongException(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EPathTooLongException(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EPathTooLongException(ulong Ident) : base(Ident) {}
		public EPathTooLongException(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EPathTooLongException(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EPathTooLongException(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EPathTooLongException(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EPathTooLongException(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EPathTooLongException(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EPathTooLongException(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class ENotSupportedException : DException
	{


		public ENotSupportedException(string Msg) : base(Msg) {}
		public ENotSupportedException(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public ENotSupportedException(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public ENotSupportedException(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public ENotSupportedException(ulong Ident) : base(Ident) {}
		public ENotSupportedException(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public ENotSupportedException(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public ENotSupportedException(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public ENotSupportedException(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public ENotSupportedException(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public ENotSupportedException(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public ENotSupportedException(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EDirectoryNotFoundException : DException
	{


		public EDirectoryNotFoundException(string Msg) : base(Msg) {}
		public EDirectoryNotFoundException(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EDirectoryNotFoundException(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EDirectoryNotFoundException(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EDirectoryNotFoundException(ulong Ident) : base(Ident) {}
		public EDirectoryNotFoundException(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EDirectoryNotFoundException(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EDirectoryNotFoundException(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EDirectoryNotFoundException(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EDirectoryNotFoundException(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EDirectoryNotFoundException(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EDirectoryNotFoundException(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EFileNotFoundException : DException
	{


		public EFileNotFoundException(string Msg) : base(Msg) {}
		public EFileNotFoundException(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EFileNotFoundException(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EFileNotFoundException(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EFileNotFoundException(ulong Ident) : base(Ident) {}
		public EFileNotFoundException(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EFileNotFoundException(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EFileNotFoundException(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EFileNotFoundException(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EFileNotFoundException(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EFileNotFoundException(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EFileNotFoundException(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EPathNotFoundException : DException
	{


		public EPathNotFoundException(string Msg) : base(Msg) {}
		public EPathNotFoundException(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EPathNotFoundException(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EPathNotFoundException(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EPathNotFoundException(ulong Ident) : base(Ident) {}
		public EPathNotFoundException(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EPathNotFoundException(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EPathNotFoundException(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EPathNotFoundException(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EPathNotFoundException(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EPathNotFoundException(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EPathNotFoundException(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EInvalidOpException : DException
	{


		public EInvalidOpException(string Msg) : base(Msg) {}
		public EInvalidOpException(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EInvalidOpException(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EInvalidOpException(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EInvalidOpException(ulong Ident) : base(Ident) {}
		public EInvalidOpException(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EInvalidOpException(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EInvalidOpException(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EInvalidOpException(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EInvalidOpException(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EInvalidOpException(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EInvalidOpException(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class ENoConstructException : DException
	{


		public ENoConstructException(string Msg) : base(Msg) {}
		public ENoConstructException(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public ENoConstructException(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public ENoConstructException(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public ENoConstructException(ulong Ident) : base(Ident) {}
		public ENoConstructException(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public ENoConstructException(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public ENoConstructException(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public ENoConstructException(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public ENoConstructException(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public ENoConstructException(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public ENoConstructException(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EAbort : DException
	{


		public EAbort(string Msg) : base(Msg) {}
		public EAbort(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EAbort(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EAbort(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EAbort(ulong Ident) : base(Ident) {}
		public EAbort(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EAbort(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EAbort(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EAbort(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EAbort(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EAbort(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EAbort(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EAbstractError : DException
	{


		public EAbstractError(string Msg) : base(Msg) {}
		public EAbstractError(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EAbstractError(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EAbstractError(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EAbstractError(ulong Ident) : base(Ident) {}
		public EAbstractError(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EAbstractError(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EAbstractError(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EAbstractError(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EAbstractError(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EAbstractError(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EAbstractError(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EAssertionFailed : DException
	{


		public EAssertionFailed(string Msg) : base(Msg) {}
		public EAssertionFailed(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EAssertionFailed(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EAssertionFailed(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EAssertionFailed(ulong Ident) : base(Ident) {}
		public EAssertionFailed(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EAssertionFailed(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EAssertionFailed(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EAssertionFailed(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EAssertionFailed(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EAssertionFailed(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EAssertionFailed(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class ECFError : DException
	{


		public ECFError(string Msg) : base(Msg) {}
		public ECFError(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public ECFError(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public ECFError(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public ECFError(ulong Ident) : base(Ident) {}
		public ECFError(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public ECFError(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public ECFError(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public ECFError(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public ECFError(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public ECFError(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public ECFError(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EConvertError : DException
	{


		public EConvertError(string Msg) : base(Msg) {}
		public EConvertError(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EConvertError(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EConvertError(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EConvertError(ulong Ident) : base(Ident) {}
		public EConvertError(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EConvertError(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EConvertError(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EConvertError(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EConvertError(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EConvertError(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EConvertError(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EListError : DException
	{


		public EListError(string Msg) : base(Msg) {}
		public EListError(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EListError(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EListError(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EListError(ulong Ident) : base(Ident) {}
		public EListError(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EListError(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EListError(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EListError(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EListError(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EListError(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EListError(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EEncodingError : DException
	{


		public EEncodingError(string Msg) : base(Msg) {}
		public EEncodingError(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EEncodingError(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EEncodingError(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EEncodingError(ulong Ident) : base(Ident) {}
		public EEncodingError(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EEncodingError(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EEncodingError(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EEncodingError(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EEncodingError(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EEncodingError(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EEncodingError(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EIntfCastError : DException
	{


		public EIntfCastError(string Msg) : base(Msg) {}
		public EIntfCastError(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EIntfCastError(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EIntfCastError(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EIntfCastError(ulong Ident) : base(Ident) {}
		public EIntfCastError(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EIntfCastError(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EIntfCastError(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EIntfCastError(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EIntfCastError(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EIntfCastError(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EIntfCastError(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EInvalidCast : DException
	{


		public EInvalidCast(string Msg) : base(Msg) {}
		public EInvalidCast(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EInvalidCast(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EInvalidCast(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EInvalidCast(ulong Ident) : base(Ident) {}
		public EInvalidCast(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EInvalidCast(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EInvalidCast(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EInvalidCast(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EInvalidCast(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EInvalidCast(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EInvalidCast(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EInvalidContainer : DException
	{


		public EInvalidContainer(string Msg) : base(Msg) {}
		public EInvalidContainer(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EInvalidContainer(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EInvalidContainer(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EInvalidContainer(ulong Ident) : base(Ident) {}
		public EInvalidContainer(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EInvalidContainer(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EInvalidContainer(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EInvalidContainer(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EInvalidContainer(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EInvalidContainer(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EInvalidContainer(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EInvalidInsert : DException
	{


		public EInvalidInsert(string Msg) : base(Msg) {}
		public EInvalidInsert(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EInvalidInsert(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EInvalidInsert(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EInvalidInsert(ulong Ident) : base(Ident) {}
		public EInvalidInsert(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EInvalidInsert(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EInvalidInsert(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EInvalidInsert(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EInvalidInsert(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EInvalidInsert(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EInvalidInsert(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class ENotImplemented : DException
	{


		public ENotImplemented(string Msg) : base(Msg) {}
		public ENotImplemented(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public ENotImplemented(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public ENotImplemented(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public ENotImplemented(ulong Ident) : base(Ident) {}
		public ENotImplemented(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public ENotImplemented(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public ENotImplemented(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public ENotImplemented(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public ENotImplemented(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public ENotImplemented(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public ENotImplemented(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EObjectDisposed : DException
	{


		public EObjectDisposed(string Msg) : base(Msg) {}
		public EObjectDisposed(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EObjectDisposed(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EObjectDisposed(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EObjectDisposed(ulong Ident) : base(Ident) {}
		public EObjectDisposed(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EObjectDisposed(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EObjectDisposed(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EObjectDisposed(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EObjectDisposed(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EObjectDisposed(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EObjectDisposed(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EOperationCancelled : DException
	{


		public EOperationCancelled(string Msg) : base(Msg) {}
		public EOperationCancelled(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EOperationCancelled(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EOperationCancelled(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EOperationCancelled(ulong Ident) : base(Ident) {}
		public EOperationCancelled(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EOperationCancelled(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EOperationCancelled(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EOperationCancelled(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EOperationCancelled(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EOperationCancelled(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EOperationCancelled(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EPackageError : DException
	{


		public EPackageError(string Msg) : base(Msg) {}
		public EPackageError(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EPackageError(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EPackageError(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EPackageError(ulong Ident) : base(Ident) {}
		public EPackageError(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EPackageError(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EPackageError(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EPackageError(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EPackageError(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EPackageError(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EPackageError(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EProgrammerNotFound : DException
	{


		public EProgrammerNotFound(string Msg) : base(Msg) {}
		public EProgrammerNotFound(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EProgrammerNotFound(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EProgrammerNotFound(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EProgrammerNotFound(ulong Ident) : base(Ident) {}
		public EProgrammerNotFound(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EProgrammerNotFound(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EProgrammerNotFound(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EProgrammerNotFound(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EProgrammerNotFound(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EProgrammerNotFound(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EProgrammerNotFound(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EPropReadOnly : DException
	{


		public EPropReadOnly(string Msg) : base(Msg) {}
		public EPropReadOnly(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EPropReadOnly(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EPropReadOnly(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EPropReadOnly(ulong Ident) : base(Ident) {}
		public EPropReadOnly(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EPropReadOnly(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EPropReadOnly(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EPropReadOnly(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EPropReadOnly(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EPropReadOnly(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EPropReadOnly(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EPropWriteOnly : DException
	{


		public EPropWriteOnly(string Msg) : base(Msg) {}
		public EPropWriteOnly(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EPropWriteOnly(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EPropWriteOnly(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EPropWriteOnly(ulong Ident) : base(Ident) {}
		public EPropWriteOnly(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EPropWriteOnly(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EPropWriteOnly(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EPropWriteOnly(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EPropWriteOnly(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EPropWriteOnly(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EPropWriteOnly(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class ESafecallException : DException
	{


		public ESafecallException(string Msg) : base(Msg) {}
		public ESafecallException(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public ESafecallException(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public ESafecallException(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public ESafecallException(ulong Ident) : base(Ident) {}
		public ESafecallException(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public ESafecallException(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public ESafecallException(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public ESafecallException(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public ESafecallException(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public ESafecallException(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public ESafecallException(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EVariantError : DException
	{


		public EVariantError(string Msg) : base(Msg) {}
		public EVariantError(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EVariantError(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EVariantError(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EVariantError(ulong Ident) : base(Ident) {}
		public EVariantError(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EVariantError(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EVariantError(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EVariantError(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EVariantError(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EVariantError(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EVariantError(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EHeapException : DException
	{


		public EHeapException(string Msg) : base(Msg) {}
		public EHeapException(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EHeapException(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EHeapException(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EHeapException(ulong Ident) : base(Ident) {}
		public EHeapException(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EHeapException(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EHeapException(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EHeapException(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EHeapException(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EHeapException(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EHeapException(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EOutOfMemory : EHeapException
	{


		public EOutOfMemory(string Msg) : base(Msg) {}
		public EOutOfMemory(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EOutOfMemory(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EOutOfMemory(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EOutOfMemory(ulong Ident) : base(Ident) {}
		public EOutOfMemory(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EOutOfMemory(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EOutOfMemory(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EOutOfMemory(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EOutOfMemory(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EOutOfMemory(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EOutOfMemory(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EInvalidPointer : EHeapException
	{


		public EInvalidPointer(string Msg) : base(Msg) {}
		public EInvalidPointer(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EInvalidPointer(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EInvalidPointer(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EInvalidPointer(ulong Ident) : base(Ident) {}
		public EInvalidPointer(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EInvalidPointer(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EInvalidPointer(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EInvalidPointer(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EInvalidPointer(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EInvalidPointer(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EInvalidPointer(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EInOutError : DException
	{


		public EInOutError(string Msg) : base(Msg) {}
		public EInOutError(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EInOutError(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EInOutError(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EInOutError(ulong Ident) : base(Ident) {}
		public EInOutError(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EInOutError(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EInOutError(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EInOutError(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EInOutError(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EInOutError(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EInOutError(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EExternal : DException
	{


		public EExternal(string Msg) : base(Msg) {}
		public EExternal(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EExternal(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EExternal(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EExternal(ulong Ident) : base(Ident) {}
		public EExternal(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EExternal(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EExternal(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EExternal(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EExternal(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EExternal(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EExternal(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EExternalException : EExternal
	{


		public EExternalException(string Msg) : base(Msg) {}
		public EExternalException(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EExternalException(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EExternalException(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EExternalException(ulong Ident) : base(Ident) {}
		public EExternalException(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EExternalException(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EExternalException(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EExternalException(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EExternalException(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EExternalException(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EExternalException(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EAccessViolation : EExternal
	{


		public EAccessViolation(string Msg) : base(Msg) {}
		public EAccessViolation(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EAccessViolation(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EAccessViolation(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EAccessViolation(ulong Ident) : base(Ident) {}
		public EAccessViolation(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EAccessViolation(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EAccessViolation(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EAccessViolation(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EAccessViolation(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EAccessViolation(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EAccessViolation(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EControlC : EExternal
	{


		public EControlC(string Msg) : base(Msg) {}
		public EControlC(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EControlC(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EControlC(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EControlC(ulong Ident) : base(Ident) {}
		public EControlC(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EControlC(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EControlC(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EControlC(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EControlC(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EControlC(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EControlC(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EPrivilege : EExternal
	{


		public EPrivilege(string Msg) : base(Msg) {}
		public EPrivilege(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EPrivilege(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EPrivilege(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EPrivilege(ulong Ident) : base(Ident) {}
		public EPrivilege(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EPrivilege(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EPrivilege(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EPrivilege(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EPrivilege(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EPrivilege(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EPrivilege(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EStackOverflow : EExternal
	{


		public EStackOverflow(string Msg) : base(Msg) {}
		public EStackOverflow(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EStackOverflow(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EStackOverflow(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EStackOverflow(ulong Ident) : base(Ident) {}
		public EStackOverflow(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EStackOverflow(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EStackOverflow(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EStackOverflow(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EStackOverflow(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EStackOverflow(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EStackOverflow(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EIntError : EExternal
	{


		public EIntError(string Msg) : base(Msg) {}
		public EIntError(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EIntError(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EIntError(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EIntError(ulong Ident) : base(Ident) {}
		public EIntError(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EIntError(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EIntError(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EIntError(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EIntError(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EIntError(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EIntError(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EDivByZero : EIntError
	{


		public EDivByZero(string Msg) : base(Msg) {}
		public EDivByZero(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EDivByZero(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EDivByZero(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EDivByZero(ulong Ident) : base(Ident) {}
		public EDivByZero(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EDivByZero(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EDivByZero(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EDivByZero(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EDivByZero(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EDivByZero(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EDivByZero(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class ERangeError : EIntError
	{


		public ERangeError(string Msg) : base(Msg) {}
		public ERangeError(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public ERangeError(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public ERangeError(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public ERangeError(ulong Ident) : base(Ident) {}
		public ERangeError(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public ERangeError(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public ERangeError(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public ERangeError(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public ERangeError(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public ERangeError(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public ERangeError(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EIntOverflow : EIntError
	{


		public EIntOverflow(string Msg) : base(Msg) {}
		public EIntOverflow(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EIntOverflow(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EIntOverflow(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EIntOverflow(ulong Ident) : base(Ident) {}
		public EIntOverflow(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EIntOverflow(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EIntOverflow(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EIntOverflow(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EIntOverflow(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EIntOverflow(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EIntOverflow(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EMathError : EExternal
	{


		public EMathError(string Msg) : base(Msg) {}
		public EMathError(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EMathError(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EMathError(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EMathError(ulong Ident) : base(Ident) {}
		public EMathError(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EMathError(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EMathError(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EMathError(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EMathError(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EMathError(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EMathError(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EInvalidOp : EMathError
	{


		public EInvalidOp(string Msg) : base(Msg) {}
		public EInvalidOp(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EInvalidOp(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EInvalidOp(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EInvalidOp(ulong Ident) : base(Ident) {}
		public EInvalidOp(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EInvalidOp(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EInvalidOp(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EInvalidOp(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EInvalidOp(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EInvalidOp(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EInvalidOp(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EZeroDivide : EMathError
	{


		public EZeroDivide(string Msg) : base(Msg) {}
		public EZeroDivide(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EZeroDivide(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EZeroDivide(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EZeroDivide(ulong Ident) : base(Ident) {}
		public EZeroDivide(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EZeroDivide(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EZeroDivide(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EZeroDivide(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EZeroDivide(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EZeroDivide(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EZeroDivide(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EOverflow : EMathError
	{


		public EOverflow(string Msg) : base(Msg) {}
		public EOverflow(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EOverflow(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EOverflow(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EOverflow(ulong Ident) : base(Ident) {}
		public EOverflow(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EOverflow(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EOverflow(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EOverflow(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EOverflow(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EOverflow(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EOverflow(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EUnderflow : EMathError
	{


		public EUnderflow(string Msg) : base(Msg) {}
		public EUnderflow(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EUnderflow(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EUnderflow(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EUnderflow(ulong Ident) : base(Ident) {}
		public EUnderflow(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EUnderflow(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EUnderflow(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EUnderflow(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EUnderflow(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EUnderflow(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EUnderflow(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EOSError : DException
	{


		public EOSError(string Msg) : base(Msg) {}
		public EOSError(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EOSError(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EOSError(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EOSError(ulong Ident) : base(Ident) {}
		public EOSError(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EOSError(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EOSError(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EOSError(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EOSError(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EOSError(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EOSError(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EWin32Error : EOSError
	{


		public EWin32Error(string Msg) : base(Msg) {}
		public EWin32Error(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EWin32Error(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EWin32Error(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EWin32Error(ulong Ident) : base(Ident) {}
		public EWin32Error(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EWin32Error(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EWin32Error(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EWin32Error(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EWin32Error(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EWin32Error(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EWin32Error(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EMonitor : DException
	{


		public EMonitor(string Msg) : base(Msg) {}
		public EMonitor(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EMonitor(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EMonitor(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EMonitor(ulong Ident) : base(Ident) {}
		public EMonitor(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EMonitor(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EMonitor(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EMonitor(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EMonitor(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EMonitor(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EMonitor(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EMonitorLockException : EMonitor
	{


		public EMonitorLockException(string Msg) : base(Msg) {}
		public EMonitorLockException(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EMonitorLockException(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EMonitorLockException(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EMonitorLockException(ulong Ident) : base(Ident) {}
		public EMonitorLockException(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EMonitorLockException(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EMonitorLockException(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EMonitorLockException(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EMonitorLockException(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EMonitorLockException(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EMonitorLockException(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class ENoMonitorSupportException : EMonitor
	{


		public ENoMonitorSupportException(string Msg) : base(Msg) {}
		public ENoMonitorSupportException(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public ENoMonitorSupportException(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public ENoMonitorSupportException(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public ENoMonitorSupportException(ulong Ident) : base(Ident) {}
		public ENoMonitorSupportException(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public ENoMonitorSupportException(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public ENoMonitorSupportException(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public ENoMonitorSupportException(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public ENoMonitorSupportException(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public ENoMonitorSupportException(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public ENoMonitorSupportException(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	
  /*
    Days per month for normal years (False) and leap years (True).
    The second index follows the Delphi TDayTable range 1..12.
  *//*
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

  This Delphi source file provides a declaration-oriented mock of selected
  System.SysUtils functionality required for source code translation.

  The file serves two purposes:
  - it provides symbols and routine signatures used while translating Delphi
    source code;
  - it provides the basis for generating the corresponding mock files
    in the supported target languages.

  The routines below intentionally contain no RTL implementation.  Functions
  return simple default values and procedures have empty bodies.
*/
  /* File open modes */
	public const int fmOpenRead = 0x0000;
	public const int fmOpenWrite = 0x0001;
	public const int fmOpenReadWrite = 0x0002;
	public const int fmExclusive = 0x0004;
	public const int fmShareCompat = 0x0000;
	public const int fmShareExclusive = 0x0010;
	public const int fmShareDenyWrite = 0x0020;
	public const int fmShareDenyRead = 0x0030;
	public const int fmShareDenyNone = 0x0040;

  /* File attribute constants */
	public const int faInvalid = -1;
	public const int faReadOnly = 0x00000001;
	public const int faHidden = 0x00000002;
	public const int faSysFile = 0x00000004;
	public const int faVolumeID = 0x00000008;
	public const int faDirectory = 0x00000010;
	public const int faArchive = 0x00000020;
	public const int faNormal = 0x00000080;
	public const int faTemporary = 0x00000100;
	public const int faSymLink = 0x00000400;
	public const int faCompressed = 0x00000800;
	public const int faEncrypted = 0x00004000;
	public const int faVirtual = 0x00010000;
	public const int faAnyFile = 0x000001FF;
  /* Public dynamic-array aliases used throughout the Delphi RTL. */
  //TBytes = array of Byte;

  //TCharArray = array of Char;


  /* Number of days in the twelve months of a year. */


  /* Keep simple value types first so their translation can be verified
    independently from the special Exception handling. */
	public enum TFloatFormat : byte {ffGeneral,
                   ffExponent,
                   ffFixed,
                   ffNumber,
                   ffCurrency };
	public enum TReplaceFlag : byte {rfReplaceAll,
                   rfIgnoreCase };
	public enum TStringSplitOptions : byte {None,
                          ExcludeEmpty,
                          ExcludeLastEmpty };
	public enum TFilenameCaseMatch : byte {mkNone,
                         mkExactMatch,
                         mkSingleMatch,
                         mkAmbiguous };
	public enum TCmdLineSwitchType : byte {clstValueNextParam,
                         clstValueAppended };
	public enum TLocaleOptions : byte {loInvariantLocale,
                     loUserLocale };
	public enum TMbcsByteType : byte {mbSingleByte,
                    mbLeadByte,
                    mbTrailByte };
	public enum TFileSystemAttribute : byte {fsCaseSensitive,
                           fsCasePreserving,
                           fsLocal,
                           fsNetwork,
                           fsRemovable,
                           fsSymLink };
	public enum TFloatValue : byte {fvExtended,
                  fvCurrency };
	//#pragma pack (push, 1)

	//#pragma pack (pop)

	public enum TNameType : byte {ntContainsUnit,
                ntRequiresPackage,
                ntDcpBpiName };


  /* Callback/procedural types used by the public SysUtils package and
    termination APIs. */
public delegate void TProcedure();
public delegate void TProc();
public delegate void TProc<T>(T Arg1);
public delegate void TProc<T1, T2>(T1 Arg1, T2 Arg2);
public delegate void TProc<T1, T2, T3>(T1 Arg1, T2 Arg2, T3 Arg3);
public delegate void TProc<T1, T2, T3, T4>(T1 Arg1, T2 Arg2, T3 Arg3, T4 Arg4);
public delegate TResult TFunc<TResult>();
public delegate TResult TFunc<T, TResult>(T Arg1);
public delegate TResult TFunc<T1, T2, TResult>(T1 Arg1, T2 Arg2);
public delegate TResult TFunc<T1, T2, T3, TResult>(T1 Arg1, T2 Arg2, T3 Arg3);
public delegate TResult TFunc<T1, T2, T3, T4, TResult>(T1 Arg1, T2 Arg2, T3 Arg3, T4 Arg4);
public delegate bool TPredicate<T>(T Arg1);
public delegate bool TTerminateProc();
public delegate bool TValidatePackageProc(ulong Module);
public delegate void TPackageInfoProc(string Name, TNameType NameType, byte Flags, Pointer Param);
public delegate long TGrowCollectionFunc(long OldCapacity, long NewCount);
	public enum TUncertainState : byte {Maybe,
                      Yes,
                      No };
	//#pragma pack (push, 1)

	//#pragma pack (pop)

	//#pragma pack (push, 1)

	//#pragma pack (pop)

	//#pragma pack (push, 1)

	//#pragma pack (pop)

	//#pragma pack (push, 1)

	//#pragma pack (pop)

  /*
    Days per month for normal years (False) and leap years (True).
    The second index follows the Delphi TDayTable range 1..12.
  */
	public static readonly ushort[][] MonthDays = new ushort[2/*# boolean*/][]
	{
		new ushort[]{31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31}, new ushort[]{31, 29, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31}
	};
	public static TFormatSettings FormatSettings = TFormatSettings.CreateRecord();

  /* Legacy global formatting variables retained for compatibility with
    pre-TFormatSettings Delphi source and conditional-compilation branches. */
	public static char DecimalSeparator = '\0';
	public static char ThousandSeparator = '\0';
	public static string CurrencyString = string.Empty;
	public static byte CurrencyFormat = 0;
	public static TSysLocale SysLocale = TSysLocale.CreateRecord();
	public static TGrowCollectionFunc GrowCollectionFunc = default;

/* Integer conversion */
	public static string IntToStr(int Value)
	{
		string result = string.Empty;
		return result;
	}
	public static string IntToStr(long Value)
	{
		string result = string.Empty;
		return result;
	}
	public static string UIntToStr(uint Value)
	{
		string result = string.Empty;
		return result;
	}
	public static string UIntToStr(ulong Value)
	{
		string result = string.Empty;
		return result;
	}
	public static int StrToInt(string S)
	{
		int result = 0;
		return result;
	}
	public static int StrToIntDef(string S, int Default)
	{
		int result = 0;
		return result;
	}
	public static bool TryStrToInt(string S, out int Value)
	{
		Value = 0; //# clear out parameter
		bool result = false;
		return result;
	}
	public static long StrToInt64(string S)
	{
		long result = 0;
		return result;
	}
	public static long StrToInt64Def(string S, long Default)
	{
		long result = 0;
		return result;
	}
	public static bool TryStrToInt64(string S, out long Value)
	{
		Value = 0; //# clear out parameter
		bool result = false;
		return result;
	}
	public static uint StrToUInt(string S)
	{
		uint result = 0;
		return result;
	}
	public static uint StrToUIntDef(string S, uint Default)
	{
		uint result = 0;
		return result;
	}
	public static bool TryStrToUInt(string S, out uint Value)
	{
		Value = 0; //# clear out parameter
		bool result = false;
		return result;
	}
	public static ulong StrToUInt64(string S)
	{
		ulong result = 0;
		return result;
	}
	public static ulong StrToUInt64Def(string S, ulong Default)
	{
		ulong result = 0;
		return result;
	}
	public static bool TryStrToUInt64(string S, out ulong Value)
	{
		Value = 0; //# clear out parameter
		bool result = false;
		return result;
	}

/* Boolean conversion */
	public static string BoolToStr(bool B, bool UseBoolStrs = false)
	{
		string result = string.Empty;
		return result;
	}
	public static bool StrToBool(string S)
	{
		bool result = false;
		return result;
	}
	public static bool StrToBoolDef(string S, bool Default)
	{
		bool result = false;
		return result;
	}
	public static bool TryStrToBool(string S, out bool Value)
	{
		Value = false; //# clear out parameter
		bool result = false;
		return result;
	}

/* Hexadecimal conversion */
	public static string IntToHex(int Value, int Digits)
	{
		string result = string.Empty;
		return result;
	}
	public static string IntToHex(long Value, int Digits)
	{
		string result = string.Empty;
		return result;
	}
	public static string IntToHex(ulong Value, int Digits)
	{
		string result = string.Empty;
		return result;
	}
	public static string IntToHex(sbyte Value)
	{
		string result = string.Empty;
		return result;
	}
	public static string IntToHex(byte Value)
	{
		string result = string.Empty;
		return result;
	}
	public static string IntToHex(short Value)
	{
		string result = string.Empty;
		return result;
	}
	public static string IntToHex(ushort Value)
	{
		string result = string.Empty;
		return result;
	}
	public static string IntToHex(int Value)
	{
		string result = string.Empty;
		return result;
	}
	public static string IntToHex(uint Value)
	{
		string result = string.Empty;
		return result;
	}
	public static string IntToHex(long Value)
	{
		string result = string.Empty;
		return result;
	}
	public static string IntToHex(ulong Value)
	{
		string result = string.Empty;
		return result;
	}

/* Floating-point conversion */
	public static string FloatToStr(double Value)
	{
		string result = string.Empty;
		return result;
	}
	public static string FloatToStr(double Value, TFormatSettings FormatSettings)
	{
		string result = string.Empty;
		return result;
	}
	public static string FloatToStrF(double Value, TFloatFormat Format, int Precision, int Digits)
	{
		string result = string.Empty;
		return result;
	}
	public static string FloatToStrF(double Value, TFloatFormat Format, int Precision, int Digits, TFormatSettings FormatSettings)
	{
		string result = string.Empty;
		return result;
	}
	public static double StrToFloat(string S)
	{
		double result = 0.0D;
		return result;
	}
	public static double StrToFloat(string S, TFormatSettings FormatSettings)
	{
		double result = 0.0D;
		return result;
	}
	public static double StrToFloatDef(string S, double Default)
	{
		double result = 0.0D;
		return result;
	}
	public static double StrToFloatDef(string S, double Default, TFormatSettings FormatSettings)
	{
		double result = 0.0D;
		return result;
	}
	public static bool TryStrToFloat(string S, out double Value)
	{
		Value = 0.0D; //# clear out parameter
		bool result = false;
		return result;
	}
	public static bool TryStrToFloat(string S, out double Value, TFormatSettings FormatSettings)
	{
		Value = 0.0D; //# clear out parameter
		bool result = false;
		return result;
	}

/* Additional floating-point/currency conversion */
	public static void FloatToDecimal(ref TFloatRec Result, UntypedPointer Value, TFloatValue ValueType, int Precision, int Decimals)
	{
	}
	public static int FloatToText(PChar BufferArg, UntypedPointer Value, TFloatValue ValueType, TFloatFormat Format, int Precision, int Digits)
	{
		int result = 0;
		return result;
	}
	public static int FloatToText(PAnsiChar BufferArg, UntypedPointer Value, TFloatValue ValueType, TFloatFormat Format, int Precision, int Digits)
	{
		int result = 0;
		return result;
	}
	public static int FloatToText(PChar BufferArg, UntypedPointer Value, TFloatValue ValueType, TFloatFormat Format, int Precision, int Digits, TFormatSettings AFormatSettings)
	{
		int result = 0;
		return result;
	}
	public static int FloatToText(PAnsiChar BufferArg, UntypedPointer Value, TFloatValue ValueType, TFloatFormat Format, int Precision, int Digits, TFormatSettings AFormatSettings)
	{
		int result = 0;
		return result;
	}
	public static int FloatToTextFmt(PAnsiChar Buf, UntypedPointer Value, TFloatValue ValueType, PAnsiChar Format)
	{
		int result = 0;
		return result;
	}
	public static int FloatToTextFmt(PAnsiChar Buf, UntypedPointer Value, TFloatValue ValueType, PAnsiChar Format, TFormatSettings AFormatSettings)
	{
		int result = 0;
		return result;
	}
	public static int FloatToTextFmt(PChar Buf, UntypedPointer Value, TFloatValue ValueType, PChar Format)
	{
		int result = 0;
		return result;
	}
	public static int FloatToTextFmt(PChar Buf, UntypedPointer Value, TFloatValue ValueType, PChar Format, TFormatSettings AFormatSettings)
	{
		int result = 0;
		return result;
	}
	public static bool TextToFloat(PChar Buffer, UntypedPointer Value, TFloatValue ValueType)
	{
		bool result = false;
		return result;
	}
	public static bool TextToFloat(PChar Buffer, UntypedPointer Value, TFloatValue ValueType, TFormatSettings AFormatSettings)
	{
		bool result = false;
		return result;
	}
	public static bool TextToFloat(PAnsiChar Buffer, UntypedPointer Value, TFloatValue ValueType)
	{
		bool result = false;
		return result;
	}
	public static bool TextToFloat(PAnsiChar Buffer, UntypedPointer Value, TFloatValue ValueType, TFormatSettings AFormatSettings)
	{
		bool result = false;
		return result;
	}
	//# output of equivalent "TextToFloat" function suppressed
	//# output of equivalent "TextToFloat" function suppressed
	public static bool TextToFloat(string S, ref double Value)
	{
		bool result = false;
		return result;
	}
	public static bool TextToFloat(string S, ref double Value, TFormatSettings AFormatSettings)
	{
		bool result = false;
		return result;
	}
	public static bool TextToFloat(string S, ref Currency Value)
	{
		bool result = false;
		return result;
	}
	public static bool TextToFloat(string S, ref Currency Value, TFormatSettings AFormatSettings)
	{
		bool result = false;
		return result;
	}
	public static Currency FloatToCurr(double Value)
	{
		Currency result = 0.0M;
		return result;
	}
	public static bool TryFloatToCurr(double Value, out Currency AResult)
	{
		AResult = 0.0M; //# clear out parameter
		bool result = false;
		return result;
	}

/* Currency conversion */
	public static string CurrToStr(Currency Value)
	{
		string result = string.Empty;
		return result;
	}
	public static string CurrToStr(Currency Value, TFormatSettings FormatSettings)
	{
		string result = string.Empty;
		return result;
	}
	public static string CurrToStrF(Currency Value, TFloatFormat Format, int Digits)
	{
		string result = string.Empty;
		return result;
	}
	public static string CurrToStrF(Currency Value, TFloatFormat Format, int Digits, TFormatSettings AFormatSettings)
	{
		string result = string.Empty;
		return result;
	}
	public static Currency StrToCurr(string S)
	{
		Currency result = 0.0M;
		return result;
	}
	public static Currency StrToCurr(string S, TFormatSettings FormatSettings)
	{
		Currency result = 0.0M;
		return result;
	}
	public static Currency StrToCurrDef(string S, Currency Default)
	{
		Currency result = 0.0M;
		return result;
	}
	public static Currency StrToCurrDef(string S, Currency Default, TFormatSettings FormatSettings)
	{
		Currency result = 0.0M;
		return result;
	}
	public static bool TryStrToCurr(string S, out Currency Value)
	{
		Value = 0.0M; //# clear out parameter
		bool result = false;
		return result;
	}
	public static bool TryStrToCurr(string S, out Currency Value, TFormatSettings FormatSettings)
	{
		Value = 0.0M; //# clear out parameter
		bool result = false;
		return result;
	}
	public static string FormatFloat(string Format, double Value)
	{
		string result = string.Empty;
		return result;
	}
	public static string FormatFloat(string Format, double Value, TFormatSettings AFormatSettings)
	{
		string result = string.Empty;
		return result;
	}
	public static string FormatCurr(string Format, Currency Value)
	{
		string result = string.Empty;
		return result;
	}
	public static string FormatCurr(string Format, Currency Value, TFormatSettings AFormatSettings)
	{
		string result = string.Empty;
		return result;
	}

/* Date and time construction */
	public static TDateTime EncodeDate(ushort Year, ushort Month, ushort Day)
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static bool TryEncodeDate(ushort Year, ushort Month, ushort Day, out TDateTime Date)
	{
		Date = new TDateTime(); //# clear out parameter
		bool result = false;
		return result;
	}
	public static void DecodeDate(TDateTime DateTime, out ushort Year, out ushort Month, out ushort Day)
	{
		Year = 0; //# clear out parameter
		Month = 0; //# clear out parameter
		Day = 0; //# clear out parameter
	}
	public static bool DecodeDateFully(TDateTime DateTime, ref ushort Year, ref ushort Month, ref ushort Day, ref ushort DOW)
	{
		bool result = false;
		return result;
	}
	public static TTimeStamp DateTimeToTimeStamp(TDateTime DateTime)
	{
		TTimeStamp result = TTimeStamp.CreateRecord();
		return result;
	}
	public static TDateTime TimeStampToDateTime(TTimeStamp TimeStamp)
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static TTimeStamp MSecsToTimeStamp(long MSecs)
	{
		TTimeStamp result = TTimeStamp.CreateRecord();
		return result;
	}
	public static long TimeStampToMSecs(TTimeStamp TimeStamp)
	{
		long result = 0;
		return result;
	}
	public static TDateTime FloatToDateTime(double Value)
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static bool TryFloatToDateTime(double Value, out TDateTime AResult)
	{
		AResult = new TDateTime(); //# clear out parameter
		bool result = false;
		return result;
	}
	public static TDateTime EncodeTime(ushort Hour, ushort Min, ushort Sec, ushort MSec)
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static bool TryEncodeTime(ushort Hour, ushort Min, ushort Sec, ushort MSec, out TDateTime Time)
	{
		Time = new TDateTime(); //# clear out parameter
		bool result = false;
		return result;
	}
	public static void DecodeTime(TDateTime DateTime, out ushort Hour, out ushort Min, out ushort Sec, out ushort MSec)
	{
		Hour = 0; //# clear out parameter
		Min = 0; //# clear out parameter
		Sec = 0; //# clear out parameter
		MSec = 0; //# clear out parameter
	}
	public static void DateTimeToSystemTime(TDateTime DateTime, ref TSystemTime SystemTime)
	{
	}
	public static TDateTime SystemTimeToDateTime(TSystemTime SystemTime)
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static bool TrySystemTimeToDateTime(TSystemTime SystemTime, out TDateTime DateTime)
	{
		DateTime = new TDateTime(); //# clear out parameter
		bool result = false;
		return result;
	}
	public static TDateTime Date()
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static TDateTime Time()
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static TDateTime Now()
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static ushort DayOfWeek(TDateTime DateTime)
	{
		ushort result = 0;
		return result;
	}
	public static bool IsLeapYear(ushort Year)
	{
		bool result = false;
		return result;
	}
	public static TDateTime GetTime()
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static ushort CurrentYear()
	{
		ushort result = 0;
		return result;
	}
	public static TDateTime IncMonth(TDateTime DateTime, int NumberOfMonths = 1)
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static void IncAMonth(ref ushort Year, ref ushort Month, ref ushort Day, int NumberOfMonths = 1)
	{
	}
	public static void ReplaceTime(ref TDateTime DateTime, TDateTime NewTime)
	{
	}
	public static void ReplaceDate(ref TDateTime DateTime, TDateTime NewDate)
	{
	}

/* Formatting */
	public static string Format(string Format, params TVarRec[] Args)
	{
		string result = string.Empty;
		return result;
	}
	public static string Format(string Format, TVarRec[] Args, TFormatSettings FormatSettings)
	{
		string result = string.Empty;
		return result;
	}
	public static uint FormatBuf(UntypedPointer Buffer, uint BufLen, UntypedPointer Format, uint FmtLen, params TVarRec[] Args)
	{
		uint result = 0;
		return result;
	}
	public static uint FormatBuf(PChar Buffer, uint BufLen, UntypedPointer Format, uint FmtLen, params TVarRec[] Args)
	{
		uint result = 0;
		return result;
	}
	public static uint FormatBuf(PChar Buffer, uint BufLen, UntypedPointer Format, uint FmtLen, TVarRec[] Args, TFormatSettings AFormatSettings)
	{
		uint result = 0;
		return result;
	}
	public static uint FormatBuf(ref string Buffer, uint BufLen, UntypedPointer Format, uint FmtLen, params TVarRec[] Args)
	{
		uint result = 0;
		return result;
	}
	public static uint FormatBuf(ref string Buffer, uint BufLen, UntypedPointer Format, uint FmtLen, TVarRec[] Args, TFormatSettings AFormatSettings)
	{
		uint result = 0;
		return result;
	}
	public static uint FormatBuf(UntypedPointer Buffer, uint BufLen, UntypedPointer Format, uint FmtLen, TVarRec[] Args, TFormatSettings AFormatSettings)
	{
		uint result = 0;
		return result;
	}
	public static string WideFormat(string Format, params TVarRec[] Args)
	{
		string result = string.Empty;
		return result;
	}
	public static string WideFormat(string Format, TVarRec[] Args, TFormatSettings AFormatSettings)
	{
		string result = string.Empty;
		return result;
	}
	public static void WideFmtStr(ref string Result, string Format, params TVarRec[] Args)
	{
	}
	public static void WideFmtStr(ref string Result, string Format, TVarRec[] Args, TFormatSettings AFormatSettings)
	{
	}
	public static uint WideFormatBuf(UntypedPointer Buffer, uint BufLen, UntypedPointer Format, uint FmtLen, params TVarRec[] Args)
	{
		uint result = 0;
		return result;
	}
	public static uint WideFormatBuf(UntypedPointer Buffer, uint BufLen, UntypedPointer Format, uint FmtLen, TVarRec[] Args, TFormatSettings AFormatSettings)
	{
		uint result = 0;
		return result;
	}
	public static void FmtStr(ref string Result, string Format, params TVarRec[] Args)
	{
	}
	public static void FmtStr(ref string Result, string Format, TVarRec[] Args, TFormatSettings FormatSettings)
	{
	}

/* String helpers */
	public static int CompareStr(string S1, string S2)
	{
		int result = 0;
		return result;
	}
	public static int CompareStr(string S1, string S2, TLocaleOptions LocaleOptions)
	{
		int result = 0;
		return result;
	}
	public static int CompareText(string S1, string S2)
	{
		int result = 0;
		return result;
	}
	public static int CompareText(string S1, string S2, TLocaleOptions LocaleOptions)
	{
		int result = 0;
		return result;
	}
	public static bool SameStr(string S1, string S2)
	{
		bool result = false;
		return result;
	}
	public static bool SameStr(string S1, string S2, TLocaleOptions LocaleOptions)
	{
		bool result = false;
		return result;
	}
	public static bool SameText(string S1, string S2)
	{
		bool result = false;
		return result;
	}
	public static bool SameText(string S1, string S2, TLocaleOptions LocaleOptions)
	{
		bool result = false;
		return result;
	}
	public static string UpperCase(string S)
	{
		string result = string.Empty;
		return result;
	}
	public static string UpperCase(string S, TLocaleOptions LocaleOptions)
	{
		string result = string.Empty;
		return result;
	}
	public static string LowerCase(string S)
	{
		string result = string.Empty;
		return result;
	}
	public static string LowerCase(string S, TLocaleOptions LocaleOptions)
	{
		string result = string.Empty;
		return result;
	}
	public static string Trim(string S)
	{
		string result = string.Empty;
		return result;
	}
	public static string TrimLeft(string S)
	{
		string result = string.Empty;
		return result;
	}
	public static string TrimRight(string S)
	{
		string result = string.Empty;
		return result;
	}
	public static string QuotedStr(string S)
	{
		string result = string.Empty;
		return result;
	}
	public static string AnsiQuotedStr(string S, char Quote)
	{
		string result = string.Empty;
		return result;
	}
	public static string StringReplace(string S, string OldPattern, string NewPattern, TSet Flags)
	{
		string result = string.Empty;
		return result;
	}
	public static int FindDelimiter(string Delimiters, string S, int StartIdx = 1)
	{
		int result = 0;
		return result;
	}
	public static int AnsiPos(string Substr, string S)
	{
		int result = 0;
		return result;
	}
	public static string AnsiLowerCaseFileName(string S)
	{
		string result = string.Empty;
		return result;
	}
	public static string AnsiUpperCaseFileName(string S)
	{
		string result = string.Empty;
		return result;
	}
	public static int ByteLength(string S)
	{
		int result = 0;
		return result;
	}
	public static int ByteLength(AnsiString S)
	{
		int result = 0;
		return result;
	}
	public static int CharLength(string S, int Index)
	{
		int result = 0;
		return result;
	}
	public static int NextCharIndex(string S, int Index)
	{
		int result = 0;
		return result;
	}
	public static bool IsLeadChar(byte C)
	{
		bool result = false;
		return result;
	}
	public static bool IsLeadChar(byte C)
	{
		bool result = false;
		return result;
	}
	public static bool IsLeadChar(char C)
	{
		bool result = false;
		return result;
	}
	public static bool CharInSet(char C, TSet CharSet)
	{
		bool result = false;
		return result;
	}
	public static TMbcsByteType ByteType(AnsiString S, int Index)
	{
		TMbcsByteType result = TMbcsByteType.mbSingleByte;
		return result;
	}
	public static TMbcsByteType ByteType(string S, int Index)
	{
		TMbcsByteType result = TMbcsByteType.mbSingleByte;
		return result;
	}
	public static TMbcsByteType StrByteType(PAnsiChar Str, uint Index)
	{
		TMbcsByteType result = TMbcsByteType.mbSingleByte;
		return result;
	}
	public static TMbcsByteType StrByteType(PChar Str, uint Index)
	{
		TMbcsByteType result = TMbcsByteType.mbSingleByte;
		return result;
	}
	public static int CharToElementIndex(AnsiString S, int Index)
	{
		int result = 0;
		return result;
	}
	public static int CharToElementIndex(string S, int Index)
	{
		int result = 0;
		return result;
	}
	public static int ElementToCharIndex(AnsiString S, int Index)
	{
		int result = 0;
		return result;
	}
	public static int ElementToCharIndex(string S, int Index)
	{
		int result = 0;
		return result;
	}
	public static int ElementToCharLen(AnsiString S, int MaxLen)
	{
		int result = 0;
		return result;
	}
	public static int ElementToCharLen(string S, int MaxLen)
	{
		int result = 0;
		return result;
	}
	public static bool CompareMem(Pointer P1, Pointer P2, long Length)
	{
		bool result = false;
		return result;
	}
	public static int ByteToCharLen(string S, int MaxLen)
	{
		int result = 0;
		return result;
	}
	public static int CharToByteLen(string S, int MaxLen)
	{
		int result = 0;
		return result;
	}
	public static int ByteToCharIndex(string S, int Index)
	{
		int result = 0;
		return result;
	}
	public static int CharToByteIndex(string S, int Index)
	{
		int result = 0;
		return result;
	}
	public static int StrCharLength(PAnsiChar Str)
	{
		int result = 0;
		return result;
	}
	public static int StrCharLength(PChar Str)
	{
		int result = 0;
		return result;
	}
	public static PAnsiChar StrNextChar(PAnsiChar Str)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar StrNextChar(PChar Str)
	{
		PChar result = default;
		return result;
	}
	public static uint StrLen(PAnsiChar Str)
	{
		uint result = 0;
		return result;
	}
	public static uint StrLen(PChar Str)
	{
		uint result = 0;
		return result;
	}
	public static PAnsiChar StrEnd(PAnsiChar Str)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar StrEnd(PChar Str)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar StrMove(PAnsiChar Dest, PAnsiChar Source, uint Count)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar StrMove(PChar Dest, PChar Source, uint Count)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar StrECopy(PAnsiChar Dest, PAnsiChar Source)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar StrECopy(PChar Dest, PChar Source)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar StrLCat(PAnsiChar Dest, PAnsiChar Source, uint MaxLen)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar StrLCat(PChar Dest, PChar Source, uint MaxLen)
	{
		PChar result = default;
		return result;
	}
	public static void StrDispose(PAnsiChar Str)
	{
	}
	public static void StrDispose(PChar Str)
	{
	}
	public static PAnsiChar StrFmt(PAnsiChar Buffer, PAnsiChar Format, params TVarRec[] Args)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar StrFmt(PChar Buffer, PChar Format, params TVarRec[] Args)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar StrFmt(PAnsiChar Buffer, PAnsiChar Format, TVarRec[] Args, TFormatSettings AFormatSettings)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar StrFmt(PChar Buffer, PChar Format, TVarRec[] Args, TFormatSettings AFormatSettings)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar StrLFmt(PAnsiChar Buffer, uint MaxBufLen, PAnsiChar Format, params TVarRec[] Args)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar StrLFmt(PChar Buffer, uint MaxBufLen, PChar Format, params TVarRec[] Args)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar StrLFmt(PAnsiChar Buffer, uint MaxBufLen, PAnsiChar Format, TVarRec[] Args, TFormatSettings AFormatSettings)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar StrLFmt(PChar Buffer, uint MaxBufLen, PChar Format, TVarRec[] Args, TFormatSettings AFormatSettings)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar StrCopy(PAnsiChar Dest, PAnsiChar Source)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar StrCopy(PChar Dest, PChar Source)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar StrLCopy(PAnsiChar Dest, PAnsiChar Source, uint MaxLen)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar StrLCopy(PChar Dest, PChar Source, uint MaxLen)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar StrPCopy(PAnsiChar Dest, AnsiString Source)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar StrPCopy(PChar Dest, string Source)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar StrPLCopy(PAnsiChar Dest, AnsiString Source, uint MaxLen)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar StrPLCopy(PChar Dest, string Source, uint MaxLen)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar StrCat(PAnsiChar Dest, PAnsiChar Source)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar StrCat(PChar Dest, PChar Source)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar StrScan(PAnsiChar Str, byte Chr)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar StrScan(PChar Str, char Chr)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar StrRScan(PAnsiChar Str, byte Chr)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar StrRScan(PChar Str, char Chr)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar StrPos(PAnsiChar Str1, PAnsiChar Str2)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar StrPos(PChar Str1, PChar Str2)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar StrUpper(PAnsiChar Str)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar StrUpper(PChar Str)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar StrLower(PAnsiChar Str)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar StrLower(PChar Str)
	{
		PChar result = default;
		return result;
	}
	public static AnsiString StrPas(PAnsiChar Str)
	{
		AnsiString result = AnsiString.Empty;
		return result;
	}
	public static string StrPas(PChar Str)
	{
		string result = string.Empty;
		return result;
	}
	public static PAnsiChar StrNew(PAnsiChar Str)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar StrNew(PChar Str)
	{
		PChar result = default;
		return result;
	}
	public static uint StrBufSize(PAnsiChar Str)
	{
		uint result = 0;
		return result;
	}
	public static uint StrBufSize(PChar Str)
	{
		uint result = 0;
		return result;
	}
	public static PChar StrAlloc(uint Size)
	{
		PChar result = default;
		return result;
	}
	public static int StrComp(PAnsiChar Str1, PAnsiChar Str2)
	{
		int result = 0;
		return result;
	}
	public static int StrComp(PChar Str1, PChar Str2)
	{
		int result = 0;
		return result;
	}
	public static int StrIComp(PAnsiChar Str1, PAnsiChar Str2)
	{
		int result = 0;
		return result;
	}
	public static int StrIComp(PChar Str1, PChar Str2)
	{
		int result = 0;
		return result;
	}
	public static int StrLComp(PAnsiChar Str1, PAnsiChar Str2, uint MaxLen)
	{
		int result = 0;
		return result;
	}
	public static int StrLComp(PChar Str1, PChar Str2, uint MaxLen)
	{
		int result = 0;
		return result;
	}
	public static int StrLIComp(PAnsiChar Str1, PAnsiChar Str2, uint MaxLen)
	{
		int result = 0;
		return result;
	}
	public static int StrLIComp(PChar Str1, PChar Str2, uint MaxLen)
	{
		int result = 0;
		return result;
	}
	public static PAnsiChar TextPos(PAnsiChar Str, PAnsiChar SubStr)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar TextPos(PChar Str, PChar SubStr)
	{
		PChar result = default;
		return result;
	}
	public static uint HashName(PAnsiChar Name)
	{
		uint result = 0;
		return result;
	}
	public static int AnsiStrComp(PAnsiChar S1, PAnsiChar S2)
	{
		int result = 0;
		return result;
	}
	public static int AnsiStrComp(PChar S1, PChar S2)
	{
		int result = 0;
		return result;
	}
	public static int AnsiStrIComp(PAnsiChar S1, PAnsiChar S2)
	{
		int result = 0;
		return result;
	}
	public static int AnsiStrIComp(PChar S1, PChar S2)
	{
		int result = 0;
		return result;
	}
	public static int AnsiStrLComp(PAnsiChar S1, PAnsiChar S2, uint MaxLen)
	{
		int result = 0;
		return result;
	}
	public static int AnsiStrLComp(PChar S1, PChar S2, uint MaxLen)
	{
		int result = 0;
		return result;
	}
	public static int AnsiStrLIComp(PAnsiChar S1, PAnsiChar S2, uint MaxLen)
	{
		int result = 0;
		return result;
	}
	public static int AnsiStrLIComp(PChar S1, PChar S2, uint MaxLen)
	{
		int result = 0;
		return result;
	}
	public static PAnsiChar AnsiStrUpper(PAnsiChar Str)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar AnsiStrUpper(PChar Str)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar AnsiStrLower(PAnsiChar Str)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar AnsiStrLower(PChar Str)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar AnsiStrPos(PAnsiChar Str, PAnsiChar SubStr)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar AnsiStrPos(PChar Str, PChar SubStr)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar AnsiStrScan(PAnsiChar Str, byte Chr)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar AnsiStrScan(PChar Str, char Chr)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar AnsiStrRScan(PAnsiChar Str, byte Chr)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar AnsiStrRScan(PChar Str, char Chr)
	{
		PChar result = default;
		return result;
	}
	public static PAnsiChar AnsiStrLastChar(PAnsiChar P)
	{
		PAnsiChar result = default;
		return result;
	}
	public static PChar AnsiStrLastChar(PChar P)
	{
		PChar result = default;
		return result;
	}
	public static PChar AnsiLastChar(string S)
	{
		PChar result = default;
		return result;
	}
	public static AnsiString AnsiExtractQuotedStr(ref PAnsiChar Src, byte Quote)
	{
		AnsiString result = AnsiString.Empty;
		return result;
	}
	public static string AnsiExtractQuotedStr(ref PChar Src, char Quote)
	{
		string result = string.Empty;
		return result;
	}
	public static string AnsiUpperCase(string S)
	{
		string result = string.Empty;
		return result;
	}
	public static string AnsiLowerCase(string S)
	{
		string result = string.Empty;
		return result;
	}
	public static int AnsiCompareStr(string S1, string S2)
	{
		int result = 0;
		return result;
	}
	public static int AnsiCompareText(string S1, string S2)
	{
		int result = 0;
		return result;
	}
	public static bool AnsiSameStr(string S1, string S2)
	{
		bool result = false;
		return result;
	}
	public static bool AnsiSameText(string S1, string S2)
	{
		bool result = false;
		return result;
	}
	public static string AnsiDequotedStr(string S, char AQuote)
	{
		string result = string.Empty;
		return result;
	}
	public static string AdjustLineBreaks(string S, TTextLineBreakStyle Style = System.SystemInterface.TTextLineBreakStyle.tlbsCRLF)
	{
		string result = string.Empty;
		return result;
	}
	public static bool IsValidIdent(string Ident, bool AllowDots = false)
	{
		bool result = false;
		return result;
	}
	public static string WrapText(string Line, string BreakStr, TSet BreakChars, int MaxCol)
	{
		string result = string.Empty;
		return result;
	}
	public static string WrapText(string Line, int MaxCol = 45)
	{
		string result = string.Empty;
		return result;
	}
	public static string WideUpperCase(string S)
	{
		string result = string.Empty;
		return result;
	}
	public static string WideLowerCase(string S)
	{
		string result = string.Empty;
		return result;
	}
	public static int WideCompareStr(string S1, string S2)
	{
		int result = 0;
		return result;
	}
	public static int WideCompareText(string S1, string S2)
	{
		int result = 0;
		return result;
	}
	public static bool WideSameStr(string S1, string S2)
	{
		bool result = false;
		return result;
	}
	public static bool WideSameText(string S1, string S2)
	{
		bool result = false;
		return result;
	}
	public static void AppendStr(ref string Dest, string S)
	{
	}

/* Date and time conversion */
	public static void DateTimeToString(ref string Result, string Format, TDateTime DateTime)
	{
	}
	public static void DateTimeToString(ref string Result, string Format, TDateTime DateTime, TFormatSettings AFormatSettings)
	{
	}
	public static string DateToStr(TDateTime DateTime)
	{
		string result = string.Empty;
		return result;
	}
	public static string DateToStr(TDateTime DateTime, TFormatSettings FormatSettings)
	{
		string result = string.Empty;
		return result;
	}
	public static string TimeToStr(TDateTime DateTime)
	{
		string result = string.Empty;
		return result;
	}
	public static string TimeToStr(TDateTime DateTime, TFormatSettings FormatSettings)
	{
		string result = string.Empty;
		return result;
	}
	public static string DateTimeToStr(TDateTime DateTime)
	{
		string result = string.Empty;
		return result;
	}
	public static string DateTimeToStr(TDateTime DateTime, TFormatSettings FormatSettings)
	{
		string result = string.Empty;
		return result;
	}
	public static TDateTime StrToDate(string S)
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static TDateTime StrToDate(string S, TFormatSettings FormatSettings)
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static TDateTime StrToDateDef(string S, TDateTime Default)
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static TDateTime StrToDateDef(string S, TDateTime Default, TFormatSettings FormatSettings)
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static TDateTime StrToTime(string S)
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static TDateTime StrToTime(string S, TFormatSettings FormatSettings)
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static TDateTime StrToTimeDef(string S, TDateTime Default)
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static TDateTime StrToTimeDef(string S, TDateTime Default, TFormatSettings FormatSettings)
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static TDateTime StrToDateTime(string S)
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static TDateTime StrToDateTime(string S, TFormatSettings FormatSettings)
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static TDateTime StrToDateTimeDef(string S, TDateTime Default)
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static TDateTime StrToDateTimeDef(string S, TDateTime Default, TFormatSettings FormatSettings)
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static bool TryStrToDate(string S, out TDateTime Value)
	{
		Value = new TDateTime(); //# clear out parameter
		bool result = false;
		return result;
	}
	public static bool TryStrToDate(string S, out TDateTime Value, TFormatSettings FormatSettings)
	{
		Value = new TDateTime(); //# clear out parameter
		bool result = false;
		return result;
	}
	public static bool TryStrToTime(string S, out TDateTime Value)
	{
		Value = new TDateTime(); //# clear out parameter
		bool result = false;
		return result;
	}
	public static bool TryStrToTime(string S, out TDateTime Value, TFormatSettings FormatSettings)
	{
		Value = new TDateTime(); //# clear out parameter
		bool result = false;
		return result;
	}
	public static bool TryStrToDateTime(string S, out TDateTime Value)
	{
		Value = new TDateTime(); //# clear out parameter
		bool result = false;
		return result;
	}
	public static bool TryStrToDateTime(string S, out TDateTime Value, TFormatSettings FormatSettings)
	{
		Value = new TDateTime(); //# clear out parameter
		bool result = false;
		return result;
	}
	public static string FormatDateTime(string Format, TDateTime DateTime)
	{
		string result = string.Empty;
		return result;
	}
	public static string FormatDateTime(string Format, TDateTime DateTime, TFormatSettings FormatSettings)
	{
		string result = string.Empty;
		return result;
	}

/* File-name helpers */
	public static string ChangeFileExt(string FileName, string Extension)
	{
		string result = string.Empty;
		return result;
	}
	public static string ChangeFilePath(string FileName, string Path)
	{
		string result = string.Empty;
		return result;
	}
	public static string ExtractFileDir(string FileName)
	{
		string result = string.Empty;
		return result;
	}
	public static string ExtractFileDrive(string FileName)
	{
		string result = string.Empty;
		return result;
	}
	public static string ExtractFileExt(string FileName)
	{
		string result = string.Empty;
		return result;
	}
	public static string ExtractFileName(string FileName)
	{
		string result = string.Empty;
		return result;
	}
	public static string ExtractFilePath(string FileName)
	{
		string result = string.Empty;
		return result;
	}
	public static string IncludeTrailingPathDelimiter(string S)
	{
		string result = string.Empty;
		return result;
	}
	public static string IncludeTrailingBackslash(string S)
	{
		string result = string.Empty;
		return result;
	}
	public static string ExcludeTrailingPathDelimiter(string S)
	{
		string result = string.Empty;
		return result;
	}
	public static string ExcludeTrailingBackslash(string S)
	{
		string result = string.Empty;
		return result;
	}
	public static string ExpandFileName(string FileName)
	{
		string result = string.Empty;
		return result;
	}
	public static string ExpandFileNameCase(string FileName, out TFilenameCaseMatch MatchFound)
	{
		MatchFound = TFilenameCaseMatch.mkNone; //# clear out parameter
		string result = string.Empty;
		return result;
	}
	public static string ExpandUNCFileName(string FileName)
	{
		string result = string.Empty;
		return result;
	}
	public static string ExtractRelativePath(string BaseName, string DestName)
	{
		string result = string.Empty;
		return result;
	}
	public static string ExtractShortPathName(string FileName)
	{
		string result = string.Empty;
		return result;
	}
	public static bool IsPathDelimiter(string S, int Index)
	{
		bool result = false;
		return result;
	}
	public static bool IsDelimiter(string Delimiters, string S, int Index)
	{
		bool result = false;
		return result;
	}
	public static int LastDelimiter(string Delimiters, string S)
	{
		int result = 0;
		return result;
	}
	public static bool IsRelativePath(string Path)
	{
		bool result = false;
		return result;
	}
	public static string FileSearch(string Name, string DirList)
	{
		string result = string.Empty;
		return result;
	}
	public static bool SameFileName(string S1, string S2)
	{
		bool result = false;
		return result;
	}
	public static int AnsiCompareFileName(string S1, string S2, bool CheckVolumeCase = false)
	{
		int result = 0;
		return result;
	}

/* File and directory helpers */
	public static bool FileExists(string FileName, bool FollowLink = true)
	{
		bool result = false;
		return result;
	}
	public static bool DirectoryExists(string Directory, bool FollowLink = true)
	{
		bool result = false;
		return result;
	}
	public static bool ForceDirectories(string Dir)
	{
		bool result = false;
		return result;
	}
	public static int FindFirst(string Path, int Attr, ref TSearchRec F)
	{
		int result = 0;
		return result;
	}
	public static int FindNext(ref TSearchRec F)
	{
		int result = 0;
		return result;
	}
	public static void FindClose(ref TSearchRec F)
	{
	}
	public static bool FileGetDateTimeInfo(string FileName, out TDateTimeInfoRec DateTime, bool FollowLink = true)
	{
		DateTime = TDateTimeInfoRec.CreateRecord(); //# clear out parameter
		bool result = false;
		return result;
	}
	public static bool FileCreateSymLink(string Link, string Target)
	{
		bool result = false;
		return result;
	}
	public static bool FileGetSymLinkTarget(string FileName, ref TSymLinkRec SymLinkRec)
	{
		bool result = false;
		return result;
	}
	public static bool FileGetSymLinkTarget(string FileName, ref string TargetName)
	{
		bool result = false;
		return result;
	}
	public static TSet FileSystemAttributes(string Path)
	{
		TSet result = new TSet();
		return result;
	}
	public static string GetCurrentDir()
	{
		string result = string.Empty;
		return result;
	}
	public static bool SetCurrentDir(string Dir)
	{
		bool result = false;
		return result;
	}
	public static bool CreateDir(string Dir)
	{
		bool result = false;
		return result;
	}
	public static bool RemoveDir(string Dir)
	{
		bool result = false;
		return result;
	}
	public static long DiskFree(byte Drive)
	{
		long result = 0;
		return result;
	}
	public static long DiskSize(byte Drive)
	{
		long result = 0;
		return result;
	}
	public static int FileGetAttr(string FileName, bool FollowLink = true)
	{
		int result = 0;
		return result;
	}
	public static int FileSetAttr(string FileName, int Attr, bool FollowLink = true)
	{
		int result = 0;
		return result;
	}
	public static bool FileIsReadOnly(string FileName)
	{
		bool result = false;
		return result;
	}
	public static bool FileSetReadOnly(string FileName, bool ReadOnly)
	{
		bool result = false;
		return result;
	}
	public static bool DeleteFile(string FileName)
	{
		bool result = false;
		return result;
	}
	public static bool RenameFile(string OldName, string NewName)
	{
		bool result = false;
		return result;
	}
	public static bool IsAssembly(string FileName)
	{
		bool result = false;
		return result;
	}
	public static TDateTime FileDateToDateTime(int FileDate)
	{
		TDateTime result = new TDateTime();
		return result;
	}
	public static int DateTimeToFileDate(TDateTime DateTime)
	{
		int result = 0;
		return result;
	}
	public static int FileAge(string FileName)
	{
		int result = 0;
		return result;
	}
	public static bool FileAge(string FileName, out TDateTime FileDateTime, bool FollowLink = true)
	{
		FileDateTime = new TDateTime(); //# clear out parameter
		bool result = false;
		return result;
	}
	public static int FileSetDate(string FileName, int Age)
	{
		int result = 0;
		return result;
	}
	public static int FileSetDate(ulong Handle, int Age)
	{
		int result = 0;
		return result;
	}
	public static ulong FileOpen(string FileName, uint Mode)
	{
		ulong result = 0 /*Native*/;
		return result;
	}
	public static int FileRead(ulong Handle, UntypedPointer Buffer, uint Count)
	{
		int result = 0;
		return result;
	}
	public static int FileWrite(ulong Handle, UntypedPointer Buffer, uint Count)
	{
		int result = 0;
		return result;
	}
	public static ulong FileCreate(string FileName)
	{
		ulong result = 0 /*Native*/;
		return result;
	}
	public static ulong FileCreate(string FileName, int Rights)
	{
		ulong result = 0 /*Native*/;
		return result;
	}
	public static ulong FileCreate(string FileName, uint Mode, int Rights)
	{
		ulong result = 0 /*Native*/;
		return result;
	}
	public static int FileSeek(ulong Handle, int Offset, int Origin)
	{
		int result = 0;
		return result;
	}
	public static long FileSeek(ulong Handle, long Offset, int Origin)
	{
		long result = 0;
		return result;
	}
	public static int FileGetDate(ulong Handle)
	{
		int result = 0;
		return result;
	}
	public static void FileClose(ulong Handle)
	{
	}

/* Environment, resource and command-line helpers */

/* Package, termination and collection-growth helpers */
	public static ulong SafeLoadLibrary(string FileName, uint ErrorMode = 0x8000)
	{
		ulong result = 0 /*Native*/;
		return result;
	}
	public static ulong LoadPackage(string Name)
	{
		ulong result = 0 /*Native*/;
		return result;
	}
	public static ulong LoadPackage(string Name, TValidatePackageProc AValidatePackage)
	{
		ulong result = 0 /*Native*/;
		return result;
	}
	public static void InitializePackage(ulong Module)
	{
	}
	public static void InitializePackage(ulong Module, TValidatePackageProc AValidatePackage)
	{
	}
	public static void FinalizePackage(ulong Module)
	{
	}
	public static void UnloadPackage(ulong Module)
	{
	}
	public static string GetPackageDescription(PChar ModuleName)
	{
		string result = string.Empty;
		return result;
	}
	public static void GetPackageInfo(ulong Module, Pointer Param, ref int Flags, TPackageInfoProc InfoProc)
	{
	}
	public static uint GetPackageTargets(ulong Module)
	{
		uint result = 0;
		return result;
	}
	public static void AddExitProc(TProcedure Proc)
	{
	}
	public static void AddTerminateProc(TTerminateProc TermProc)
	{
	}
	public static bool CallTerminateProcs()
	{
		bool result = false;
		return result;
	}
	public static long GrowCollection(long OldCapacity, long NewCount)
	{
		long result = 0 /*Native*/;
		return result;
	}
	public static TGrowCollectionFunc SetGrowCollectionFunc(TGrowCollectionFunc Func)
	{
		TGrowCollectionFunc result = default;
		return result;
	}
	public static string GetDefaultFallbackLanguages()
	{
		string result = string.Empty;
		return result;
	}
	public static void SetDefaultFallbackLanguages(string Languages)
	{
	}
	public static string PreferredUILanguages()
	{
		string result = string.Empty;
		return result;
	}
	public static string GetEnvironmentVariable(string Name)
	{
		string result = string.Empty;
		return result;
	}
	public static string GetHomePath()
	{
		string result = string.Empty;
		return result;
	}
	public static string GetLocaleStr(int Locale, int LocaleType, string Default)
	{
		string result = string.Empty;
		return result;
	}
	public static char GetLocaleChar(int Locale, int LocaleType, char Default)
	{
		char result = '\0';
		return result;
	}
	public static void GetLocaleFormatSettings(uint Locale, ref TFormatSettings AFormatSettings)
	{
	}
	public static bool LocaleFileExists(string FileName)
	{
		bool result = false;
		return result;
	}
	public static string GetLocaleFile(string FileName)
	{
		string result = string.Empty;
		return result;
	}
	public static bool LocaleDirectoryExists(string Directory)
	{
		bool result = false;
		return result;
	}
	public static string GetLocaleDirectory(string Directory)
	{
		string result = string.Empty;
		return result;
	}
	public static bool CheckWin32Version(int AMajor, int AMinor = 0)
	{
		bool result = false;
		return result;
	}
	public static uint GetFileVersion(string AFileName)
	{
		uint result = 0;
		return result;
	}
	public static bool GetProductVersion(string AFileName, ref uint AMajor, ref uint AMinor, ref uint ABuild)
	{
		bool result = false;
		return result;
	}
	public static void GetFormatSettings()
	{
	}
	public static int LCIDToCodePage(uint ALCID)
	{
		int result = 0;
		return result;
	}
	public static string GetModuleName(ulong Module)
	{
		string result = string.Empty;
		return result;
	}
	public static string LoadStr(ulong Ident)
	{
		string result = string.Empty;
		return result;
	}
	public static string FmtLoadStr(ulong Ident, params TVarRec[] Args)
	{
		string result = string.Empty;
		return result;
	}
	public static bool FindCmdLineSwitch(string Switch, TSet Chars, bool IgnoreCase)
	{
		bool result = false;
		return result;
	}
	public static bool FindCmdLineSwitch(string Switch)
	{
		bool result = false;
		return result;
	}
	public static bool FindCmdLineSwitch(string Switch, bool IgnoreCase)
	{
		bool result = false;
		return result;
	}
	public static bool FindCmdLineSwitch(string Switch, ref string Value, bool IgnoreCase = true, TSet SwitchTypes = null)
	{
		SwitchTypes ??= (new TSet() << (int) TCmdLineSwitchType.clstValueNextParam << (int) TCmdLineSwitchType.clstValueAppended);
		bool result = false;
		return result;
	}
	public static void Beep()
	{
	}

/* GUID and interface support */
	public static bool IsEqualGUID(Guid Guid1, Guid Guid2)
	{
		bool result = false;
		return result;
	}
	public static int CreateGUID(out Guid Guid)
	{
		Guid = new Guid(); //# clear out parameter
		int result = 0;
		return result;
	}
	public static Guid StringToGUID(string S)
	{
		Guid result = new Guid();
		return result;
	}
	public static Guid StrToGUID(PChar S)
	{
		Guid result = new Guid();
		return result;
	}
	public static string GUIDToString(Guid Guid)
	{
		string result = string.Empty;
		return result;
	}
	public static string GUIDToString(Guid Guid, char Format)
	{
		string result = string.Empty;
		return result;
	}
	public static bool Supports(IInterface Instance, Guid IID, UntypedPointer Intf)
	{
		bool result = false;
		return result;
	}
	public static bool Supports(TObject Instance, Guid IID, UntypedPointer Intf)
	{
		bool result = false;
		return result;
	}
	public static bool Supports(IInterface Instance, Guid IID)
	{
		bool result = false;
		return result;
	}
	public static bool Supports(TObject Instance, Guid IID)
	{
		bool result = false;
		return result;
	}
	public static bool Supports(TClass AClass, Guid IID)
	{
		bool result = false;
		return result;
	}

/* Exception and operating-system helpers */
	public static int ExceptionErrorMessage(TObject ExceptObject, Pointer ExceptAddr, PChar Buffer, int Size)
	{
		int result = 0;
		return result;
	}
	public static void Abort()
	{
	}
	public static void OutOfMemoryError()
	{
	}
	public static void RaiseLastOSError()
	{
	}
	public static void RaiseLastOSError(int LastError)
	{
	}
	public static void RaiseLastOSError(int LastError, string AdditionalInfo)
	{
	}
	public static void RaiseLastWin32Error()
	{
	}
	public static int Win32Check(int RetVal)
	{
		int result = 0;
		return result;
	}
	public static void CheckOSError(int LastError)
	{
	}
	public static string SysErrorMessage(uint ErrorCode, ulong AModuleHandle = 0)
	{
		string result = string.Empty;
		return result;
	}
	public static void FreeAndNil(ref TObject Obj)
	{
	}
	
} // class SysutilsInterface


file class SysutilsImplementation
{

} // class SysutilsImplementation

}  // namespace Sysutils

}  // namespace System

