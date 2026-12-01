using System.Sysutils;
using System;
using static System.SystemInterface;
using static System.Sysutils.SysutilsInterface;
using static System.Variants.VariantsImplementation;
using static System.Variants.VariantsInterface;

namespace System
{

namespace Variants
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

  Declaration-oriented mock of selected System.Variants functionality.
  This file supplies translation symbols and routine signatures, not
  working Variant semantics. Implementations intentionally return defaults.
*/


public class VariantsInterface
{

	public class EVariantTypeCastError : EVariantError
	{


		public EVariantTypeCastError(string Msg) : base(Msg) {}
		public EVariantTypeCastError(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EVariantTypeCastError(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EVariantTypeCastError(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EVariantTypeCastError(ulong Ident) : base(Ident) {}
		public EVariantTypeCastError(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EVariantTypeCastError(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EVariantTypeCastError(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EVariantTypeCastError(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EVariantTypeCastError(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EVariantTypeCastError(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EVariantTypeCastError(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EVariantInvalidOpError : EVariantError
	{


		public EVariantInvalidOpError(string Msg) : base(Msg) {}
		public EVariantInvalidOpError(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EVariantInvalidOpError(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EVariantInvalidOpError(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EVariantInvalidOpError(ulong Ident) : base(Ident) {}
		public EVariantInvalidOpError(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EVariantInvalidOpError(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EVariantInvalidOpError(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EVariantInvalidOpError(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EVariantInvalidOpError(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EVariantInvalidOpError(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EVariantInvalidOpError(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EVariantOverflowError : EVariantError
	{


		public EVariantOverflowError(string Msg) : base(Msg) {}
		public EVariantOverflowError(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EVariantOverflowError(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EVariantOverflowError(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EVariantOverflowError(ulong Ident) : base(Ident) {}
		public EVariantOverflowError(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EVariantOverflowError(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EVariantOverflowError(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EVariantOverflowError(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EVariantOverflowError(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EVariantOverflowError(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EVariantOverflowError(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EVariantRangeCheckError : EVariantError
	{


		public EVariantRangeCheckError(string Msg) : base(Msg) {}
		public EVariantRangeCheckError(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EVariantRangeCheckError(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EVariantRangeCheckError(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EVariantRangeCheckError(ulong Ident) : base(Ident) {}
		public EVariantRangeCheckError(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EVariantRangeCheckError(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EVariantRangeCheckError(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EVariantRangeCheckError(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EVariantRangeCheckError(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EVariantRangeCheckError(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EVariantRangeCheckError(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EVariantArrayCreateError : EVariantError
	{


		public EVariantArrayCreateError(string Msg) : base(Msg) {}
		public EVariantArrayCreateError(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EVariantArrayCreateError(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EVariantArrayCreateError(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EVariantArrayCreateError(ulong Ident) : base(Ident) {}
		public EVariantArrayCreateError(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EVariantArrayCreateError(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EVariantArrayCreateError(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EVariantArrayCreateError(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EVariantArrayCreateError(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EVariantArrayCreateError(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EVariantArrayCreateError(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EVariantArrayLockedError : EVariantError
	{


		public EVariantArrayLockedError(string Msg) : base(Msg) {}
		public EVariantArrayLockedError(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EVariantArrayLockedError(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EVariantArrayLockedError(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EVariantArrayLockedError(ulong Ident) : base(Ident) {}
		public EVariantArrayLockedError(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EVariantArrayLockedError(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EVariantArrayLockedError(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EVariantArrayLockedError(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EVariantArrayLockedError(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EVariantArrayLockedError(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EVariantArrayLockedError(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

	public class EVariantBadVarTypeError : EVariantError
	{


		public EVariantBadVarTypeError(string Msg) : base(Msg) {}
		public EVariantBadVarTypeError(string Msg, params TVarRec[] Args) : base(Msg, Args) {}
		public EVariantBadVarTypeError(string Msg, TVarRec[] Args, int AHelpContext) : base(Msg, Args, AHelpContext) {}
		public EVariantBadVarTypeError(string Msg, int AHelpContext) : base(Msg, AHelpContext) {}
		public EVariantBadVarTypeError(ulong Ident) : base(Ident) {}
		public EVariantBadVarTypeError(Pointer<TResStringRec> ResStringRec) : base(ResStringRec) {}
		public EVariantBadVarTypeError(ulong Ident, params TVarRec[] Args) : base(Ident, Args) {}
		public EVariantBadVarTypeError(Pointer<TResStringRec> ResStringRec, params TVarRec[] Args) : base(ResStringRec, Args) {}
		public EVariantBadVarTypeError(Pointer<TResStringRec> ResStringRec, TVarRec[] Args, int AHelpContext) : base(ResStringRec, Args, AHelpContext) {}
		public EVariantBadVarTypeError(ulong Ident, TVarRec[] Args, int AHelpContext) : base(Ident, Args, AHelpContext) {}
		public EVariantBadVarTypeError(ulong Ident, int AHelpContext) : base(Ident, AHelpContext) {}
		public EVariantBadVarTypeError(Pointer<TResStringRec> ResStringRec, int AHelpContext) : base(ResStringRec, AHelpContext) {}
	}	

/* VarClear, VarCopy, VarCast and VarArrayRedim are already declared
  as intrinsics in the current MockRTL/Source/sys/System.pas and must
  not be duplicated here. */

/* The current MockRTL/System.pas does not define TVarType or the varXXX
  constants. They are declared here temporarily for converter support.
  In Delphi these base declarations belong to System. Move them there
  when the System mock is extended, and remove the duplicates here. */
	public enum TVariantRelationship : byte {vrEqual,
                           vrLessThan,
                           vrGreaterThan,
                           vrNotEqual };


/* VarClear, VarCopy, VarCast and VarArrayRedim are already declared
  as intrinsics in the current MockRTL/Source/sys/System.pas and must
  not be duplicated here. */
	public static Variant Null()
	{
		Variant result = default(Variant);
		return result;
	}
	public static Variant Unassigned()
	{
		Variant result = default(Variant);
		return result;
	}
	public static ushort VarType(Variant V)
	{
		ushort result = 0;
		result = 0;
		return result;
	}
	public static string VarTypeAsText(ushort AType)
	{
		string result = string.Empty;
		result = "";
		return result;
	}
	public static bool VarIsEmpty(Variant V)
	{
		bool result = false;
		result = false;
		return result;
	}
	public static bool VarIsNull(Variant V)
	{
		bool result = false;
		result = false;
		return result;
	}
	public static bool VarIsArray(Variant V)
	{
		bool result = false;
		result = false;
		return result;
	}
	public static bool VarIsStr(Variant V)
	{
		bool result = false;
		result = false;
		return result;
	}
	public static bool VarIsNumeric(Variant V)
	{
		bool result = false;
		result = false;
		return result;
	}
	public static bool VarIsOrdinal(Variant V)
	{
		bool result = false;
		result = false;
		return result;
	}
	public static bool VarIsFloat(Variant V)
	{
		bool result = false;
		result = false;
		return result;
	}
	public static bool VarIsType(Variant V, ushort AVarType)
	{
		bool result = false;
		result = false;
		return result;
	}
	public static bool VarIsType(Variant V, ushort[] AVarTypes)
	{
		bool result = false;
		result = false;
		return result;
	}
	public static Variant VarAsType(Variant V, ushort AVarType)
	{
		Variant result = default(Variant);
		return result;
	}
	public static string VarToStr(Variant V)
	{
		string result = string.Empty;
		result = "";
		return result;
	}
	public static string VarToStrDef(Variant V, string ADefault)
	{
		string result = string.Empty;
		result = "";
		return result;
	}
	public static string VarToWideStr(Variant V)
	{
		string result = string.Empty;
		result = "";
		return result;
	}
	public static string VarToWideStrDef(Variant V, string ADefault)
	{
		string result = string.Empty;
		result = "";
		return result;
	}
	public static TDateTime VarToDateTime(Variant V)
	{
		TDateTime result = new TDateTime();
		result = 0;
		return result;
	}
	public static Variant VarFromDateTime(TDateTime AValue)
	{
		Variant result = default(Variant);
		return result;
	}
	public static TVariantRelationship VarCompareValue(Variant A, Variant B)
	{
		TVariantRelationship result = TVariantRelationship.vrEqual;
		result = TVariantRelationship.vrNotEqual;
		return result;
	}
	public static bool VarSameValue(Variant A, Variant B)
	{
		bool result = false;
		result = false;
		return result;
	}
	public static bool VarInRange(Variant AValue, Variant AMin, Variant AMax)
	{
		bool result = false;
		result = false;
		return result;
	}
	public static Variant VarEnsureRange(Variant AValue, Variant AMin, Variant AMax)
	{
		Variant result = default(Variant);
		return result;
	}
	public static Variant VarArrayCreate(int[] Bounds, ushort AVarType)
	{
		Variant result = default(Variant);
		return result;
	}
	public static Variant VarArrayOf(Variant[] Values)
	{
		Variant result = default(Variant);
		return result;
	}
	public static int VarArrayDimCount(Variant A)
	{
		int result = 0;
		result = 0;
		return result;
	}
	public static int VarArrayLowBound(Variant A, int Dim)
	{
		int result = 0;
		result = 0;
		return result;
	}
	public static int VarArrayHighBound(Variant A, int Dim)
	{
		int result = 0;
		result = 0;
		return result;
	}
	public static Variant VarArrayGet(Variant A, int[] Indices)
	{
		Variant result = default(Variant);
		return result;
	}
	public static void VarArrayPut(ref Variant A, Variant Value, int[] Indices)
	{
	}
	public static Pointer VarArrayLock(Variant A)
	{
		Pointer result = default;
		result = default;
		return result;
	}
	public static void VarArrayUnlock(Variant A)
	{
	}
	public static bool VarTypeIsValidArrayType(ushort AVarType)
	{
		bool result = false;
		result = false;
		return result;
	}
	public static bool VarTypeIsValidElementType(ushort AVarType)
	{
		bool result = false;
		result = false;
		return result;
	}
	public static void VarCopyNoInd(ref Variant Dest, Variant Source)
	{
	}
	public static void VarCheckEmpty(Variant V)
	{
	}
	
} // class VariantsInterface


file class VariantsImplementation
{

} // class VariantsImplementation

}  // namespace Variants

}  // namespace System

