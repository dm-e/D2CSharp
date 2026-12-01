{
  D2CSharp Runtime Library (RTL)

  Declaration-oriented mock of System.StdConvs.
  Independent API skeleton for Delphi-to-C# translation.
  Conversion families and units are declared but are not registered.
  The routines intentionally have no conversion behavior.

  Numerical constants use the values shown in the RAD Studio API
  documentation. Many of these are rounded display values;
  this mock must not be used for precision-sensitive calculations.

  Copyright (c) 2026 Dr. Detlef Meyer-Eltz, t2t-soft
  SPDX-License-Identifier: Apache-2.0

  Part of the D2CSharp project by t2t-soft. See LICENSE and NOTICE.
}

unit System.StdConvs;

interface

uses
  System.ConvUtils;

const
  { Volume factors }
  CubicMetersPerAcreFoot = 1233;
  CubicMetersPerAcreInch = 102.8;
  CubicMetersPerCord = 3.625;
  CubicMetersPerCordFoot = 0.4531;
  CubicMetersPerCubicFoot = 0.02832;
  CubicMetersPerCubicInch = 0.00001639;
  CubicMetersPerCubicMile = 4.168E9;
  CubicMetersPerCubicYard = 0.7646;
  CubicMetersPerUKBucket = 0.01818;
  CubicMetersPerUKBushel = 0.03637;
  CubicMetersPerUKGallon = 0.004546;
  CubicMetersPerUKGill = 0.0001421;
  CubicMetersPerUKOunce = 0.00002841;
  CubicMetersPerUKPeck = 0.009092;
  CubicMetersPerUKPint = 0.0005683;
  CubicMetersPerUKPottle = 0.002273;
  CubicMetersPerUKQuart = 0.001137;
  CubicMetersPerUSDryBucket = 0.01762;
  CubicMetersPerUSDryBushel = 0.03524;
  CubicMetersPerUSDryGallon = 0.004405;
  CubicMetersPerUSDryPeck = 0.00881;
  CubicMetersPerUSDryPint = 0.0005506;
  CubicMetersPerUSDryQuart = 0.001101;
  CubicMetersPerUSFluidCup = 0.0002366;
  CubicMetersPerUSFluidGallon = 0.003785411784;
  CubicMetersPerUSFluidGill = 0.0001183;
  CubicMetersPerUSFluidOunce = 0.00002957;
  CubicMetersPerUSFluidPint = 0.0004732;
  CubicMetersPerUSFluidQuart = 0.0009464;
  CubicMetersPerUSFluidTablespoon = 0.00001479;
  CubicMetersPerUSFluidTeaspoon = 0.000004929;

  { Mass factors }
  GramsPerDrams = 1.772;
  GramsPerGrains = 0.0648;
  GramsPerLongTons = 1.016E6;
  GramsPerOunces = 28.35;
  GramsPerPound = 453.6;
  GramsPerStones = 6350;
  GramsPerTons = 9.072E5;

  { Distance factors }
  MetersPerAstronomicalUnit = 1.496E11;
  MetersPerChain = 20.12;
  MetersPerCubit = 0.4572;
  MetersPerFathom = 1.829;
  MetersPerFoot = 0.3048;
  MetersPerFurlong = 201.2;
  MetersPerHand = 0.1016;
  MetersPerInch = 0.0254;
  MetersPerLightSecond = 2.998E8;
  MetersPerLightYear = 9.461E15;
  MetersPerLink = 0.2012;
  MetersPerMile = 1609;
  MetersPerNauticalMiles = 1852;
  MetersPerPace = 0.762;
  MetersPerParsec = 3.086E16;
  MetersPerPica = 0.004218;
  MetersPerPoint = 0.0003515;
  MetersPerRod = 5.029;
  MetersPerYard = 0.9144;

  { Area factors }
  SquareMetersPerAcre = 4047;
  SquareMetersPerSquareFoot = 0.0929;
  SquareMetersPerSquareInch = 0.0006452;
  SquareMetersPerSquareMile = 2.59E6;
  SquareMetersPerSquareRod = 25.29;
  SquareMetersPerSquareYard = 0.8361;

