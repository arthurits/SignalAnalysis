using SignalAnalysis.Contracts.Numerical;

namespace SignalAnalysis.NumericalAlgorithms;

public sealed class TrapezoidalUniformRule : IIntegrationStrategy
{
    /// <summary>
    /// Computes the numerical integral using the trapezoidal rule. Data is assumed to be uniformly spaced.
    /// </summary>
    /// <param name="function">Function to be integrated</param>
    /// <param name="lowerLimit">Integral lower limit</param>
    /// <param name="upperLimit">Integral upper limit</param>
    /// <param name="segments">Number of equal segments the integration interval is divided into</param>
    /// <param name="absoluteIntegral"><see langword="True"/> if the absolute integral value is computed. False if positive and negative areas are computed and compensated</param>
    /// <returns>The estimated integral value or zero when no segments are specified or the integration interval is invalid</returns>
    public double Compute(Func<double, double> function, double lowerLimit, double upperLimit, int segments, bool absoluteIntegral)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(segments);

        if (segments == 0 || lowerLimit >= upperLimit) return 0;

        double result = (functionAbs(lowerLimit) + functionAbs(upperLimit)) / 2;

        double step = (upperLimit - lowerLimit) / segments;
        double x = lowerLimit;

        for (int i = 1; i < segments; i++)
        {
            x += step;
            result += functionAbs(x);
        }
        return step * result;

        double functionAbs(double x) => absoluteIntegral ? Math.Abs(function(x)) : function(x);
    }

    /// <summary>
    /// Computes the integral estimate from uniformly sampled values using the trapezoidal rule
    /// </summary>
    /// <remarks>The result is the sum of the sample values, or their absolute values when requested,
    /// multiplied by the sampling interval.</remarks>
    /// <param name="samples">The sampled values used to calculate the integral.</param>
    /// <param name="samplingFrequency">The number of samples per unit of time.</param>
    /// <param name="absoluteIntegral">Whether to integrate the absolute value of each sample.</param>
    /// <returns>The estimated integral or zero when fewer than two samples are provided.</returns>
    public double ComputeFromSamples(ReadOnlySpan<double> samples, double samplingFrequency, bool absoluteIntegral)
    {
        int n = samples.Length;

        if (n < 2)
        {
            return 0.0;
        }

        var result = (samples[0] + samples[n - 1]) / 2.0;
        
        for (int i = 1; i < n - 1; i++)
        {
            result += absoluteIntegral ? Math.Abs(samples[i]) : samples[i];
        }

        double step = 1.0 / samplingFrequency;
        return step * result;
    }
}
