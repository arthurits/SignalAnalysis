using SignalAnalysis.Contracts.Numerical;
using SignalAnalysis.Enumerations;
using System.Collections.Frozen;

namespace SignalAnalysis.NumericalAlgorithms;

/// <summary>
/// Class exposing overloads for deriving functions and arrays.
/// Internally delegates to concrete strategies.
/// </summary>
internal static class Derivative
{
    private static readonly FrozenDictionary<DerivativeMethod, IDerivativeStrategy> _strategies =
            new Dictionary<DerivativeMethod, IDerivativeStrategy>
            {
                    { DerivativeMethod.BackwardOnePoint, new BackwardOnePointStrategy() },
                    { DerivativeMethod.ForwardOnePoint, new ForwardOnePointStrategy() },
                    { DerivativeMethod.CenteredThreePoint, new CenteredThreePointStrategy() },
                    { DerivativeMethod.CenteredFivePoint, new CenteredFivePointStrategy() },
                    { DerivativeMethod.CenteredSevenPoint, new CenteredSevenPointStrategy() },
                    { DerivativeMethod.CenteredNinePoint, new CenteredNinePointStrategy() },
                    { DerivativeMethod.SGLinearThreePoint, new SGLinearThreePointStrategy() },
                    { DerivativeMethod.SGLinearFivePoint, new SGLinearFivePointStrategy() },
                    { DerivativeMethod.SGLinearSevenPoint, new SGLinearSevenPointStrategy() },
                    { DerivativeMethod.SGLinearNinePoint, new SGLinearNinePointStrategy() },
                    { DerivativeMethod.SGCubicFivePoint, new SGCubicFivePointStrategy() },
                    { DerivativeMethod.SGCubicSevenPoint, new SGCubicSevenPointStrategy() },
                    { DerivativeMethod.SGCubicNinePoint, new SGCubicNinePointStrategy() },
            }.ToFrozenDictionary();

    private static IDerivativeStrategy GetStrategy(DerivativeMethod method)
    {
        if (!_strategies.TryGetValue(method, out var strategy))
            throw new ArgumentOutOfRangeException(nameof(method), $"Unknown derivative method: {method}");

        return strategy;
    }

    /// <summary>
    /// Calculates numerical derivatives of a function over an interval.
    /// </summary>
    /// <remarks>Throws an <see cref="ArgumentNullException"/> when <paramref name="function"/> is <see langword="null"/>.</remarks>
    /// <param name="function">The function to differentiate.</param>
    /// <param name="method">The numerical derivative method.</param>
    /// <param name="lowerLimit">The lower bound of the interval.</param>
    /// <param name="upperLimit">The upper bound of the interval.</param>
    /// <param name="segments">The number of segments into which the interval is divided.</param>
    /// <returns>The calculated derivative values.</returns>
    public static double[] Derivate(
        Func<double, double> function,
        DerivativeMethod method = DerivativeMethod.CenteredThreePoint,
        double lowerLimit = 0,
        double upperLimit = 1,
        int segments = 1)
    {
        ArgumentNullException.ThrowIfNull(function);
        var strat = GetStrategy(method);
        return strat.Compute(function, lowerLimit, upperLimit, segments);
    }

    /// <summary>
    /// Calculates derivative values for a function over an interval using evenly spaced steps.
    /// </summary>
    /// <remarks>The upper bound is adjusted to the final point that fits within the requested interval at the
    /// specified step.</remarks>
    /// <param name="function">The function to differentiate.</param>
    /// <param name="method">The numerical differentiation method.</param>
    /// <param name="lowerLimit">The lower bound of the integration interval.</param>
    /// <param name="upperLimit">The upper bound of the integration interval.</param>
    /// <param name="step">The distance between adjacent derivative points.</param>
    /// <returns>An array containing the derivative values.</returns>
    public static double[] Derivate(
        Func<double, double> function,
        DerivativeMethod method,
        double lowerLimit,
        double upperLimit,
        double step)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(step);

