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

  Minimal declaration-oriented mock of Vcl.Controls, originally used by DelphiSudoku.
  This file defines basic control types, properties and method declarations
  for source code translation. No GUI behavior is implemented.
}

unit Vcl.Controls;

interface

uses
  System.Classes,
  System.UITypes,
  Winapi.Windows,
  Vcl.Graphics;

type
  TMouseButton = System.UITypes.TMouseButton;
  TCursor = System.UITypes.TCursor;
  TShiftState = set of (ssShift, ssAlt, ssCtrl, ssLeft, ssRight, ssMiddle,
    ssDouble, ssTouch, ssPen, ssCommand, ssHorizontal);

  TWinControl = class;

  TControl = class(TComponent)
  private
    FParent: TWinControl;
    FLeft: Integer;
    FTop: Integer;
    FWidth: Integer;
    FHeight: Integer;
    FVisible: Boolean;
    FEnabled: Boolean;
    FColor: TColor;
    FFont: TFont;
    FTag: NativeInt;
  protected
    procedure MouseDown(Button: TMouseButton; Shift: TShiftState; X, Y: Integer); virtual;
  public
    property Parent: TWinControl read FParent write FParent;
    property Left: Integer read FLeft write FLeft;
    property Top: Integer read FTop write FTop;
    property Width: Integer read FWidth write FWidth;
    property Height: Integer read FHeight write FHeight;
    property Visible: Boolean read FVisible write FVisible;
    property Enabled: Boolean read FEnabled write FEnabled;
    property Color: TColor read FColor write FColor;
    property Font: TFont read FFont write FFont;
    property Tag: NativeInt read FTag write FTag;
    procedure Show;
    procedure Hide;
  end;

  TWinControl = class(TControl)
  private
    FTabOrder: Integer;
    FTabStop: Boolean;
  public
    property TabOrder: Integer read FTabOrder write FTabOrder;
    property TabStop: Boolean read FTabStop write FTabStop;
    procedure SetFocus; virtual;
    constructor CreateParented(ParentWindow: HWND);
  end;

  TCustomControl = class(TWinControl);

const
  crDefault = 0;
  crHourGlass = -11;

implementation

procedure TControl.MouseDown(Button: TMouseButton; Shift: TShiftState; X, Y: Integer);
begin
end;

procedure TWinControl.SetFocus;
begin
end;

constructor TWinControl.CreateParented(ParentWindow: HWND);
begin
  inherited Create(nil);
end;

procedure TControl.Show;
begin
  Visible := True;
end;

procedure TControl.Hide;
begin
  Visible := False;
end;

end.
