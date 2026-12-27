using SignalAnalysis.Enumerations;
using SignalAnalysis.NumericalAlgorithms;

namespace SignalAnalysis.WinUI.Tests;

[TestClass]
public class IntegrationTests
{
    private const double Tol = 1e-10;

    // =====================================================================
    // 1. Analytic functions precision tests
    // =====================================================================

    [TestMethod]
    public void Integrate_LinearFunction_ExactForTrapezoidMidpointAndSimpsons()
    {
        // ∫_0^2 (2x + 1) dx = [x^2 + x]_0^2 = 6.0
        static double f(double x) => 2.0 * x + 1.0;
        const double expected = 6.0;

        Assert.AreEqual(expected, Integration.Integrate(f, IntegrationMethod.MidPointRule, 0, 2, segments: 4), Tol);
        Assert.AreEqual(expected, Integration.Integrate(f, IntegrationMethod.TrapezoidalUniformRule, 0, 2, segments: 4), Tol);
        Assert.AreEqual(expected, Integration.Integrate(f, IntegrationMethod.SimpsonRule3, 0, 2, segments: 4), Tol);
        Assert.AreEqual(expected, Integration.Integrate(f, IntegrationMethod.SimpsonRule8, 0, 2, segments: 6), Tol);
        Assert.AreEqual(expected, Integration.Integrate(f, IntegrationMethod.SimpsonComposite, 0, 2, segments: 8), Tol);
        Assert.AreEqual(expected, Integration.Integrate(f, IntegrationMethod.Romberg, 0, 2, segments: 4), Tol);
    }

    [TestMethod]
    public void Integrate_CubicPolynomial_ExactForAllSimpsonAndRomberg()
    {
        // ∫_0^3 (x^3 - 2x^2 + 3x - 1) dx = 12.75
        static double f(double x) => x * x * x - 2.0 * x * x + 3.0 * x - 1.0;
        const double expected = 12.75;

        Assert.AreEqual(expected, Integration.Integrate(f, IntegrationMethod.SimpsonRule3, 0, 3, segments: 6), Tol);
        Assert.AreEqual(expected, Integration.Integrate(f, IntegrationMethod.SimpsonRule8, 0, 3, segments: 6), Tol);
        Assert.AreEqual(expected, Integration.Integrate(f, IntegrationMethod.SimpsonComposite, 0, 3, segments: 8), Tol);
        Assert.AreEqual(expected, Integration.Integrate(f, IntegrationMethod.Romberg, 0, 3, segments: 8), Tol);
    }

    [TestMethod]
    public void Integrate_SineOverHalfPeriod_HighAccuracy()
    {
        // ∫_0^π sin(x) dx = 2.0
        double resultSimpson = Integration.Integrate(Math.Sin, IntegrationMethod.SimpsonRule3, 0, Math.PI, segments: 200);
        double resultRomberg = Integration.Integrate(Math.Sin, IntegrationMethod.Romberg, 0, Math.PI, segments: 32);

        Assert.AreEqual(2.0, resultSimpson, 1e-8);
        Assert.AreEqual(2.0, resultRomberg, 1e-11);
    }

    // =====================================================================
    // 2. Hybrid FALLBACKS (odd segments / non-multiples / < 8)
    // =====================================================================

    [TestMethod]
    public void SimpsonRule3_OddSegments_UsesTrapezoidFallbackOnLastSegment()
    {
        // f(x) = 3x^2 en [0, 5] con 5 segmentos (h = 1):
        // Tramos 0..4 (Simpson 1/3) = 4^3 = 64.0
        // Tramo 4..5 (Trapecio) = 0.5 * (48 + 75) = 61.5 -> Total = 125.5
        static double f(double x) => 3.0 * x * x;

        double funcResult = Integration.Integrate(f, IntegrationMethod.SimpsonRule3, 0, 5, segments: 5);
        double[] samples = [0, 3, 12, 27, 48, 75];
        double sampleResult = Integration.Integrate(samples, IntegrationMethod.SimpsonRule3, 0, 5, samplingFrequency: 1.0);

        Assert.AreEqual(125.5, funcResult, Tol);
        Assert.AreEqual(125.5, sampleResult, Tol);
    }

