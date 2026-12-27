using SignalAnalysis.Contracts.Numerical;

namespace SignalAnalysis.NumericalAlgorithms;

public sealed class SimpsonRule3Strategy : IIntegrationStrategy
{
    /// <summary>
    /// Computes the numerical integral using Simpson's 1/3 rule. Data is assumed to be uniformly spaced.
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

        if (segments % 2 != 0)
            throw new ArgumentException("Simpson's 1/3 rule requires an even number of segments.", nameof(segments));
        
        if (segments == 0 || lowerLimit >= upperLimit) return 0;

        double result = functionAbs(lowerLimit) + functionAbs(upperLimit);
        double step = (upperLimit - lowerLimit) / segments;

        for (int i = 1; i < segments; i++)
        {
            double x = lowerLimit + i * step;
            int coefficient = (i % 2 == 0) ? 2 : 4;     // Equivalent to (2 << (i % 2)) but more readable
            result += coefficient * functionAbs(x);
        }

        return result * step / 3;

        double functionAbs(double x) => absoluteIntegral ? Math.Abs(function(x)) : function(x);
    }

    /// <summary>
    /// Computes the numerical integral of sampled values using Simpson's 1/3 rule.
    /// </summary>
    /// <param name="samples">The sampled values.</param>
    /// <param name="samplingFrequency">The number of samples per unit of the independent variable.</param>
    /// <param name="absoluteIntegral">Whether each sample value is evaluated by its absolute value.</param>
    /// <returns>The estimated integral, or zero when fewer than two samples are provided.</returns>
    /// <exception cref="ArgumentException">The number of segments is odd or fewer than two.</exception>
    public double ComputeFromSamples(ReadOnlySpan<double> samples, double samplingFrequency, bool absoluteIntegral)
    {
        int n = samples.Length;
        int segments = n - 1;

        if (segments < 2 || segments % 2 != 0)
        {
            throw new ArgumentException("Simpson's 1/3 rule requires an even number of segments.");
        }

        if (n < 2)
        {
            return 0.0;
        }

        double result = functionAbs(samples[0]) + functionAbs(samples[^1]);

        for (int i = 1; i < n - 1; i++)
        {
            int coefficient = (i % 2 == 0) ? 2 : 4;
            result += coefficient * functionAbs(samples[i]);
        }

        double step = 1.0 / samplingFrequency;
        return result * step / 3.0;

        double functionAbs(double val) => absoluteIntegral ? Math.Abs(val) : val;
    }
}
