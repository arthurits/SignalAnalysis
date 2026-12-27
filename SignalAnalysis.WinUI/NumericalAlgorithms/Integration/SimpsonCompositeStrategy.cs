using SignalAnalysis.Contracts.Numerical;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SignalAnalysis.NumericalAlgorithms;

public sealed class SimpsonCompositeStrategy : IIntegrationStrategy
{
    private static readonly SimpsonRule8Strategy _fallbackStrategy = new();

    /// <summary>
    /// Computes the numerical integral using Simpson's composite rule. Data is assumed to be uniformly spaced.
    /// </summary>
    /// <param name="function">Function to be integrated</param>
    /// <param name="lowerLimit">Integral lower limit</param>
    /// <param name="upperLimit">Integral upper limit</param>
    /// <param name="segments">Number of equal segments the integration interval is divided into</param>
    /// <param name="absoluteIntegral"><see langword="True"/> if the absolute integral value is computed. False if positive and negative areas are computed and compensated</param>
    /// <seealso cref="https://en.wikipedia.org/wiki/Simpson%27s_rule"/>
    /// <seealso cref="http://mathforcollege.com/nm/mws/gen/07int/mws_gen_int_txt_simpson3by8.pdf"/>
    /// <returns>The estimated integral value</returns>
    /// <exception cref="ArgumentNullException"><paramref name="function"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="segments"/> is less than or equal to zero.</exception>
    public double Compute(Func<double, double> function, double lowerLimit, double upperLimit, int segments, bool absoluteIntegral)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(segments);

        if (lowerLimit >= upperLimit) return 0.0;

        // If the number of segments is less than 8, use Simpson's 3/8 rule instead
        if (segments < 8)
        {
            return _fallbackStrategy.Compute(function, lowerLimit, upperLimit, segments, absoluteIntegral);
        }

        double step = (upperLimit - lowerLimit) / segments;

        double result = 17.0 * (functionAbs(lowerLimit) + functionAbs(upperLimit))
                      + 59.0 * (functionAbs(lowerLimit + step) + functionAbs(upperLimit - step))
                      + 43.0 * (functionAbs(lowerLimit + 2.0 * step) + functionAbs(upperLimit - 2.0 * step))
                      + 49.0 * (functionAbs(lowerLimit + 3.0 * step) + functionAbs(upperLimit - 3.0 * step));

        for (int i = 4; i < segments - 3; i++)
        {
            double x = lowerLimit + i * step;
            result += 48.0 * functionAbs(x);
        }

        return result * step / 48.0;

        double functionAbs(double x) => absoluteIntegral ? Math.Abs(function(x)) : function(x);
    }

    /// <summary>
    /// Computes the numerical integral of uniformly sampled values.
    /// </summary>
    /// <param name="samples">The sampled values.</param>
    /// <param name="samplingFrequency">The number of samples per unit of time.</param>
    /// <param name="absoluteIntegral">Whether each sample is converted to its absolute value before integration.</param>
    /// <returns>The estimated integral, or the Simpson's 3/8 rule result when fewer than eight segments are available.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the <paramref name="samplingFrequency"/> is negative or zero.</exception>
    public double ComputeFromSamples(ReadOnlySpan<double> samples, double samplingFrequency, bool absoluteIntegral)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samplingFrequency);

        int n = samples.Length;
        int segments = n - 1;

        if (segments < 8)
        {
            return _fallbackStrategy.ComputeFromSamples(samples, samplingFrequency, absoluteIntegral);
        }

        double result = 17.0 * (functionAbs(samples[0]) + functionAbs(samples[^1]))
                      + 59.0 * (functionAbs(samples[1]) + functionAbs(samples[^2]))
                      + 43.0 * (functionAbs(samples[2]) + functionAbs(samples[^3]))
                      + 49.0 * (functionAbs(samples[3]) + functionAbs(samples[^4]));

        for (int i = 4; i < segments - 3; i++)
        {
            result += 48.0 * functionAbs(samples[i]);
        }

        double step = 1.0 / samplingFrequency;
        return result * step / 48.0;

        double functionAbs(double x) => absoluteIntegral ? Math.Abs(x) : x;
    }
}
