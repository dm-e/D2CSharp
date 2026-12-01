using System;
using static System.SystemInterface;
using static System.Typinfo.TypinfoImplementation;
using static System.Typinfo.TypinfoInterface;

namespace System
{

namespace Typinfo
{

// Copyright (c) 2026 Dr. Detlef Meyer-Eltz, t2t-soft
// SPDX-License-Identifier: Apache-2.0


public class TypinfoInterface
{

	public struct TPropInfo
	{
		public string Name;
		public void CreateRecordMembers()
		{
			Name = string.Empty;
		}
		public static TPropInfo CreateRecord()
		{
			TPropInfo tmp = new TPropInfo();
			tmp.CreateRecordMembers();
			return tmp;
		}
	}	
	public static TSet tkAny = (new TSet() << (int) 
										(int) TTypeKind.tkUnknown << (int) TTypeKind.tkInteger << (int) TTypeKind.tkChar << (int) TTypeKind.tkEnumeration << (int) TTypeKind.tkFloat << (int) TTypeKind.tkString << 
										(int) TTypeKind.tkSet << (int) TTypeKind.tkClass << (int) TTypeKind.tkMethod << (int) TTypeKind.tkWChar << (int) TTypeKind.tkLString << (int) TTypeKind.tkWString << 
										(int) TTypeKind.tkVariant << (int) TTypeKind.tkArray << (int) TTypeKind.tkRecord << (int) TTypeKind.tkInterface << (int) TTypeKind.tkInt64 << (int) TTypeKind.tkDynArray << 
										(int) TTypeKind.tkUString << (int) TTypeKind.tkClassRef << (int) TTypeKind.tkPointer << (int) TTypeKind.tkProcedure);
	public static Pointer<TPropInfo> GetPropInfo(Pointer TypeInfo, string PropName)
	{
		Pointer<TPropInfo> result = default;
		result = default;
		return result;
	}
	public static Pointer<TPropInfo> GetPropInfo(Pointer TypeInfo, string PropName, TSet AKinds)
	{
		Pointer<TPropInfo> result = default;
		result = default;
		return result;
	}
	public static Pointer<TPropInfo> GetPropInfo(TClass AClass, string PropName, TSet AKinds)
	{
		Pointer<TPropInfo> result = default;
		result = default;
		return result;
	}
	public static Pointer<TPropInfo> GetPropInfo(TObject Instance, string PropName, TSet AKinds)
	{
		Pointer<TPropInfo> result = default;
		result = default;
		return result;
	}
	public static bool IsPublishedProp(TClass AClass, string PropName)
	{
		bool result = false;
		result = false;
		return result;
	}
	public static bool IsPublishedProp(TObject Instance, string PropName)
	{
		bool result = false;
		result = false;
		return result;
	}
	public static void GetPropInfos(Pointer TypeInfo, Pointer<Pointer<TPropInfo>[]> PropList)
	{
	}
	public static int GetPropList(Pointer TypeInfo, TSet TypeKinds, Pointer<Pointer<TPropInfo>[]> PropList, bool SortList = true)
	{
		int result = 0;
		result = 0;
		return result;
	}
	public static int GetPropList(Pointer TypeInfo, out Pointer<Pointer<TPropInfo>[]> PropList)
	{
		PropList = default; //# clear out parameter
		int result = 0;

		PropList = default;
		result = 0;
		return result;
	}
	public static int GetPropList(TObject Instance, out Pointer<Pointer<TPropInfo>[]> PropList)
	{
		PropList = default; //# clear out parameter
		int result = 0;

		PropList = default;
		result = 0;
		return result;
	}
	
} // class TypinfoInterface


file class TypinfoImplementation
{

} // class TypinfoImplementation

}  // namespace Typinfo

}  // namespace System