var
  { Conversion families }
  cbArea: TConvFamily;
  cbDistance: TConvFamily;
  cbMass: TConvFamily;
  cbTemperature: TConvFamily;
  cbTime: TConvFamily;
  cbVolume: TConvFamily;

  { Area units }
  auAcres: TConvType;
  auAres: TConvType;
  auCentares: TConvType;
  auHectares: TConvType;
  auSquareCentimeters: TConvType;
  auSquareDecameters: TConvType;
  auSquareDecimeters: TConvType;
  auSquareFeet: TConvType;
  auSquareHectometers: TConvType;
  auSquareInches: TConvType;
  auSquareKilometers: TConvType;
  auSquareMeters: TConvType;
  auSquareMiles: TConvType;
  auSquareMillimeters: TConvType;
  auSquareRods: TConvType;
  auSquareYards: TConvType;

  { Distance units }
  duAngstroms: TConvType;
  duAstronomicalUnits: TConvType;
  duCentimeters: TConvType;
  duChains: TConvType;
  duCubits: TConvType;
  duDecameters: TConvType;
  duDecimeters: TConvType;
  duFathoms: TConvType;
  duFeet: TConvType;
  duFurlongs: TConvType;
  duGigameters: TConvType;
  duHands: TConvType;
  duHectometers: TConvType;
  duInches: TConvType;
  duKilometers: TConvType;
  duLightYears: TConvType;
  duLinks: TConvType;
  duMegameters: TConvType;
  duMeters: TConvType;
  duMicromicrons: TConvType;
  duMicrons: TConvType;
  duMiles: TConvType;
  duMillimeters: TConvType;
  duMillimicrons: TConvType;
  duNauticalMiles: TConvType;
  duPaces: TConvType;
  duParsecs: TConvType;
  duPicas: TConvType;
  duPoints: TConvType;
  duRods: TConvType;
  duYards: TConvType;

  { Mass units }
  muCentigrams: TConvType;
  muDecagrams: TConvType;
  muDecigrams: TConvType;
  muDrams: TConvType;
  muGrains: TConvType;
  muGrams: TConvType;
  muHectograms: TConvType;
  muKilograms: TConvType;
  muLongTons: TConvType;
  muMetricTons: TConvType;
  muMicrograms: TConvType;
  muMilligrams: TConvType;
  muNanograms: TConvType;
  muOunces: TConvType;
  muPounds: TConvType;
  muStones: TConvType;
  muTons: TConvType;

  { Temperature and time units }
  tuCelsius: TConvType;
  tuCenturies: TConvType;
  tuDateTime: TConvType;
  tuDays: TConvType;
  tuDecades: TConvType;
  tuFahrenheit: TConvType;
  tuFortnights: TConvType;
  tuHours: TConvType;
  tuJulianDate: TConvType;
  tuKelvin: TConvType;
  tuMillennia: TConvType;
  tuMilliSeconds: TConvType;
  tuMinutes: TConvType;
  tuModifiedJulianDate: TConvType;
  tuMonths: TConvType;
  tuRankine: TConvType;
  tuReaumur: TConvType;
  tuSeconds: TConvType;
  tuWeeks: TConvType;
  tuYears: TConvType;

  { Volume units }
  vuAcreFeet: TConvType;
  vuAcreInches: TConvType;
  vuCentiLiters: TConvType;
  vuCordFeet: TConvType;
  vuCords: TConvType;
  vuCubicCentimeters: TConvType;
  vuCubicDecameters: TConvType;
  vuCubicDecimeters: TConvType;
  vuCubicFeet: TConvType;
  vuCubicHectometers: TConvType;
  vuCubicInches: TConvType;
  vuCubicKilometers: TConvType;
  vuCubicMeters: TConvType;
  vuCubicMiles: TConvType;
  vuCubicMillimeters: TConvType;
  vuCubicYards: TConvType;
  vuDecaLiters: TConvType;
  vuDecasteres: TConvType;
  vuDeciLiters: TConvType;
  vuDecisteres: TConvType;
  vuDryBuckets: TConvType;
  vuDryBushels: TConvType;
  vuDryGallons: TConvType;
  vuDryPecks: TConvType;
  vuDryPints: TConvType;
  vuDryQuarts: TConvType;
  vuFluidCups: TConvType;
  vuFluidGallons: TConvType;
  vuFluidGills: TConvType;
  vuFluidOunces: TConvType;
  vuFluidPints: TConvType;
  vuFluidQuarts: TConvType;
  vuFluidTablespoons: TConvType;
  vuFluidTeaspoons: TConvType;
  vuHectoLiters: TConvType;
  vuKiloLiters: TConvType;
  vuLiters: TConvType;
  vuMilliLiters: TConvType;
  vuSteres: TConvType;
  vuUKBuckets: TConvType;
  vuUKBushels: TConvType;
  vuUKGallons: TConvType;
  vuUKGills: TConvType;
  vuUKOunces: TConvType;
  vuUKPecks: TConvType;
  vuUKPints: TConvType;
  vuUKPottles: TConvType;
  vuUKQuarts: TConvType;

function CelsiusToFahrenheit(const AValue: Double): Double;
function FahrenheitToCelsius(const AValue: Double): Double;
procedure InitStdConvs;

implementation

function CelsiusToFahrenheit(const AValue: Double): Double;
begin
  Result := 0;
end;

function FahrenheitToCelsius(const AValue: Double): Double;
begin
  Result := 0;
end;

procedure InitStdConvs;
begin
end;

end.
