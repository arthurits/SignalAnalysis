using SignalAnalysis.Contracts.Numerical;

namespace SignalAnalysis.NumericalAlgorithms;

public sealed class SimpsonRule8Strategy : IIntegrationStrategy
{
    /// <summary>
    /// Computes the definite integral of a function using a combination of Simpson's 3/8, Simpson's 1/3, and
    /// trapezoidal rules.
    /// </summary>
    /// <remarks>The method applies Simpson's 3/8 rule to complete groups of segments, then uses Simpson's 1/3
    /// rule or the trapezoidal rule for the remaining segments.</remarks>
    /// <param name="function">The function to integrate.</param>
    /// <param name="lowerLimit">The lower limit of integration.</param>
    /// <param name="upperLimit">The upper limit of integration.</param>
    /// <param name="segments">The number of segments used in the integration.</param>
    /// <param name="absoluteIntegral">Whether to integrate the absolute value of the function.</param>
    /// <returns>The approximate integral, or 0.0 when the lower limit is greater than or equal to the upper limit.</returns>
    /// <exception cref="ArgumentNullException">The function is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The number of segments is zero or negative.</exception>
    public double Compute(Func<double, double> function, double lowerLimit, double upperLimit, int segments, bool absoluteIntegral)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(segments);

        if (lowerLimit >= upperLimit) return 0.0;

        double result = 0.0;
        double step = (upperLimit - lowerLimit) / segments;

        // Handle the case where the number of segments is not a multiple of 3 by:
        // - using Simpson's 3/8 rule for the first (segments - remainder) segments and
        // - the Trapezoidal rule for the last segment or
        // - the Simpson's 1/3 rule for the last two segments
        int remainder = segments % 3;
        int simpson8Segments = segments - remainder;
        double simpson8Upper = upperLimit - (remainder * step);

        // Simpson's 3/8 rule for the first (segments - remainder) segments
        if (simpson8Segments >= 3)
        {
            double sum = functionAbs(lowerLimit) + functionAbs(simpson8Upper);

            for (int i = 1; i < simpson8Segments; i++)
            {
                double x = lowerLimit + i * step;
                int coefficient = (i % 3 == 0) ? 2 : 3;
                sum += coefficient * functionAbs(x);
            }

            result += sum * step * 3.0 / 8.0;
        }

        // Handle the last segment(s) based on the remainder
        if (remainder == 1)
        {
            // Last segment with Trapezoidal rule
            result += step * (functionAbs(simpson8Upper) + functionAbs(upperLimit)) / 2.0;
        }
        else if (remainder == 2)
        {
            // Last 2 segments with Simpson 1/3 rule
            double mid = simpson8Upper + step;
            result += step * (functionAbs(simpson8Upper) + 4.0 * functionAbs(mid) + functionAbs(upperLimit)) / 3.0;
        }

        return result;

        double functionAbs(double x) => absoluteIntegral ? Math.Abs(function(x)) : function(x);
    }

    /// <summary>
    /// Computes the integral of evenly spaced samples using Simpson's 3/8 rule and, if needed,
    /// a combination of Simpson's 1/3, and trapezoidal rules.
    /// </summary>
    /// <remarks>Simpson's 1/3 rule or the trapezoidal rule handles the final one or two segments when the
    /// number of segments is not divisible by three.</remarks>
    /// <param name="samples">The sample values.</param>
    /// <param name="samplingFrequency">The number of samples per unit of time.</param>
    /// <param name="absoluteIntegral">Whether to integrate the absolute value of each sample.</param>
    /// <returns>The estimated integral; returns zero when fewer than two samples are provided.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The sampling frequency is zero or negative.</exception>
    public double ComputeFromSamples(ReadOnlySpan<double> samples, double samplingFrequency, bool absoluteIntegral)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samplingFrequency);

        int n = samples.Length;
        if (n < 2)
            return 0.0;

        double result = 0.0;
        double step = 1.0 / samplingFrequency;

        // Handle the case where the number of segments is not a multiple of 3 by:
        // - using Simpson's 3/8 rule for the first (segments - remainder) segments and
        // - the Trapezoidal rule for the last segment or
        // - the Simpson's 1/3 rule for the last two segments
        int segments = n - 1;
        int remainder = segments % 3;
        int simpson8Segments = segments - remainder;

        // Simpson's 3/8 rule for the first (segments - remainder) segments
        if (simpson8Segments >= 3)
        {
            double sum = functionAbs(samples[0]) + functionAbs(samples[simpson8Segments]);

            for (int i = 1; i < simpson8Segments; i++)
            {
                int coefficient = (i % 3 == 0) ? 2 : 3;
                sum += coefficient * functionAbs(samples[i]);
            }

            result += sum * step * 3.0 / 8.0;
        }

        // Remainder handling for the last segment(s)
        if (remainder == 1)
        {
            // Last segment (last 2 points) with Trapezoidal rule
            result += 0.5 * step * (functionAbs(samples[^2]) + functionAbs(samples[^1]));
        }
        else if (remainder == 2)
        {
            // Last 2 segments (last 3 points) with Simpson 1/3
            result += (step / 3.0) * (functionAbs(samples[^3]) + 4.0 * functionAbs(samples[^2]) + functionAbs(samples[^1]));
        }

        return result;

        double functionAbs(double val) => absoluteIntegral ? Math.Abs(val) : val;
    }
}
