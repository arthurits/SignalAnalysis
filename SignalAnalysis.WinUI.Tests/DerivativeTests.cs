using SignalAnalysis.Enumerations;
using SignalAnalysis.NumericalAlgorithms;

namespace SignalAnalysis.WinUI.Tests;

[TestClass]
public class DerivativeTests
{
    private const double Tol = 1e-10;

    // =====================================================================
    // 1. Analytic precision with linear and polynomial functions
    // =====================================================================

    [TestMethod]
    public void Derivate_LinearFunction_AllMethodsExactOnInteriorPoints()
    {
        // f(x) = 3x + 5 -> f'(x) = 3.0 en todo el dominio
        static double f(double x) => 3.0 * x + 5.0;
        const double expected = 3.0;

        foreach (DerivativeMethod method in Enum.GetValues<DerivativeMethod>())
        {
            double[] dy = Derivative.Derivate(f, method, lowerLimit: 0.0, upperLimit: 10.0, segments: 10);

            Assert.HasCount(11, dy, $"Incorrect length in {method}");

            for (int i = 0; i < dy.Length; i++)
            {
                if (!double.IsNaN(dy[i]))
                {
                    Assert.AreEqual(expected, dy[i], Tol, $"Error in {method} index {i}");
                }
            }
        }
    }

    [TestMethod]
    public void Derivate_QuadraticFunction_ExactForCenteredAndSavitzkyGolay()
    {
        // f(x) = 2x^2 - 4x + 1 -> f'(x) = 4x - 4
        // Tanto las diferencias centradas como SG (lineal/cuadrático y cúbico/cuártico) son exactos para parábolas
        static double f(double x) => 2.0 * x * x - 4.0 * x + 1.0;
        static double df(double x) => 4.0 * x - 4.0;

        DerivativeMethod[] exactQuadraticMethods =
        [
            DerivativeMethod.CenteredThreePoint,
                DerivativeMethod.CenteredFivePoint,
                DerivativeMethod.CenteredSevenPoint,
                DerivativeMethod.CenteredNinePoint,
                DerivativeMethod.SGLinearThreePoint,
                DerivativeMethod.SGLinearFivePoint,
                DerivativeMethod.SGLinearSevenPoint,
                DerivativeMethod.SGLinearNinePoint,
                DerivativeMethod.SGCubicFivePoint,
                DerivativeMethod.SGCubicSevenPoint,
                DerivativeMethod.SGCubicNinePoint
        ];

        foreach (var method in exactQuadraticMethods)
        {
            double[] dy = Derivative.Derivate(f, method, lowerLimit: 0.0, upperLimit: 10.0, segments: 10);

            for (int i = 0; i < dy.Length; i++)
            {
                if (!double.IsNaN(dy[i]))
                {
                    double x = i * 1.0;
                    Assert.AreEqual(df(x), dy[i], Tol, $"Error in {method} at x={x}");
                }
            }
        }
    }

    [TestMethod]
    public void Derivate_CubicFunction_ExactForHigherOrderAndSGCubic_SmoothingBiasInSGLinear()
    {
        // f(x) = x^3 -> f'(x) = 3x^2
        // Centered 5/7/9 y SGCubic 5/7/9 tienen error de truncamiento O(h^4) o superior -> exactos para cúbicas
        static double f(double x) => x * x * x;
        static double df(double x) => 3.0 * x * x;

        DerivativeMethod[] exactCubicMethods =
        [
            DerivativeMethod.CenteredFivePoint,
                DerivativeMethod.CenteredSevenPoint,
                DerivativeMethod.CenteredNinePoint,
                DerivativeMethod.SGCubicFivePoint,
                DerivativeMethod.SGCubicSevenPoint,
                DerivativeMethod.SGCubicNinePoint
        ];

        foreach (var method in exactCubicMethods)
        {
            double[] dy = Derivative.Derivate(f, method, lowerLimit: 0.0, upperLimit: 10.0, segments: 10);

            for (int i = 0; i < dy.Length; i++)
            {
                if (!double.IsNaN(dy[i]))
                {
                    double x = i * 1.0;
                    Assert.AreEqual(df(x), dy[i], Tol, $"Fallo en {method} en x={x}");
                }
            }
        }

        // SGLinear5 ajusta una parábola por mínimos cuadrados -> suaviza el término cúbico en x=5 (f'(5)=75, SGLinear5 da 78.4)
        double[] sgLinear5 = Derivative.Derivate(f, DerivativeMethod.SGLinearFivePoint, 0.0, 10.0, segments: 10);
        Assert.AreEqual(78.4, sgLinear5[5], Tol);
    }

