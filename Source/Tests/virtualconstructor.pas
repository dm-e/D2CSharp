unit virtualconstructor;

interface

function VcRunAllTests: Boolean;

implementation

type
  TVcDrawer = class(TObject)
  private
    FScale: Integer;
  protected
    function InitialScale: Integer; virtual;
  public
    constructor Create(AInitialize: Boolean); virtual;
    property Scale: Integer read FScale;
  end;

  TVcScaledDrawer = class(TVcDrawer)
  protected
    function InitialScale: Integer; override;
  end;

  TVcDrawerClass = class of TVcDrawer;


constructor TVcDrawer.Create(AInitialize: Boolean);
begin
  inherited Create;
  if AInitialize then
    FScale := InitialScale + 1;
end;

function TVcDrawer.InitialScale: Integer;
begin
  Result := 0;
end;

function TVcScaledDrawer.InitialScale: Integer;
begin
  Result := 7;
end;


function VcTestDrawerDirect: Boolean;
var
  Drawer: TVcScaledDrawer;
begin
  try
    Drawer := TVcScaledDrawer.Create(True);
    try
      Result := Drawer.Scale = 8;
    finally
      Drawer.Free;
    end;
  except
    Result := False;
  end;
end;

function VcTestDrawerClassReference: Boolean;
var
  DrawerClass: TVcDrawerClass;
  Drawer: TVcDrawer;
begin
  try
    DrawerClass := TVcScaledDrawer;
    Drawer := DrawerClass.Create(True);
    try
      Result := Drawer.Scale = 8;
    finally
      Drawer.Free;
    end;
  except
    Result := False;
  end;
end;

function VcTestDrawerWithoutInitialization: Boolean;
var
  DrawerClass: TVcDrawerClass;
  Drawer: TVcDrawer;
begin
  try
    DrawerClass := TVcScaledDrawer;
    Drawer := DrawerClass.Create(False);
    try
      Result := Drawer.Scale = 0;
    finally
      Drawer.Free;
    end;
  except
    Result := False;
  end;
end;

function VcRunAllTests: Boolean;
var
  TestPassed: Boolean;
begin
  Result := True;

  // Evaluate every test separately, even if an earlier test failed.
  TestPassed := VcTestDrawerDirect;
  Result := Result and TestPassed;

  TestPassed := VcTestDrawerClassReference;
  Result := Result and TestPassed;

  TestPassed := VcTestDrawerWithoutInitialization;
  Result := Result and TestPassed;
end;

end.