    [TestMethod]
    public void SimpsonRule8_Remainders1And2_UsesExactHybridFallback()
    {
        static double f(double x) => 3.0 * x * x;

        // Remainder 1: [0, 4], 4 segmentos -> [0,3] Simpson 3/8 (27) + [3,4] Trapecio (37.5) = 64.5
        double rem1 = Integration.Integrate(f, IntegrationMethod.SimpsonRule8, 0, 4, segments: 4);
        Assert.AreEqual(64.5, rem1, Tol);

        // Remainder 2: [0, 5], 5 segmentos -> [0,3] Simpson 3/8 (27) + [3,5] Simpson 1/3 (98) = 125.0 (exacto)
        double rem2 = Integration.Integrate(f, IntegrationMethod.SimpsonRule8, 0, 5, segments: 5);
        Assert.AreEqual(125.0, rem2, Tol);
    }

    [TestMethod]
    public void SimpsonComposite_FewerThan8Segments_DelegatesToSimpson38()
    {
        // f(x) = x^3 en [0, 2] con 6 segmentos (< 8) -> ∫_0^2 x^3 dx = 4.0
        static double f(double x) => x * x * x;
        double[] samples = [0, 1.0 / 27, 8.0 / 27, 1.0, 64.0 / 27, 125.0 / 27, 8.0];

        Assert.AreEqual(4.0, Integration.Integrate(f, IntegrationMethod.SimpsonComposite, 0, 2, segments: 6), Tol);
        Assert.AreEqual(4.0, Integration.Integrate(samples, IntegrationMethod.SimpsonComposite, 0, 6, samplingFrequency: 3.0), Tol);
    }

    // =====================================================================
    // 3. Absolute Area Integration (absoluteIntegral = true) and negative values
    // =====================================================================

    [TestMethod]
    public void Integrate_NegativeRegions_CompensatesOrAccumulatesAbsoluteArea()
    {
        // ∫_0^(2π) sin(x) dx = 0 (compensado) vs 4.0 (absoluto)
        double net = Integration.Integrate(Math.Sin, IntegrationMethod.SimpsonRule3, 0, 2 * Math.PI, segments: 200, absoluteIntegral: false);
        double abs = Integration.Integrate(Math.Sin, IntegrationMethod.SimpsonRule3, 0, 2 * Math.PI, segments: 200, absoluteIntegral: true);

        Assert.AreEqual(0.0, net, 1e-8);
        Assert.AreEqual(4.0, abs, 1e-3);
    }

    [TestMethod]
    public void TrapezoidalAndRectangles_NegativeSampleEndpoints_AppliesAbsoluteValue()
    {
        // Muestras constantes negativas: [-2, -2, -2, -2] con fs = 2 Hz (3 segmentos, dt = 0.5 -> ancho = 1.5)
        // Área compensada = -3.0 | Área absoluta = +3.0
        double[] samples = [-2.0, -2.0, -2.0, -2.0];

        Assert.AreEqual(3.0, Integration.Integrate(samples, IntegrationMethod.TrapezoidalUniformRule, 0, 3, samplingFrequency: 2.0, absoluteIntegral: true), Tol);
        Assert.AreEqual(3.0, Integration.Integrate(samples, IntegrationMethod.LeftPointRule, 0, 3, samplingFrequency: 2.0, absoluteIntegral: true), Tol);
        Assert.AreEqual(3.0, Integration.Integrate(samples, IntegrationMethod.RightPointRule, 0, 3, samplingFrequency: 2.0, absoluteIntegral: true), Tol);
        Assert.AreEqual(3.0, Integration.Integrate(samples, IntegrationMethod.MidPointRule, 0, 3, samplingFrequency: 2.0, absoluteIntegral: true), Tol);
    }

    // =====================================================================
    // 4. Roundup of segments and padding in Romberg
    // =====================================================================

