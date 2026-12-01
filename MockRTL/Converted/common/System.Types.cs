using System.Runtime.InteropServices;
using System;
using static System.SystemInterface;
using static System.Types.TypesImplementation;
using static System.Types.TypesInterface;

namespace System
{

namespace Types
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
  System.Types functionality required for source code translation.

  The file serves two purposes:
  - it provides symbols and routine signatures used while translating Delphi
    source code;
  - it provides the basis for generating the corresponding mock files
    in the supported target languages.

  The routines below intentionally contain no RTL implementation. Functions
  return simple default values and procedures have empty bodies.
*/


public class TypesInterface
{

	public struct POINTL
	{
		public int x;
		public int y;
		public static POINTL CreateRecord(){return new POINTL();}
	}	

	[StructLayout(LayoutKind.Sequential, Pack = 1)]
	public struct TSmallPoint
	{
		public short X;
		public short Y;
		public static TSmallPoint CreateRecord(){return new TSmallPoint();}
	}	

  /* Integer point using Delphi's fixed-width signed integer type. */

	public struct TPoint
	{
		public int X;
		public int Y;

/* TPoint */
		public TPoint(TPoint P)
		{
		}
		public void Create(TPoint P)
		{
		}
		public TPoint(int AX, int AY)
		{
		}
		public void Create(int AX, int AY)
		{
		}
		public static TPoint Zero()
		{
			TPoint result = TPoint.CreateRecord();
			return result;
		}
		public TPoint Add(TPoint Point)
		{
			TPoint result = TPoint.CreateRecord();
			return result;
		}
		public TPoint Subtract(TPoint Point)
		{
			TPoint result = TPoint.CreateRecord();
			return result;
		}
		public double Distance(TPoint P2)
		{
			double result = 0.0D;
			return result;
		}
		public bool IsZero()
		{
			bool result = false;
			return result;
		}
		public void SetLocation(int AX, int AY)
		{
		}
		public void SetLocation(TPoint P)
		{
		}
		public void Offset(int DX, int DY)
		{
		}
		public void Offset(TPoint Point)
		{
		}
		public static TPoint CreateRecord(){return new TPoint();}
	}	

  /* Integer size using Delphi's fixed-width signed integer type. */

	public struct TSize
	{
		public int cx;
		public int cy;

/* TSize */
		public TSize(TSize P)
		{
		}
		public void Create(TSize P)
		{
		}
		public TSize(int X, int Y)
		{
		}
		public void Create(int X, int Y)
		{
		}
		public TSize Add(TSize Size)
		{
			TSize result = TSize.CreateRecord();
			return result;
		}
		public TSize Subtract(TSize Size)
		{
			TSize result = TSize.CreateRecord();
			return result;
		}
		public double Distance(TSize P2)
		{
			double result = 0.0D;
			return result;
		}
		public bool IsZero()
		{
			bool result = false;
			return result;
		}
		/*property Width : FixedInt read cx write cx;*/
		public int Width
		{
			get
			{
				return cx;
			}
			set
			{
				cx = value;
			}
		}
		/*property Height : FixedInt read cy write cy;*/
		public int Height
		{
			get
			{
				return cy;
			}
			set
			{
				cy = value;
			}
		}
		public static TSize CreateRecord(){return new TSize();}
	}	

