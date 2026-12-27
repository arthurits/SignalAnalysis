using SignalAnalysis.Contracts.Numerical;

namespace SignalAnalysis.NumericalAlgorithms;

public sealed class MidPointRuleStrategy : IIntegrationStrategy
{

    /// <summary>
    /// Computes the numerical integral using the mid-point rule. Data is assumed to be uniformly spaced.
    /// </summary>
    /// <param name="function">Function to be integrated</param>
    /// <param name="lowerLimit">Integral lower limit</param>
    /// <param name="upperLimit">Integral upper limit</param>
    /// <param name="segments">Number of equal segments the integration interval is divided into</param>
    /// <param name="absoluteIntegral"><see langword="True"/> if the absolute integral value is computed. False if positive and negative areas are computed and compensated</param>
    /// <returns>The estimated integral value or zero when no segments are specified or the integration interval is invalid</returns>
    /// <exception cref="ArgumentNullException">Thrown when the <paramref name="function"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the <paramref name="segments"/> is negative or zero.</exception>
    public double Compute(Func<double, double> function, double lowerLimit, double upperLimit, int segments = 1, bool absoluteIntegral = false)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(segments);

        if (segments == 0 || lowerLimit >= upperLimit) return 0;

        double result = 0.0;
        double step = (upperLimit - lowerLimit) / segments;

        for (int i = 0; i < segments; i++)
        {
            double x = lowerLimit + (i + 0.5) * step;
            result += absoluteIntegral ? Math.Abs(function(x)) : function(x);
        }

        return step * result;
    }

    /// <summary>
    /// Computes the integral estimate from uniformly sampled values using the mid-point rule
    /// </summary>
    /// <remarks>The result is the sum of the sample values, or their absolute values when requested,
    /// multiplied by the sampling interval.</remarks>
    /// <param name="samples">The sampled values used to calculate the integral.</param>
    /// <param name="samplingFrequency">The number of samples per unit of time.</param>
    /// <param name="absoluteIntegral">Whether to integrate the absolute value of each sample.</param>
    /// <returns>The estimated integral or zero when no samples are provided.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the <paramref name="samplingFrequency"/> is negative or zero.</exception>
    public double ComputeFromSamples(ReadOnlySpan<double> samples, double samplingFrequency, bool absoluteIntegral)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samplingFrequency);

        int n = samples.Length;
        if (n < 2)
        {
            return 0.0;
        }

        double result = 0.0;

        for (int i = 0; i < n - 1; i++)
        {
            var midSample = (samples[i] + samples[i + 1]) / 2.0;
            result += absoluteIntegral ? Math.Abs(midSample) : midSample;
        }

        double step = 1.0 / samplingFrequency;
        return step * result;
    }
}