    [TestMethod]
    public void PaddingQuantity_MatchesExpectedSegmentsAndSamples()
    {
        Assert.AreEqual(1, Integration.PaddingQuantityForFunction(5, IntegrationMethod.SimpsonRule3)); // 5 -> 6
        Assert.AreEqual(0, Integration.PaddingQuantityForFunction(6, IntegrationMethod.SimpsonRule3)); // ya es par
        Assert.AreEqual(2, Integration.PaddingQuantityForFunction(4, IntegrationMethod.SimpsonRule8)); // 4 -> 6
        Assert.AreEqual(3, Integration.PaddingQuantityForFunction(5, IntegrationMethod.Romberg));      // 5 -> 8

        // En muestras (points = segments + 1): solo Romberg requiere padding
        Assert.AreEqual(0, Integration.PaddingQuantityForSamples(6, IntegrationMethod.SimpsonRule3));
        Assert.AreEqual(0, Integration.PaddingQuantityForSamples(5, IntegrationMethod.SimpsonRule8));
        Assert.AreEqual(0, Integration.PaddingQuantityForSamples(6, IntegrationMethod.SimpsonComposite));
        Assert.AreEqual(3, Integration.PaddingQuantityForSamples(6, IntegrationMethod.Romberg)); // 6 pts (5 seg) -> 9 pts (8 seg)
    }

    [TestMethod]
    public void Romberg_FunctionWithRoundupSegments_ComputesValidIntegral()
    {
        // Sin roundup, 5 segmentos devolvería 0.0; con roundup sube a 8 segmentos y calcula ∫_0^2 x^3 dx = 4.0
        static double f(double x) => x * x * x;

        double withoutRoundup = Integration.Integrate(f, IntegrationMethod.Romberg, 0, 2, segments: 5, roundupSegments: false);
        double withRoundup = Integration.Integrate(f, IntegrationMethod.Romberg, 0, 2, segments: 5, roundupSegments: true);

        Assert.AreEqual(0.0, withoutRoundup, Tol);
        Assert.AreEqual(4.0, withRoundup, Tol);
    }

    [TestMethod]
    public void Romberg_SamplesWithPadding_SubtractsAddedRectangleAccurately()
    {
        // 6 muestras constantes de valor -5.0 (5 segmentos, no potencia de 2) a fs = 2.0 Hz -> duración = 2.5 s
        // Área real = -5.0 * 2.5 = -12.5 (o +12.5 con absoluteIntegral = true)
        double[] samples = [-5.0, -5.0, -5.0, -5.0, -5.0, -5.0];

        double noPad = Integration.Integrate(samples, IntegrationMethod.Romberg, 0, 5, samplingFrequency: 2.0, pad: false);
        double withPadSigned = Integration.Integrate(samples, IntegrationMethod.Romberg, 0, 5, samplingFrequency: 2.0, absoluteIntegral: false, pad: true);
        double withPadAbs = Integration.Integrate(samples, IntegrationMethod.Romberg, 0, 5, samplingFrequency: 2.0, absoluteIntegral: true, pad: true);

        Assert.AreEqual(0.0, noPad, Tol);
        Assert.AreEqual(-12.5, withPadSigned, Tol);
        Assert.AreEqual(12.5, withPadAbs, Tol);
    }

    // =====================================================================
    // 5. Subintervals in Arrays and parameter validation
    // =====================================================================
    [TestMethod]
    public void Integrate_SubrangeOfSamples_IntegratesOnlySelectedIndices()
    {
        // Array con ruido en extremos y tramo lineal [2, 4, 6] en índices 1..3 a fs = 1 Hz
        // ∫ entre índice 1 y 3 (2 segmentos): trapecio de [2, 4, 6] = 8.0
        double[] samples = [999.0, 2.0, 4.0, 6.0, -999.0];
        double result = Integration.Integrate(samples, IntegrationMethod.TrapezoidalUniformRule, lowerIndex: 1, upperIndex: 3, samplingFrequency: 1.0);
        Assert.AreEqual(8.0, result, Tol);
    }