	public struct TRect
	{


/* TRect */
		private int GetWidth()
		{
			int result = 0;
			return result;
		}
		private void SetWidth(int Value)
		{
		}
		private int GetHeight()
		{
			int result = 0;
			return result;
		}
		private void SetHeight(int Value)
		{
		}
		private TSize GetSize()
		{
			TSize result = TSize.CreateRecord();
			return result;
		}
		private void SetSize(TSize Value)
		{
		}
		private TPoint GetLocation()
		{
			TPoint result = TPoint.CreateRecord();
			return result;
		}
		public int Left;
		public int Top;
		public int Right;
		public int Bottom;
		public TRect(TPoint Origin)
		{
		}
		public void Create(TPoint Origin)
		{
		}
		public TRect(TPoint Origin, int Width, int Height)
		{
		}
		public void Create(TPoint Origin, int Width, int Height)
		{
		}
		public TRect(int ALeft, int ATop, int ARight, int ABottom)
		{
		}
		public void Create(int ALeft, int ATop, int ARight, int ABottom)
		{
		}
		public TRect(TPoint P1, TPoint P2, bool Normalize = false)
		{
		}
		public void Create(TPoint P1, TPoint P2, bool Normalize = false)
		{
		}
		public TRect(TRect R, bool Normalize = false)
		{
		}
		public void Create(TRect R, bool Normalize = false)
		{
		}
		public static TRect Empty()
		{
			TRect result = TRect.CreateRecord();
			return result;
		}
		public bool IsEmpty()
		{
			bool result = false;
			return result;
		}
		public bool Contains(TPoint Pt)
		{
			bool result = false;
			return result;
		}
		public bool Contains(TRect R)
		{
			bool result = false;
			return result;
		}
		public bool IntersectsWith(TRect R)
		{
			bool result = false;
			return result;
		}
		public TRect Intersect(TRect R)
		{
			TRect result = TRect.CreateRecord();
			return result;
		}
		public TRect Union(TRect R)
		{
			TRect result = TRect.CreateRecord();
			return result;
		}
		public TPoint CenterPoint()
		{
			TPoint result = TPoint.CreateRecord();
			return result;
		}
		public TRect CenteredRect(TRect R)
		{
			TRect result = TRect.CreateRecord();
			return result;
		}
		public TRect SplitRect(TSplitRectType SplitType, int Size)
		{
			TRect result = TRect.CreateRecord();
			return result;
		}
		public TRect SplitRect(TSplitRectType SplitType, double Percent)
		{
			TRect result = TRect.CreateRecord();
			return result;
		}
		public void NormalizeRect()
		{
		}
		public void Offset(int DX, int DY)
		{
		}
		public void Offset(TPoint Point)
		{
		}
		public void Inflate(int DX, int DY)
		{
		}
		/*property Width : FixedInt read GetWidth write SetWidth;*/
		public int Width
		{
			get
			{
				return GetWidth();
			}
			set
			{
				SetWidth(value);
			}
		}
		/*property Height : FixedInt read GetHeight write SetHeight;*/
		public int Height
		{
			get
			{
				return GetHeight();
			}
			set
			{
				SetHeight(value);
			}
		}
		/*property Size : TSize read GetSize write SetSize;*/
		public TSize Size
		{
			get
			{
				return GetSize();
			}
			set
			{
				SetSize(value);
			}
		}
		/*property Location : TPoint read GetLocation;*/
		public TPoint Location
		{
			get
			{
				return GetLocation();
			}
		}
		public static TRect CreateRecord(){return new TRect();}
	}	

	public struct TPointF
	{
		public float X;
		public float Y;

/* TPointF */
		public static TPointF Create(float AX, float AY)
		{
			TPointF result = TPointF.CreateRecord();
			return result;
		}
		public static TPointF Create(TPoint APoint)
		{
			TPointF result = TPointF.CreateRecord();
			return result;
		}
		public static TPointF Zero()
		{
			TPointF result = TPointF.CreateRecord();
			return result;
		}
		public TPointF Add(TPointF Point)
		{
			TPointF result = TPointF.CreateRecord();
			return result;
		}
		public TPointF Subtract(TPointF Point)
		{
			TPointF result = TPointF.CreateRecord();
			return result;
		}
		public double Distance(TPointF P2)
		{
			double result = 0.0D;
			return result;
		}
		public bool IsZero()
		{
			bool result = false;
			return result;
		}
		public void SetLocation(float AX, float AY)
		{
		}
		public void SetLocation(TPointF P)
		{
		}
		public void Offset(float DX, float DY)
		{
		}
		public void Offset(TPointF Point)
		{
		}
		public static TPointF CreateRecord(){return new TPointF();}
	}	

	public struct TSizeF
	{
		public float cx;
		public float cy;

/* TSizeF */
		public TSizeF(TSizeF P)
		{
		}
		public void Create(TSizeF P)
		{
		}
		public TSizeF(float X, float Y)
		{
		}
		public void Create(float X, float Y)
		{
		}
		public TSizeF Add(TSizeF Size)
		{
			TSizeF result = TSizeF.CreateRecord();
			return result;
		}
		public TSizeF Subtract(TSizeF Size)
		{
			TSizeF result = TSizeF.CreateRecord();
			return result;
		}
		public double Distance(TSizeF P2)
		{
			double result = 0.0D;
			return result;
		}
		public bool IsZero()
		{
			bool result = false;
			return result;
		}
		public TSize Ceiling()
		{
			TSize result = TSize.CreateRecord();
			return result;
		}
		public TSize Truncate()
		{
			TSize result = TSize.CreateRecord();
			return result;
		}
		public TSize Round()
		{
			TSize result = TSize.CreateRecord();
			return result;
		}
		public TSizeF SwapDimensions()
		{
			TSizeF result = TSizeF.CreateRecord();
			return result;
		}
		/*property Width : float read cx write cx;*/
		public float Width
		{
			get
			{
				return cx;
			}
			set
			{
				cx = value;
			}
		}
		/*property Height : float read cy write cy;*/
		public float Height
		{
			get
			{
				return cy;
			}
			set
			{
				cy = value;
			}
		}
		public static TSizeF CreateRecord(){return new TSizeF();}
	}	