        int segments = (int)Math.Round((upperLimit - lowerLimit) / step, MidpointRounding.ToZero);
        double adjustedUpper = lowerLimit + segments * step;

        return Derivate(function, method, lowerLimit, adjustedUpper, segments);
    }

    /// <summary>
    /// Calculates derivative values for a function over the specified interval.
    /// </summary>
    /// <param name="function">The function whose derivative values are calculated.</param>
    /// <param name="method">The numerical method used to calculate the derivatives.</param>
    /// <param name="lowerLimit">The lower bound of the interval.</param>
    /// <param name="upperLimit">The upper bound of the interval.</param>
    /// <param name="points">The number of points at which derivatives are calculated.</param>
    /// <returns>An array containing the calculated derivative values.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="points" /> is less than 2.</exception>
    public static double[] Derivate(
        Func<double, double> function,
        DerivativeMethod method,
        double lowerLimit,
        double upperLimit,
        short points)
    {
        if (points < 2)
            throw new ArgumentOutOfRangeException(nameof(points));
        
        return Derivate(function, method, lowerLimit, upperLimit, points - 1);
    }

    /// <summary>
    /// Calculates numerical derivatives for the specified range of a data array.
    /// </summary>
    /// <param name="array">The source data array.</param>
    /// <param name="method">The numerical differentiation method.</param>
    /// <param name="lowerIndex">The zero-based starting index of the range.</param>
    /// <param name="upperIndex">The zero-based ending index of the range.</param>
    /// <param name="samplingFrequency">The sampling frequency used to scale the derivatives.</param>
    /// <returns>An array with the original length, containing derivatives over the selected range and <see cref="double.NaN"/>
    /// outside that range.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="lowerIndex"/> is negative or greater than <paramref name="upperIndex"/>.</exception>
    public static double[] Derivate(
        double[] array,
        DerivativeMethod method = DerivativeMethod.CenteredThreePoint,
        int lowerIndex = 0,
        int upperIndex = 1,
        double samplingFrequency = 1)
    {
        ArgumentNullException.ThrowIfNull(array);
        if (lowerIndex < 0 || upperIndex < lowerIndex)
            throw new ArgumentOutOfRangeException(nameof(lowerIndex));
        if (upperIndex >= array.Length)
            upperIndex = array.Length - 1;

        int length = upperIndex - lowerIndex + 1;
        
        if (length <= 0)
            return [];

        var span = new ReadOnlySpan<double>(array, lowerIndex, length);
        var result = Derivate(
            span,
            method,
            samplingFrequency);

        // Si la API original devolvía un vector con la misma longitud que el array original,
        // podemos expandir el resultado para cubrir índices fuera del intervalo con NaN.
        var full = new double[array.Length];
        Array.Fill(full, double.NaN);
        
        result.AsSpan().CopyTo(full.AsSpan(lowerIndex, result.Length));

        return full;
    }

    /// <summary>
    /// Calculates the numerical derivative of a sequence of samples.
    /// </summary>
    /// <remarks>Throws an <see cref="ArgumentOutOfRangeException"/> when <paramref name="samplingFrequency"/>
    /// is zero or negative.</remarks>
    /// <param name="samples">The sample values to differentiate.</param>
    /// <param name="method">The finite-difference method used to calculate the derivative.</param>
    /// <param name="samplingFrequency">The number of samples per unit time.</param>
    /// <returns>An array containing the derivative values, or an empty array if fewer than two samples are provided.</returns>
    public static double[] Derivate(
        ReadOnlySpan<double> samples,
        DerivativeMethod method = DerivativeMethod.CenteredThreePoint,
        double samplingFrequency = 1)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samplingFrequency);
        if (samples.Length < 2)
            return [];

        var strategy = GetStrategy(method);
        return strategy.ComputeFromSamples(samples, samplingFrequency);
    }
}
