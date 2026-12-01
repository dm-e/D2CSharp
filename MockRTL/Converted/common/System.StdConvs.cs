using System.Convutils;
using System;
using static System.Convutils.ConvutilsInterface;
using static System.Stdconvs.StdconvsImplementation;
using static System.Stdconvs.StdconvsInterface;
using static System.SystemInterface;

namespace System
{

namespace Stdconvs
{

/*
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
*/


public class StdconvsInterface
{
  /* Volume factors */
	public const int CubicMetersPerAcreFoot = 1233;
	public const double CubicMetersPerAcreInch = 102.8D;
	public const double CubicMetersPerCord = 3.625D;
	public const double CubicMetersPerCordFoot = 0.4531D;
	public const double CubicMetersPerCubicFoot = 0.02832D;
	public const double CubicMetersPerCubicInch = 0.00001639D;
	public const double CubicMetersPerCubicMile = 4.168E9D;
	public const double CubicMetersPerCubicYard = 0.7646D;
	public const double CubicMetersPerUKBucket = 0.01818D;
	public const double CubicMetersPerUKBushel = 0.03637D;
	public const double CubicMetersPerUKGallon = 0.004546D;
	public const double CubicMetersPerUKGill = 0.0001421D;
	public const double CubicMetersPerUKOunce = 0.00002841D;
	public const double CubicMetersPerUKPeck = 0.009092D;
	public const double CubicMetersPerUKPint = 0.0005683D;
	public const double CubicMetersPerUKPottle = 0.002273D;
	public const double CubicMetersPerUKQuart = 0.001137D;
	public const double CubicMetersPerUSDryBucket = 0.01762D;
	public const double CubicMetersPerUSDryBushel = 0.03524D;
	public const double CubicMetersPerUSDryGallon = 0.004405D;
	public const double CubicMetersPerUSDryPeck = 0.00881D;
	public const double CubicMetersPerUSDryPint = 0.0005506D;
	public const double CubicMetersPerUSDryQuart = 0.001101D;
	public const double CubicMetersPerUSFluidCup = 0.0002366D;
	public const double CubicMetersPerUSFluidGallon = 0.003785411784D;
	public const double CubicMetersPerUSFluidGill = 0.0001183D;
	public const double CubicMetersPerUSFluidOunce = 0.00002957D;
	public const double CubicMetersPerUSFluidPint = 0.0004732D;
	public const double CubicMetersPerUSFluidQuart = 0.0009464D;
	public const double CubicMetersPerUSFluidTablespoon = 0.00001479D;
	public const double CubicMetersPerUSFluidTeaspoon = 0.000004929D;

  /* Mass factors */
	public const double GramsPerDrams = 1.772D;
	public const double GramsPerGrains = 0.0648D;
	public const double GramsPerLongTons = 1.016E6D;
	public const double GramsPerOunces = 28.35D;
	public const double GramsPerPound = 453.6D;
	public const int GramsPerStones = 6350;
	public const double GramsPerTons = 9.072E5D;

  /* Distance factors */
	public const double MetersPerAstronomicalUnit = 1.496E11D;
	public const double MetersPerChain = 20.12D;
	public const double MetersPerCubit = 0.4572D;
	public const double MetersPerFathom = 1.829D;
	public const double MetersPerFoot = 0.3048D;
	public const double MetersPerFurlong = 201.2D;
	public const double MetersPerHand = 0.1016D;
	public const double MetersPerInch = 0.0254D;
	public const double MetersPerLightSecond = 2.998E8D;
	public const double MetersPerLightYear = 9.461E15D;
	public const double MetersPerLink = 0.2012D;
	public const int MetersPerMile = 1609;
	public const int MetersPerNauticalMiles = 1852;
	public const double MetersPerPace = 0.762D;
	public const double MetersPerParsec = 3.086E16D;
	public const double MetersPerPica = 0.004218D;
	public const double MetersPerPoint = 0.0003515D;
	public const double MetersPerRod = 5.029D;
	public const double MetersPerYard = 0.9144D;

  /* Area factors */
	public const int SquareMetersPerAcre = 4047;
	public const double SquareMetersPerSquareFoot = 0.0929D;
	public const double SquareMetersPerSquareInch = 0.0006452D;
	public const double SquareMetersPerSquareMile = 2.59E6D;
	public const double SquareMetersPerSquareRod = 25.29D;
	public const double SquareMetersPerSquareYard = 0.8361D;
  /* Conversion families */
	public static ushort cbArea = 0;
	public static ushort cbDistance = 0;
	public static ushort cbMass = 0;
	public static ushort cbTemperature = 0;
	public static ushort cbTime = 0;
	public static ushort cbVolume = 0;

  /* Area units */
	public static ushort auAcres = 0;
	public static ushort auAres = 0;
	public static ushort auCentares = 0;
	public static ushort auHectares = 0;
	public static ushort auSquareCentimeters = 0;
	public static ushort auSquareDecameters = 0;
	public static ushort auSquareDecimeters = 0;
	public static ushort auSquareFeet = 0;
	public static ushort auSquareHectometers = 0;
	public static ushort auSquareInches = 0;
	public static ushort auSquareKilometers = 0;
	public static ushort auSquareMeters = 0;
	public static ushort auSquareMiles = 0;
	public static ushort auSquareMillimeters = 0;
	public static ushort auSquareRods = 0;
	public static ushort auSquareYards = 0;

