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
        
        if (lowerLimit >= upperLimit) return 0;

        double step = (upperLimit - lowerLimit) / segments;
        double result = 0.0;

        // Handle the case where the number of segments is odd by using Simpson's rule for the first (segments - 1) segments and the trapezoidal rule for the last segment
        int remainder = segments % 2;
        int simpsonSegments = segments - remainder;

        // Simpson's 1/3 rule for the first (segments - remainder) segments
        if (simpsonSegments >= 2)
        {
            double simpsonUpper = upperLimit - (remainder * step);
            double simpsonSum = functionAbs(lowerLimit) + functionAbs(simpsonUpper);

            for (int i = 1; i < simpsonSegments; i++)
            {
                double x = lowerLimit + i * step;
                int coefficient = (i % 2 == 0) ? 2 : 4;     // Equivalent to (2 << (i % 2)) but more readable
                simpsonSum += coefficient * functionAbs(x);
            }

            result += simpsonSum * step / 3.0;
        }

        // Trapezoidal uniform rule for the last segment if the number of segments is odd
        if (remainder == 1)
        {
            double trapLower = upperLimit - step;
            result += step * (functionAbs(trapLower) + functionAbs(upperLimit)) / 2.0;
        }

        return result;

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
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samplingFrequency);

        int n = samples.Length;

        if (n < 2)
        {
            return 0.0;
        }

        double step = 1.0 / samplingFrequency;
        double result = 0.0;

        // Simpson's 1/3 Rule requires an even number of segments (odd number of samples).
        // If the number of samples is odd, we will apply Simpson's rule to the first (n - 1) samples and use the trapezoidal rule for the last segment.
        int segments = n - 1;
        int remainder = segments % 2;
        int simpsonSegments = segments - remainder;

        // Simpson's 1/3 rule for the first (segments - remainder) segments
        if (simpsonSegments >= 2)
        {
            double simpsonSum = functionAbs(samples[0]) + functionAbs(samples[simpsonSegments]);

            for (int i = 1; i < simpsonSegments; i++)
            {
                int coefficient = (i % 2 == 0) ? 2 : 4;
                simpsonSum += coefficient * functionAbs(samples[i]);
            }

            result += simpsonSum * step / 3.0;
        }

        // Trapezoidal uniform rule for the last segment if the number of segments is odd
        if (remainder == 1)
        {
            result += step * (functionAbs(samples[^2]) + functionAbs(samples[^1])) / 2.0;
        }


        return result;

        double functionAbs(double val) => absoluteIntegral ? Math.Abs(val) : val;
    }
}