	public struct TRectF
	{


/* TRectF */
		private float GetWidth()
		{
			float result = 0.0F;
			return result;
		}
		private void SetWidth(float Value)
		{
		}
		private float GetHeight()
		{
			float result = 0.0F;
			return result;
		}
		private void SetHeight(float Value)
		{
		}
		private TSizeF GetSize()
		{
			TSizeF result = TSizeF.CreateRecord();
			return result;
		}
		private void SetSize(TSizeF Value)
		{
		}
		private TPointF GetLocation()
		{
			TPointF result = TPointF.CreateRecord();
			return result;
		}
		public float Left;
		public float Top;
		public float Right;
		public float Bottom;
		public TRectF(TPointF Origin)
		{
		}
		public void Create(TPointF Origin)
		{
		}
		public TRectF(TPointF Origin, float Width, float Height)
		{
		}
		public void Create(TPointF Origin, float Width, float Height)
		{
		}
		public TRectF(float ALeft, float ATop, float ARight, float ABottom)
		{
		}
		public void Create(float ALeft, float ATop, float ARight, float ABottom)
		{
		}
		public TRectF(TPointF P1, TPointF P2, bool Normalize = false)
		{
		}
		public void Create(TPointF P1, TPointF P2, bool Normalize = false)
		{
		}
		public TRectF(TRectF R, bool Normalize = false)
		{
		}
		public void Create(TRectF R, bool Normalize = false)
		{
		}
		public TRectF(TRect R, bool Normalize = false)
		{
		}
		public void Create(TRect R, bool Normalize = false)
		{
		}
		public static TRectF Empty()
		{
			TRectF result = TRectF.CreateRecord();
			return result;
		}
		public bool IsEmpty()
		{
			bool result = false;
			return result;
		}
		public bool Contains(TPointF Pt)
		{
			bool result = false;
			return result;
		}
		public bool Contains(TRectF R)
		{
			bool result = false;
			return result;
		}
		public bool IntersectsWith(TRectF R)
		{
			bool result = false;
			return result;
		}
		public TRectF Intersect(TRectF R)
		{
			TRectF result = TRectF.CreateRecord();
			return result;
		}
		public TRectF Union(TRectF R)
		{
			TRectF result = TRectF.CreateRecord();
			return result;
		}
		public TPointF CenterPoint()
		{
			TPointF result = TPointF.CreateRecord();
			return result;
		}
		public TRectF CenteredRect(TRectF R)
		{
			TRectF result = TRectF.CreateRecord();
			return result;
		}
		public TRectF FitInto(TRectF DesignatedArea)
		{
			TRectF result = TRectF.CreateRecord();
			return result;
		}
		public TRectF FitInto(TRectF DesignatedArea, ref float Ratio)
		{
			TRectF result = TRectF.CreateRecord();
			return result;
		}
		public TRectF PlaceInto(TRectF DesignatedArea, THorzRectAlign HorzAlign, TVertRectAlign VertAlign)
		{
			TRectF result = TRectF.CreateRecord();
			return result;
		}
		public TRectF SnapToPixel(float Scale, bool PlaceBetweenPixels = true)
		{
			TRectF result = TRectF.CreateRecord();
			return result;
		}
		public TRect Ceiling()
		{
			TRect result = TRect.CreateRecord();
			return result;
		}
		public TRect Truncate()
		{
			TRect result = TRect.CreateRecord();
			return result;
		}
		public TRect Round()
		{
			TRect result = TRect.CreateRecord();
			return result;
		}
		public void NormalizeRect()
		{
		}
		public void Offset(float DX, float DY)
		{
		}
		public void Offset(TPointF Point)
		{
		}
		public void Inflate(float DX, float DY)
		{
		}
		/*property Width : float read GetWidth write SetWidth;*/
		public float Width
		{
			get
			{
				return GetWidth();
			}
			set
			{
				SetWidth(value);
			}
		}
		/*property Height : float read GetHeight write SetHeight;*/
		public float Height
		{
			get
			{
				return GetHeight();
			}
			set
			{
				SetHeight(value);
			}
		}
		/*property Size : TSizeF read GetSize write SetSize;*/
		public TSizeF Size
		{
			get
			{
				return GetSize();
			}
			set
			{
				SetSize(value);
			}
		}
		/*property Location : TPointF read GetLocation;*/
		public TPointF Location
		{
			get
			{
				return GetLocation();
			}
		}
		public static TRectF CreateRecord(){return new TRectF();}
	}	

/* Construction helpers *//*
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
  System.Types functionality required for source code translation.

  The file serves two purposes:
  - it provides symbols and routine signatures used while translating Delphi
    source code;
  - it provides the basis for generating the corresponding mock files
    in the supported target languages.

  The routines below intentionally contain no RTL implementation. Functions
  return simple default values and procedures have empty bodies.
*/
  /* Comparison results used by routines such as System.DateUtils.CompareDate. */
	public const int LessThanValue = -1;
	public const int EqualsValue = 0;
	public const int GreaterThanValue = 1;
	public const char NullChar = '\x00';
	public const char Tabulator = '\x09';
	public const char LineFeed = '\x0a';
	public const char VerticalTab = '\x0b';
	public const char FormFeed = '\x0c';
	public const char CarriageReturn = '\x0d';
	public const char Space = '\x20';
	public const char LineSeparator = '\x2028';
	public const char ParagraphSeparator = '\x2029';
	public const char BOM_LSB_FIRST = '\xfeff';
	public const char BOM_MSB_FIRST = '\xfffe';
  /* Layout of the native Windows COM point. */