    // =====================================================================
    // 2. Minimum boundary points (NaN) and minimum window sizes by method
    // =====================================================================

    [TestMethod]
    public void Derivate_BoundaryPoints_AreSetToNaNAccordingToStencilWidth()
    {
        static double f(double x) => x * x;

        // Backward: índice 0 es NaN, resto válidos
        double[] back = Derivative.Derivate(f, DerivativeMethod.BackwardOnePoint, 0, 4, segments: 4);
        Assert.IsTrue(double.IsNaN(back[0]));
        Assert.IsFalse(double.IsNaN(back[^1]));

        // Forward: último índice es NaN, resto válidos
        double[] fwd = Derivative.Derivate(f, DerivativeMethod.ForwardOnePoint, 0, 4, segments: 4);
        Assert.IsFalse(double.IsNaN(fwd[0]));
        Assert.IsTrue(double.IsNaN(fwd[^1]));

        // Centered 5 / SGCubic 5: 2 NaN al inicio y 2 al final
        double[] c5 = Derivative.Derivate(f, DerivativeMethod.CenteredFivePoint, 0, 6, segments: 6);
        Assert.IsTrue(double.IsNaN(c5[0]) && double.IsNaN(c5[1]));
        Assert.IsFalse(double.IsNaN(c5[2]) || double.IsNaN(c5[3]) || double.IsNaN(c5[4]));
        Assert.IsTrue(double.IsNaN(c5[5]) && double.IsNaN(c5[6]));

        // Centered 9 / SGCubic 9: 4 NaN al inicio y 4 al final
        double[] c9 = Derivative.Derivate(f, DerivativeMethod.CenteredNinePoint, 0, 10, segments: 10);
        for (int i = 0; i < 4; i++) Assert.IsTrue(double.IsNaN(c9[i]));
        for (int i = 4; i <= 6; i++) Assert.IsFalse(double.IsNaN(c9[i]));
        for (int i = 7; i <= 10; i++) Assert.IsTrue(double.IsNaN(c9[i]));
    }

    [TestMethod]
    public void Derivate_InsufficientPointsForStencil_ReturnsAllNaN()
    {
        // Con 4 muestras (3 segmentos), un método de 5 o 9 puntos debe devolver todo NaN sin lanzar excepción
        double[] shortSamples = [1.0, 2.0, 3.0, 4.0];

        double[] res5 = Derivative.Derivate(shortSamples, DerivativeMethod.CenteredFivePoint, 0, 3, samplingFrequency: 1.0);
        double[] res9 = Derivative.Derivate(shortSamples, DerivativeMethod.SGCubicNinePoint, 0, 3, samplingFrequency: 1.0);

        Assert.HasCount(4, res5);
        Assert.HasCount(4, res9);
        foreach (double v in res5) Assert.IsTrue(double.IsNaN(v));
        foreach (double v in res9) Assert.IsTrue(double.IsNaN(v));
    }

    // =====================================================================
    // 3. Sampling Frequency, Subranges, and Overloads (step / points)
    // =====================================================================

