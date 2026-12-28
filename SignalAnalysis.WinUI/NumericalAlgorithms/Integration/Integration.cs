using SignalAnalysis.Contracts.Numerical;
using SignalAnalysis.Enumerations;
using System.Buffers;
using System.Collections.Frozen;
using System.Numerics;

namespace SignalAnalysis.NumericalAlgorithms;

/// <summary>
/// Numerical integration algorithms. Data is expected to be uniformly spaced.
/// </summary>
internal static class Integration
{

    private static readonly FrozenDictionary<IntegrationMethod, IIntegrationStrategy> _strategies =
        new Dictionary<IntegrationMethod, IIntegrationStrategy>
            {
                { IntegrationMethod.LeftPointRule, new LeftPointRuleStrategy() },
                { IntegrationMethod.MidPointRule, new MidPointRuleStrategy() },
                { IntegrationMethod.RightPointRule, new RightPointRuleStrategy() },
                { IntegrationMethod.TrapezoidalUniformRule, new TrapezoidalUniformStrategy() },
                { IntegrationMethod.SimpsonRule3, new SimpsonRule3Strategy() },
                { IntegrationMethod.SimpsonRule8, new SimpsonRule8Strategy() },
                { IntegrationMethod.SimpsonComposite, new SimpsonCompositeStrategy() },
                { IntegrationMethod.Romberg, new RombergStrategy() },
            }.ToFrozenDictionary();

    private static IIntegrationStrategy GetStrategy(IntegrationMethod method)
    {
        if (!_strategies.TryGetValue(method, out var strategy))
            throw new ArgumentOutOfRangeException(nameof(method), $"Unknown integration method: {method}");
        return strategy;
    }

    /// <summary>
    /// Computes the numerical integral of a function
    /// </summary>
    /// <param name="function">Function to be integrated</param>
    /// <param name="method">Integration method from <see cref="IntegrationMethod"> enumeration</param>
    /// <param name="lowerLimit">Integral lower limit</param>
    /// <param name="upperLimit">Integral upper limit</param>
    /// <param name="segments">Number of equal segments the integration interval is divided into</param>
    /// <param name="absoluteIntegral"><see langword="True"/> if the absolute integral value is computed. <see langword="False"/> if positive and negative areas are computed and compensated</param>
    /// <param name="roundupSegments"><see langword="True"/> if the data array should be increased to fit the required algorithm length. <see langword="False"/> (default value) otherwise</param>
    /// <returns>The estimated integral value</returns>
    internal static double Integrate(
        Func<double, double> function,
        IntegrationMethod method = IntegrationMethod.TrapezoidalUniformRule,
        double lowerLimit = 0,
        double upperLimit = 1,
        int segments = 1,
        bool absoluteIntegral = false,
        bool roundupSegments = false)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(segments);

        // This should only be true when we are dealing with real function (not an array transformed into a function)
        if (roundupSegments)
        { 
            segments += PaddingQuantityForFunction(segments, method);
        }

        var strategy = GetStrategy(method);