  /*
    Public Delphi comparison-result type.

    The documented Delphi declaration is a subrange from -1 to 1. Keeping
    the subrange here also lets D2CSharp distinguish this API type from a
    general Integer while remaining simple enough for the MockRTL.
  */
	public enum TDirection : byte {FromBeginning,
                 FromEnd };
	public enum TDuplicates : byte {dupIgnore,
                  dupAccept,
                  dupError };


  /* Result of a wait operation; required by TThreadedQueue<T>. */
	public enum TWaitResult : byte {wrSignaled,
                  wrTimeout,
                  wrAbandoned,
                  wrError,
                  wrIOCompletion };
	public enum TEndian : byte {Little,
              Big };
	public enum TSplitRectType : byte {srLeft,
                     srRight,
                     srTop,
                     srBottom };


/*$SCOPEDENUMS ON*/
	public enum THorzRectAlign : byte {Center,
                     Left,
                     Right };
	public enum TVertRectAlign : byte {Center,
                     Top,
                     Bottom };


/*$SCOPEDENUMS OFF*/
	public enum TPointFType : byte {ptInteger,
                  ptFloat };


  /*
    Compact integer point used by the public System.Types API.

    The real RTL uses the platform-compatible layout expected for TSmallPoint.
    For the MockRTL only the public fields are relevant.
  */
	//#pragma pack (push, 1)