    [TestMethod]
    public void Derivate_SampledSignalWithSamplingFrequency_ScalesCorrectly()
    {
        // Señal y(t) = 5t^2 muestreada a fs = 10 Hz (dt = 0.1 s) en t = 0, 0.1, 0.2, 0.3, 0.4
        // y = [0.00, 0.05, 0.20, 0.45, 0.80] -> dy/dt = 10t -> en t = 0.2 (índice 2) debe valer 2.0
        double[] samples = [0.00, 0.05, 0.20, 0.45, 0.80];

        double[] dy = Derivative.Derivate(samples, DerivativeMethod.CenteredFivePoint, lowerIndex: 0, upperIndex: 4, samplingFrequency: 10.0);

        Assert.AreEqual(2.0, dy[2], Tol);
    }

    [TestMethod]
    public void Derivate_SubrangeOfSamples_LeavesOutsideIndicesAsNaN()
    {
        // Array de 7 muestras; derivamos solo el subrango [1..5] (5 muestras) con CenteredThreePoint
        // Índices 0 y 6 están fuera del subrango -> NaN
        // Índices 1 y 5 son bordes del subrango -> NaN
        // Índices 2, 3, 4 son interiores -> válidos
        double[] samples = [0.0, 1.0, 4.0, 9.0, 16.0, 25.0, 36.0];

        double[] dy = Derivative.Derivate(samples, DerivativeMethod.CenteredThreePoint, lowerIndex: 1, upperIndex: 5, samplingFrequency: 1.0);

        Assert.HasCount(7, dy);
        Assert.IsTrue(double.IsNaN(dy[0]));
        Assert.IsTrue(double.IsNaN(dy[1]));
        Assert.AreEqual(4.0, dy[2], Tol);  // d(x^2)/dx en x=2 -> 4
        Assert.AreEqual(6.0, dy[3], Tol);  // d(x^2)/dx en x=3 -> 6
        Assert.AreEqual(8.0, dy[4], Tol);  // d(x^2)/dx en x=4 -> 8
        Assert.IsTrue(double.IsNaN(dy[5]));
        Assert.IsTrue(double.IsNaN(dy[6]));
    }

    [TestMethod]
    public void Derivate_StepAndPointsOverloads_MatchExpectedDiscretization()
    {
        // f(x) = x^2 en [0, 4] -> f'(x) = 2x
        static double f(double x) => x * x;

        // Sobrecarga step = 1.0 -> 4 segmentos (5 puntos: x = 0, 1, 2, 3, 4)
        double[] byStep = Derivative.Derivate(f, DerivativeMethod.CenteredThreePoint, lowerLimit: 0.0, upperLimit: 4.0, step: 1.0);
        Assert.HasCount(5, byStep);
        Assert.AreEqual(4.0, byStep[2], Tol); // x = 2

        // Sobrecarga points = 5 -> 4 segmentos (5 puntos: x = 0, 1, 2, 3, 4)
        double[] byPoints = Derivative.Derivate(f, DerivativeMethod.CenteredThreePoint, lowerLimit: 0.0, upperLimit: 4.0, points: (short)5);
        Assert.HasCount(5, byPoints);
        Assert.AreEqual(4.0, byPoints[2], Tol); // x = 2
    }

    // =====================================================================
    // 4. Invalid parameter validation
    // =====================================================================
    [TestMethod]
    public void Derivate_InvalidInputs_ThrowsExpectedExceptions()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() =>
            Derivative.Derivate((Func<double, double>)null!, DerivativeMethod.CenteredThreePoint));
        Assert.ThrowsExactly<ArgumentNullException>(() =>
            Derivative.Derivate((double[])null!, DerivativeMethod.CenteredThreePoint));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            Derivative.Derivate(Math.Sin, DerivativeMethod.CenteredThreePoint, 0, 1, segments: 0));
        Assert.ThrowsExactly<ArgumentException>(() =>
            Derivative.Derivate(Math.Sin, DerivativeMethod.CenteredThreePoint, lowerLimit: 2, upperLimit: 1, segments: 4));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            Derivative.Derivate([1.0, 2.0, 3.0], DerivativeMethod.CenteredThreePoint, 0, 2, samplingFrequency: 0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            Derivative.Derivate([1.0, 2.0, 3.0], DerivativeMethod.CenteredThreePoint, lowerIndex: 2, upperIndex: 1));
    }

}