        return strategy.Compute(
            function,
            lowerLimit,
            upperLimit,
            segments,
            absoluteIntegral);
    }

    /// <summary>
    /// Integrates a function using the step size to determine the number of segments as an integer.
    /// </summary>
    /// <remarks>The upper limit is adjusted to align with the calculated number of segments.</remarks>
    /// <param name="function">The function to integrate.</param>
    /// <param name="method">The numerical integration method.</param>
    /// <param name="lowerLimit">The lower bound of the integration interval.</param>
    /// <param name="upperLimit">The upper bound of the integration interval.</param>
    /// <param name="step">The interval width used to calculate the integration segments.</param>
    /// <param name="absoluteIntegral"><see langword="True"/> if the absolute integral value is computed. <see langword="False"/> if positive and negative areas are computed and compensated</param>
    /// <param name="roundupSegments"><see langword="True"/> if the data array should be increased to fit the required algorithm length. <see langword="False"/> (default value) otherwise</param>
    /// <returns>The numerical integral, or zero when the interval contains no complete segments.</returns>
    internal static double Integrate(
        Func<double, double> function,
        IntegrationMethod method,
        double lowerLimit,
        double upperLimit,
        double step,
        bool absoluteIntegral = false,
        bool roundupSegments = false)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(step);
        int segments = (int)Math.Round((upperLimit - lowerLimit) / step, MidpointRounding.ToZero);
        if (segments <= 0)
            return 0.0;

        double adjustedUpper = lowerLimit + segments * step;
        return Integrate(
            function,
            method,
            lowerLimit,
            adjustedUpper,
            segments,
            absoluteIntegral,
            roundupSegments);
    }

    /// <summary>
    /// Integrates a function over an interval using the number of points to determine the integration segments.
    /// </summary>
    /// <param name="function">The function to integrate.</param>
    /// <param name="method">The numerical integration method.</param>
    /// <param name="lowerLimit">The lower bound of the integration interval.</param>
    /// <param name="upperLimit">The upper bound of the integration interval.</param>
    /// <param name="points">The number of points used by the integration method.</param>
    /// <param name="absoluteIntegral"><see langword="True"/> if the absolute integral value is computed. <see langword="False"/> if positive and negative areas are computed and compensated</param>
    /// <param name="roundupSegments"><see langword="True"/> if the data array should be increased to fit the required algorithm length. <see langword="False"/> (default value) otherwise</param>
    /// <returns>The calculated integral.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when points is less than 2.</exception>
    internal static double Integrate(
        Func<double, double> function,
        IntegrationMethod method,
        double lowerLimit,
        double upperLimit,
        short points,
        bool absoluteIntegral = false,
        bool roundupSegments = false)
    {
        if (points < 2)
            throw new ArgumentOutOfRangeException(nameof(points));

        return Integrate(function, method, lowerLimit, upperLimit, points - 1, absoluteIntegral, roundupSegments);
    }

    /// <summary>
    /// Integrates a range of values in an array using the specified integration method.
    /// </summary>
    /// <remarks>The upper index is limited to the final index in the array. A range containing fewer than two
    /// values returns zero.</remarks>
    /// <param name="array">The sampled values to integrate.</param>
    /// <param name="method">The integration method.</param>
    /// <param name="lowerIndex">The zero-based index of the first value to integrate.</param>
    /// <param name="upperIndex">The zero-based index of the last value to integrate.</param>
    /// <param name="samplingFrequency">The sampling frequency used to calculate the integral.</param>
    /// <param name="absoluteIntegral"><see langword="True"/> if the absolute integral value is computed. <see langword="False"/> if positive and negative areas are computed and compensated</param>
    /// <param name="pad">Whether to pad the data before integration.</param>
    /// <returns>The integral of the selected range.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The lower index is negative or the upper index is less than the lower index.</exception>
    internal static double Integrate(
        double[] array,
        IntegrationMethod method = IntegrationMethod.TrapezoidalUniformRule,
        int lowerIndex = 0,
        int upperIndex = 1,
        double samplingFrequency = 1,
        bool absoluteIntegral = false,
        bool pad = false)
    {
        ArgumentNullException.ThrowIfNull(array);
        
        if (lowerIndex < 0 || upperIndex < lowerIndex)
            throw new ArgumentOutOfRangeException(nameof(lowerIndex));
        
        if (upperIndex >= array.Length)
            upperIndex = array.Length - 1;

        int length = upperIndex - lowerIndex + 1;
        
        if (length < 2)
            return 0.0;

        var span = new ReadOnlySpan<double>(array, lowerIndex, length);
        return Integrate(span, method, samplingFrequency, absoluteIntegral, pad);

        //// Si la API original devolvía un vector con la misma longitud que el array original,
        //// podemos expandir el resultado para cubrir índices fuera del intervalo con NaN.
        //var full = new double[array.Length];
        ////for (int i = 0; i < array.Length; i++) full[i] = double.NaN;
        //for (int i = 0; i < result.Length; i++) full[lowerIndex + i] = result[i];

        //return result;
    }


    /// <summary>
    /// Integrates a sequence of samples using the selected numerical integration method.
    /// </summary>
    /// <remarks>Padding, when enabled, repeats the final sample and removes the artificial contribution from
    /// the returned integral.</remarks>
    /// <param name="samples">The sampled values to integrate.</param>
    /// <param name="method">The numerical integration method to apply.</param>
    /// <param name="samplingFrequency">The number of samples per unit of time.</param>
    /// <param name="absoluteIntegral"><see langword="True"/> if the absolute integral value is computed. <see langword="False"/> if positive and negative areas are computed and compensated</param>
    /// <param name="pad">Whether to pad the samples when required by the selected integration method.</param>
    /// <returns>The calculated integral; returns 0 if fewer than two samples are provided.</returns>
    internal static double Integrate(
        ReadOnlySpan<double> samples,
        IntegrationMethod method = IntegrationMethod.TrapezoidalUniformRule,
        double samplingFrequency = 1,
        bool absoluteIntegral = false,
        bool pad = false)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samplingFrequency);
        if (samples.Length < 2)
            return 0.0;

        var strategy = GetStrategy(method);

        // We only need to pad for methods that require a specific number of segments, such as Simpson's composite and Romberg.
        // Other methods can handle any number of segments without padding.
        int padding = pad ? PaddingQuantityForSamples(samples.Length, method) : 0;
        if (padding == 0)
        {
            return strategy.ComputeFromSamples(samples, samplingFrequency, absoluteIntegral);
        }

        int paddedLength = samples.Length + padding;
        double[] rented = ArrayPool<double>.Shared.Rent(paddedLength);
        try
        {
            Span<double> buffer = rented.AsSpan(0, paddedLength);
            samples.CopyTo(buffer);

            double lastValue = samples[^1];
            buffer[samples.Length..].Fill(lastValue);

            double rawIntegral = strategy.ComputeFromSamples(buffer, samplingFrequency, absoluteIntegral);

            // Restar el rectángulo artificial añadido al final
            double effectiveLast = absoluteIntegral ? Math.Abs(lastValue) : lastValue;
            double addedRectangle = (effectiveLast * padding) / samplingFrequency;

            return rawIntegral - addedRectangle;
        }
        finally
        {
            ArrayPool<double>.Shared.Return(rented);
        }
    }

    /// <summary>
    /// Computes the required padding quantity, in terms of additional needed segments, for each specific integration method.
    /// This function is used for function-based integration methods, ensuring that the number of segments meets the requirements of the chosen numerical method.
    /// </summary>
    /// <param name="segments">Current number of integration segments</param>
    /// <param name="method">Integration method from <see cref="IntegrationMethod"> enumeration</param>
    /// <returns>The number of additional segments that should be added.</returns>
    internal static int PaddingQuantityForFunction (int segments, IntegrationMethod method = IntegrationMethod.TrapezoidalUniformRule)
    {
        if (segments < 1)
            return 0;

        int targetSegments = method switch
        {
            IntegrationMethod.SimpsonRule3 => (segments % 2 == 0) ? segments : segments + 1,
            IntegrationMethod.SimpsonRule8 => (segments % 3 == 0) ? segments : segments + (3 - segments % 3),
            IntegrationMethod.SimpsonComposite => Math.Max(8, segments),
            IntegrationMethod.Romberg => (int)BitOperations.RoundUpToPowerOf2((uint)segments),
            _ => segments
        };

        return targetSegments - segments;
    }

    /// <summary>
    /// Calculates the number of padding samples required to obtain a valid segment count for the specified integration
    /// method.
    /// </summary>
    /// <remarks>Composite Simpson methods use at least eight segments. Romberg integration uses the next
    /// power of two; other methods require no additional segments.</remarks>
    /// <param name="points">The number of samples.</param>
    /// <param name="method">The <see cref="IntegrationMethod"> used to determine the required sample count.</param>
    /// <returns>The number of segments to add, or zero when fewer than two samples are provided.</returns>
    internal static int PaddingQuantityForSamples(int points, IntegrationMethod method = IntegrationMethod.TrapezoidalUniformRule)
    {
        if (points < 2)
            return 0;

        int segments = points - 1;
        
        int targetSegments = method switch
        {
            // IntegrationMethod.SimpsonComposite => Math.Max(8, segments),
            IntegrationMethod.Romberg => (int)BitOperations.RoundUpToPowerOf2((uint)segments),
            _ => segments // SimpsonRule3, SimpsonRule8, and SimpsonComposite already handle padding internally, so we don't need to add extra segments here.
        };

        return targetSegments - segments;
    }
}
