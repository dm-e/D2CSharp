using System.Classes;
using System.Uitypes;
using System;
using Vcl.Graphics;
using Winapi.Windows;
using static System.Classes.ClassesInterface;
using static System.SystemInterface;
using static System.Uitypes.UitypesInterface;
using static Vcl.Controls.ControlsImplementation;
using static Vcl.Controls.ControlsInterface;
using static Vcl.Graphics.GraphicsInterface;
using static Winapi.Windows.WindowsInterface;

namespace Vcl
{

namespace Controls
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

  Minimal declaration-oriented mock of Vcl.Controls, originally used by DelphiSudoku.
  This file defines basic control types, properties and method declarations
  for source code translation. No GUI behavior is implemented.
*/


public class ControlsInterface
{

	public class TControl : TComponent
	{
		private TWinControl FParent;
		private int FLeft;
		private int FTop;
		private int FWidth;
		private int FHeight;
		private bool FVisible;
		private bool FEnabled;
		private int FColor;
		private TFont FFont;
		private long FTag;
		protected virtual void MouseDown(TMouseButton.TMouseButton Button, TSet Shift, int X, int Y)
		{
		}
		/*property Parent : TWinControl read FParent write FParent;*/
		public TWinControl Parent
		{
			get
			{
				return FParent;
			}
			set
			{
				FParent = value;
			}
		}
		/*property Left : int read FLeft write FLeft;*/
		public int Left
		{
			get
			{
				return FLeft;
			}
			set
			{
				FLeft = value;
			}
		}
		/*property Top : int read FTop write FTop;*/
		public int Top
		{
			get
			{
				return FTop;
			}
			set
			{
				FTop = value;
			}
		}
		/*property Width : int read FWidth write FWidth;*/
		public int Width
		{
			get
			{
				return FWidth;
			}
			set
			{
				FWidth = value;
			}
		}
		/*property Height : int read FHeight write FHeight;*/
		public int Height
		{
			get
			{
				return FHeight;
			}
			set
			{
				FHeight = value;
			}
		}
		/*property Visible : bool read FVisible write FVisible;*/
		public bool Visible
		{
			get
			{
				return FVisible;
			}
			set
			{
				FVisible = value;
			}
		}
		/*property Enabled : bool read FEnabled write FEnabled;*/
		public bool Enabled
		{
			get
			{
				return FEnabled;
			}
			set
			{
				FEnabled = value;
			}
		}
		/*property Color : TColor read FColor write FColor;*/
		public int Color
		{
			get
			{
				return FColor;
			}
			set
			{
				FColor = value;
			}
		}
		/*property Font : TFont read FFont write FFont;*/
		public TFont Font
		{
			get
			{
				return FFont;
			}
			set
			{
				FFont = value;
			}
		}
		/*property Tag : int read FTag write FTag;*/
		public long Tag
		{
			get
			{
				return FTag;
			}
			set
			{
				FTag = value;
			}
		}
		public void Show()
		{
			Visible = true;
		}
		public void Hide()
		{
			Visible = false;
		}

		public TControl(TComponent AOwner) : base(AOwner) {}
		public TControl() {}
	}	

	public class TWinControl : TControl
	{
		private int FTabOrder;
		private bool FTabStop;
		/*property TabOrder : int read FTabOrder write FTabOrder;*/
		public int TabOrder
		{
			get
			{
				return FTabOrder;
			}
			set
			{
				FTabOrder = value;
			}
		}
		/*property TabStop : bool read FTabStop write FTabStop;*/
		public bool TabStop
		{
			get
			{
				return FTabStop;
			}
			set
			{
				FTabStop = value;
			}
		}
		public virtual void SetFocus()
		{
		}
		public TWinControl(ulong ParentWindow)
		:		base(default)
		{
			//# base.Create(default);
		}

		public TWinControl(TComponent AOwner) : base(AOwner) {}
		public TWinControl() {}
	}	

	public class TCustomControl : TWinControl
	{


		public TCustomControl(ulong ParentWindow) : base(ParentWindow) {}
		public TCustomControl(TComponent AOwner) : base(AOwner) {}
		public TCustomControl() {}
	}	
	public enum Controls__0 : byte {ssShift,
                  ssAlt,
                  ssCtrl,
                  ssLeft,
                  ssRight,
                  ssMiddle,
                  ssDouble,
                  ssTouch,
                  ssPen,
                  ssCommand,
                  ssHorizontal };

	public const int crDefault = 0;
	public const int crHourGlass = -11;
	
} // class ControlsInterface


file class ControlsImplementation
{

} // class ControlsImplementation

}  // namespace Controls

}  // namespace Vcl