	//#pragma pack (pop)


/* Construction helpers */
	public static TPoint Point(int X, int Y)
	{
		TPoint result = TPoint.CreateRecord();
		return result;
	}
	public static POINTL TPointToPOINTL(TPoint P)
	{
		POINTL result = POINTL.CreateRecord();
		result.x = P.X;
		result.y = P.Y;
		return result;
	}
	public static TPoint POINTLToTPoint(POINTL P)
	{
		TPoint result = TPoint.CreateRecord();
		result.X = P.x;
		result.Y = P.y;
		return result;
	}
	public static TSmallPoint SmallPoint(int X, int Y)
	{
		TSmallPoint result = TSmallPoint.CreateRecord();
		return result;
	}
	public static TSmallPoint SmallPoint(uint XY)
	{
		TSmallPoint result = TSmallPoint.CreateRecord();
		return result;
	}
	public static TRect Rect(int Left, int Top, int Right, int Bottom)
	{
		TRect result = TRect.CreateRecord();
		return result;
	}
	public static TRect Bounds(int ALeft, int ATop, int AWidth, int AHeight)
	{
		TRect result = TRect.CreateRecord();
		return result;
	}
	public static TPointF PointF(float X, float Y)
	{
		TPointF result = TPointF.CreateRecord();
		return result;
	}
	public static TRectF RectF(float Left, float Top, float Right, float Bottom)
	{
		TRectF result = TRectF.CreateRecord();
		return result;
	}
	public static TRectF BoundsF(float ALeft, float ATop, float AWidth, float AHeight)
	{
		TRectF result = TRectF.CreateRecord();
		return result;
	}
	public static bool EqualRect(TRect R1, TRect R2)
	{
		bool result = false;
		return result;
	}
	public static bool EqualRect(TRectF R1, TRectF R2)
	{
		bool result = false;
		return result;
	}
	public static bool IsRectEmpty(TRect Rect)
	{
		bool result = false;
		return result;
	}
	public static bool IsRectEmpty(TRectF Rect)
	{
		bool result = false;
		return result;
	}
	public static bool PtInRect(TRect Rect, TPoint P)
	{
		bool result = false;
		return result;
	}
	public static bool PtInRect(TRectF Rect, TPointF P)
	{
		bool result = false;
		return result;
	}
	public static bool PtInCircle(TPoint Point, TPoint Center, int Radius)
	{
		bool result = false;
		return result;
	}
	public static bool IntersectRect(TRect Rect1, TRect Rect2)
	{
		bool result = false;
		return result;
	}
	public static bool IntersectRect(out TRect Rect, TRect R1, TRect R2)
	{
		Rect = TRect.CreateRecord(); //# clear out parameter
		bool result = false;
		return result;
	}
	public static bool IntersectRect(TRectF Rect1, TRectF Rect2)
	{
		bool result = false;
		return result;
	}
	public static bool IntersectRect(out TRectF Rect, TRectF R1, TRectF R2)
	{
		Rect = TRectF.CreateRecord(); //# clear out parameter
		bool result = false;
		return result;
	}
	public static bool UnionRect(out TRect Rect, TRect R1, TRect R2)
	{
		Rect = TRect.CreateRecord(); //# clear out parameter
		bool result = false;
		return result;
	}
	public static bool UnionRect(out TRectF Rect, TRectF R1, TRectF R2)
	{
		Rect = TRectF.CreateRecord(); //# clear out parameter
		bool result = false;
		return result;
	}
	public static TRect UnionRect(TRect ARect1, TRect ARect2)
	{
		TRect result = TRect.CreateRecord();
		return result;
	}
	public static TRectF UnionRect(TRectF ARect1, TRectF ARect2)
	{
		TRectF result = TRectF.CreateRecord();
		return result;
	}
	public static bool OffsetRect(ref TRect Rect, int DX, int DY)
	{
		bool result = false;
		return result;
	}
	public static bool OffsetRect(ref TRectF Rect, float DX, float DY)
	{
		bool result = false;
		return result;
	}
	public static bool InflateRect(ref TRect Rect, int DX, int DY)
	{
		bool result = false;
		return result;
	}
	public static bool InflateRect(ref TRectF Rect, float DX, float DY)
	{
		bool result = false;
		return result;
	}
	public static TPoint CenterPoint(TRect Rect)
	{
		TPoint result = TPoint.CreateRecord();
		return result;
	}
	public static TPointF CenterPoint(TRectF Rect)
	{
		TPointF result = TPointF.CreateRecord();
		return result;
	}
	public static TRect RectCenter(ref TRect R, TRect Bounds)
	{
		TRect result = TRect.CreateRecord();
		return result;
	}
	public static TRectF RectCenter(ref TRectF R, TRectF Bounds)
	{
		TRectF result = TRectF.CreateRecord();
		return result;
	}
	public static int RectWidth(TRect Rect)
	{
		int result = 0;
		return result;
	}
	public static float RectWidth(TRectF Rect)
	{
		float result = 0.0F;
		return result;
	}
	public static int RectHeight(TRect Rect)
	{
		int result = 0;
		return result;
	}
	public static float RectHeight(TRectF Rect)
	{
		float result = 0.0F;
		return result;
	}
	public static TPoint ScalePoint(TPoint P, float DX, float DY)
	{
		TPoint result = TPoint.CreateRecord();
		return result;
	}
	public static TPointF ScalePoint(TPointF P, float DX, float DY)
	{
		TPointF result = TPointF.CreateRecord();
		return result;
	}
	public static TRect SplitRect(TRect Rect, TSplitRectType SplitType, int Size)
	{
		TRect result = TRect.CreateRecord();
		return result;
	}
	public static TRect SplitRect(TRect Rect, TSplitRectType SplitType, double Percent)
	{
		TRect result = TRect.CreateRecord();
		return result;
	}
	
} // class TypesInterface


file class TypesImplementation
{


/* Construction helpers */
} // class TypesImplementation

}  // namespace Types

}  // namespace System