  /* Distance units */
	public static ushort duAngstroms = 0;
	public static ushort duAstronomicalUnits = 0;
	public static ushort duCentimeters = 0;
	public static ushort duChains = 0;
	public static ushort duCubits = 0;
	public static ushort duDecameters = 0;
	public static ushort duDecimeters = 0;
	public static ushort duFathoms = 0;
	public static ushort duFeet = 0;
	public static ushort duFurlongs = 0;
	public static ushort duGigameters = 0;
	public static ushort duHands = 0;
	public static ushort duHectometers = 0;
	public static ushort duInches = 0;
	public static ushort duKilometers = 0;
	public static ushort duLightYears = 0;
	public static ushort duLinks = 0;
	public static ushort duMegameters = 0;
	public static ushort duMeters = 0;
	public static ushort duMicromicrons = 0;
	public static ushort duMicrons = 0;
	public static ushort duMiles = 0;
	public static ushort duMillimeters = 0;
	public static ushort duMillimicrons = 0;
	public static ushort duNauticalMiles = 0;
	public static ushort duPaces = 0;
	public static ushort duParsecs = 0;
	public static ushort duPicas = 0;
	public static ushort duPoints = 0;
	public static ushort duRods = 0;
	public static ushort duYards = 0;

  /* Mass units */
	public static ushort muCentigrams = 0;
	public static ushort muDecagrams = 0;
	public static ushort muDecigrams = 0;
	public static ushort muDrams = 0;
	public static ushort muGrains = 0;
	public static ushort muGrams = 0;
	public static ushort muHectograms = 0;
	public static ushort muKilograms = 0;
	public static ushort muLongTons = 0;
	public static ushort muMetricTons = 0;
	public static ushort muMicrograms = 0;
	public static ushort muMilligrams = 0;
	public static ushort muNanograms = 0;
	public static ushort muOunces = 0;
	public static ushort muPounds = 0;
	public static ushort muStones = 0;
	public static ushort muTons = 0;

  /* Temperature and time units */
	public static ushort tuCelsius = 0;
	public static ushort tuCenturies = 0;
	public static ushort tuDateTime = 0;
	public static ushort tuDays = 0;
	public static ushort tuDecades = 0;
	public static ushort tuFahrenheit = 0;
	public static ushort tuFortnights = 0;
	public static ushort tuHours = 0;
	public static ushort tuJulianDate = 0;
	public static ushort tuKelvin = 0;
	public static ushort tuMillennia = 0;
	public static ushort tuMilliSeconds = 0;
	public static ushort tuMinutes = 0;
	public static ushort tuModifiedJulianDate = 0;
	public static ushort tuMonths = 0;
	public static ushort tuRankine = 0;
	public static ushort tuReaumur = 0;
	public static ushort tuSeconds = 0;
	public static ushort tuWeeks = 0;
	public static ushort tuYears = 0;

  /* Volume units */
	public static ushort vuAcreFeet = 0;
	public static ushort vuAcreInches = 0;
	public static ushort vuCentiLiters = 0;
	public static ushort vuCordFeet = 0;
	public static ushort vuCords = 0;
	public static ushort vuCubicCentimeters = 0;
	public static ushort vuCubicDecameters = 0;
	public static ushort vuCubicDecimeters = 0;
	public static ushort vuCubicFeet = 0;
	public static ushort vuCubicHectometers = 0;
	public static ushort vuCubicInches = 0;
	public static ushort vuCubicKilometers = 0;
	public static ushort vuCubicMeters = 0;
	public static ushort vuCubicMiles = 0;
	public static ushort vuCubicMillimeters = 0;
	public static ushort vuCubicYards = 0;
	public static ushort vuDecaLiters = 0;
	public static ushort vuDecasteres = 0;
	public static ushort vuDeciLiters = 0;
	public static ushort vuDecisteres = 0;
	public static ushort vuDryBuckets = 0;
	public static ushort vuDryBushels = 0;
	public static ushort vuDryGallons = 0;
	public static ushort vuDryPecks = 0;
	public static ushort vuDryPints = 0;
	public static ushort vuDryQuarts = 0;
	public static ushort vuFluidCups = 0;
	public static ushort vuFluidGallons = 0;
	public static ushort vuFluidGills = 0;
	public static ushort vuFluidOunces = 0;
	public static ushort vuFluidPints = 0;
	public static ushort vuFluidQuarts = 0;
	public static ushort vuFluidTablespoons = 0;
	public static ushort vuFluidTeaspoons = 0;
	public static ushort vuHectoLiters = 0;
	public static ushort vuKiloLiters = 0;
	public static ushort vuLiters = 0;
	public static ushort vuMilliLiters = 0;
	public static ushort vuSteres = 0;
	public static ushort vuUKBuckets = 0;
	public static ushort vuUKBushels = 0;
	public static ushort vuUKGallons = 0;
	public static ushort vuUKGills = 0;
	public static ushort vuUKOunces = 0;
	public static ushort vuUKPecks = 0;
	public static ushort vuUKPints = 0;
	public static ushort vuUKPottles = 0;
	public static ushort vuUKQuarts = 0;
	public static double CelsiusToFahrenheit(double AValue)
	{
		double result = 0.0D;
		result = 0.0F;
		return result;
	}
	public static double FahrenheitToCelsius(double AValue)
	{
		double result = 0.0D;
		result = 0.0F;
		return result;
	}
	public static void InitStdConvs()
	{
	}
	
} // class StdconvsInterface


file class StdconvsImplementation
{

} // class StdconvsImplementation

}  // namespace Stdconvs

}  // namespace System