    [TestMethod]
    public void Integrate_InvalidInputs_ThrowsExpectedExceptions()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() =>
            Integration.Integrate((Func<double, double>)null!, IntegrationMethod.TrapezoidalUniformRule));

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            Integration.Integrate(Math.Sin, IntegrationMethod.TrapezoidalUniformRule, 0, 1, segments: 0));

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            Integration.Integrate([1.0, 2.0, 3.0], IntegrationMethod.TrapezoidalUniformRule, 0, 2, samplingFrequency: 0));
    }

    // =====================================================================
    // 6. Additional overloads (step, points, span and index limits)
    // =====================================================================

    [TestMethod]
    public void Integrate_WithStepOverload_MatchesSegmentsAndTruncatesRemainder()
    {
        // ∫_0^2 x^2 dx = 8/3 ≈ 2.6666666667
        static double f(double x) => x * x;

        // Paso exacto: [0, 2] con step = 0.25 -> 8 segmentos exactos
        double exactStepResult = Integration.Integrate(f, IntegrationMethod.SimpsonRule3, lowerLimit: 0, upperLimit: 2, step: 0.25);
        Assert.AreEqual(8.0 / 3.0, exactStepResult, Tol);

        // Paso no divisor: [0, 2.1] con step = 0.25 -> trunca a 8 segmentos en [0, 2.0]
        double truncatedStepResult = Integration.Integrate(f, IntegrationMethod.SimpsonRule3, lowerLimit: 0, upperLimit: 2.1, step: 0.25);
        Assert.AreEqual(8.0 / 3.0, truncatedStepResult, Tol);

        // Paso mayor que el intervalo: [0, 0.1] con step = 0.5 -> 0 segmentos -> devuelve 0.0
        double hugeStepResult = Integration.Integrate(f, IntegrationMethod.TrapezoidalUniformRule, lowerLimit: 0, upperLimit: 0.1, step: 0.5);
        Assert.AreEqual(0.0, hugeStepResult, Tol);
    }

    [TestMethod]
    public void Integrate_WithPointsOverload_UsesPointsMinusOneSegments()
    {
        // ∫_0^3 x^3 dx = 81/4 = 20.25
        static double f(double x) => x * x * x;

        // 5 puntos = 4 segmentos (par -> Simpson 1/3 exacto)
        double result5Points = Integration.Integrate(f, IntegrationMethod.SimpsonRule3, lowerLimit: 0, upperLimit: 3, points: (short)5);
        Assert.AreEqual(20.25, result5Points, Tol);

        // 6 puntos = 5 segmentos (impar): sin roundup usa fallback; con roundup sube a 6 segmentos (exacto)
        double result6PointsRoundup = Integration.Integrate(f, IntegrationMethod.SimpsonRule3, lowerLimit: 0, upperLimit: 3, points: (short)6, roundupSegments: true);
        Assert.AreEqual(20.25, result6PointsRoundup, Tol);

        // Menos de 2 puntos lanza ArgumentOutOfRangeException
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            Integration.Integrate(f, IntegrationMethod.TrapezoidalUniformRule, 0, 3, points: (short)1));
    }

    [TestMethod]
    public void Integrate_ReadOnlySpanOverload_AndArrayEdgeCases_BehaveCorrectly()
    {
        // Señal cuadrática y = x^2 en x = [0, 1, 2, 3, 4] (fs = 1 Hz, 4 segmentos) -> ∫_0^4 x^2 dx = 64/3
        double[] samples = [0.0, 1.0, 4.0, 9.0, 16.0];
        ReadOnlySpan<double> span = samples.AsSpan();

        // 1. Sobrecarga directa con ReadOnlySpan<double>
        double spanResult = Integration.Integrate(span, IntegrationMethod.SimpsonRule3, samplingFrequency: 1.0);
        Assert.AreEqual(64.0 / 3.0, spanResult, Tol);

        // 2. Array con upperIndex mayor que array.Length - 1 (se ajusta automáticamente al final del array)
        double clampedUpperResult = Integration.Integrate(samples, IntegrationMethod.SimpsonRule3, lowerIndex: 0, upperIndex: 99, samplingFrequency: 1.0);
        Assert.AreEqual(64.0 / 3.0, clampedUpperResult, Tol);

        // 3. Array con lowerIndex == upperIndex (1 solo punto -> 0 segmentos -> devuelve 0.0)
        double singlePointResult = Integration.Integrate(samples, IntegrationMethod.TrapezoidalUniformRule, lowerIndex: 2, upperIndex: 2, samplingFrequency: 1.0);
        Assert.AreEqual(0.0, singlePointResult, Tol);

        // 4. Array nulo o índices invertidos lanzan excepción
        Assert.ThrowsExactly<ArgumentNullException>(() =>
            Integration.Integrate((double[])null!, IntegrationMethod.TrapezoidalUniformRule));

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            Integration.Integrate(samples, IntegrationMethod.TrapezoidalUniformRule, lowerIndex: 3, upperIndex: 1));
    }
}
