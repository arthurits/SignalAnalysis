using SignalAnalysis.Contracts.Numerical;
using System.Numerics;

namespace SignalAnalysis.NumericalAlgorithms;

public sealed class RombergStrategy : IIntegrationStrategy
{
    // Default epsilon value (accuracy) for convergence check
    private const double DefaultEpsilon = 1e-10;

    /// <summary>
    /// Computes the numerical integral using the Romberg method: trapezoidal rule plus Richardson's extrapolation
    /// </summary>
    /// <param name="function">Function to be integrated function to be integrated</param>
    /// <param name="lowerLimit">lower limit</param>
    /// <param name="upperLimit">upper limit</param>
    /// <param name="absoluteIntegral"><see langword="True"/> if the absolute integral value is computed. False if positive and negative areas are computed and compensated</param>
    /// <returns>Approximate value of the integral of the function f for x in [a,b] with accuracy 'acc' and steps 'max_steps'</returns>
    /// <seealso cref="https://en.wikipedia.org/wiki/Romberg%27s_method"/>
    /// <exception cref="ArgumentNullException"><paramref name="function"/> is <see langword="null"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="segments"/> is less than or equal to zero.</exception>
    public double Compute(Func<double, double> function, double lowerLimit, double upperLimit, int segments, bool absoluteIntegral)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(segments);

        if (lowerLimit >= upperLimit || !BitOperations.IsPow2(segments))
            return 0.0;

        // Maximum steps of the procedure. The method divides the interval into 2^n segments, so maxSteps = log2(segments) + 1
        int maxSteps = BitOperations.Log2((uint)segments) + 1;
        Span<double> rPrev = stackalloc double[maxSteps];
        Span<double> rCurr = stackalloc double[maxSteps];

        // Initial trapezoidal estimate
        double h = upperLimit - lowerLimit;
        rPrev[0] = h * (functionAbs(lowerLimit) + functionAbs(upperLimit)) / 2.0;

        for (int i = 1; i < maxSteps; i++)
        {
            h *= 0.5;
            double sum = 0.0;
            int ep = 1 << (i - 1); // 2^(i-1)

            // Compute the trapezoidal estimate for the current step size
            for (int j = 1; j <= ep; j++)
            {
                sum += functionAbs(lowerLimit + (2 * j - 1) * h);
            }
            
            rCurr[0] = h * sum + 0.5 * rPrev[0];

            // Richardson's extrapolation to improve the estimate
            double factor4 = 1.0;
            for (int j = 1; j <= i; j++)
            {
                factor4 *= 4.0;
                rCurr[j] = (factor4 * rCurr[j - 1] - rPrev[j - 1]) / (factor4 - 1.0);
            }

            // Check for convergence: if the difference between the last two estimates is less than the specified epsilon, return the current estimate
            if (i > 2 && Math.Abs(rPrev[i - 1] - rCurr[i]) < DefaultEpsilon)
                return rCurr[i];

            // Swap rPrev and rCurr for the next iteration, as we only need the last two rows of the Romberg table
            var temp = rPrev;
            rPrev = rCurr;
            rCurr = temp;
        }

        // If we reach here, it means we didn't converge within the specified number of segments. Return the best estimate we have.
        return rPrev[maxSteps - 1];

        double functionAbs(double x) => absoluteIntegral ? Math.Abs(function(x)) : function(x);
    }

    /// <summary>
    /// Computes the integral of the samples using Romberg integration.
    /// </summary>
    /// <remarks>The samples must contain at least two elements and the number of segments must be a power of
    /// two.</remarks>
    /// <param name="samples">The samples to integrate.</param>
    /// <param name="samplingFrequency">The sampling frequency in Hz.</param>
    /// <param name="absoluteIntegral">Whether to integrate the absolute value of each sample.</param>
    /// <returns>The computed integral, or zero when the sample count is insufficient or the number of segments is not a power of two.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the <paramref name="samplingFrequency"/> is not positive.</exception>
    public double ComputeFromSamples(ReadOnlySpan<double> samples, double samplingFrequency, bool absoluteIntegral)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samplingFrequency);

        int n = samples.Length;
        int segments = n - 1;

        if (segments < 1 || !BitOperations.IsPow2(segments))
            return 0.0;

        // Maximum steps of the procedure. The method divides the interval into 2^n segments, so maxSteps = log2(segments) + 1
        int maxSteps = BitOperations.Log2((uint)segments) + 1;
        Span<double> rPrev = stackalloc double[maxSteps];
        Span<double> rCurr = stackalloc double[maxSteps];

        double baseStep = 1.0 / samplingFrequency;
        double h = segments * baseStep;

        rPrev[0] = h * (functionAbs(samples[0]) + functionAbs(samples[^1])) / 2.0;

        for (int i = 1; i < maxSteps; i++)
        {
            h *= 0.5;
            int stride = segments >> i; // Distance between points for the current step size
            double sum = 0.0;

            // Compute the trapezoidal estimate for the current step size
            for (int idx = stride; idx < segments; idx += 2 * stride)
            {
                sum += functionAbs(samples[idx]);
            }

            rCurr[0] = h * sum + 0.5 * rPrev[0];

            // Richardson's extrapolation to improve the estimate
            double factor4 = 1.0;
            for (int j = 1; j <= i; j++)
            {
                factor4 *= 4.0;
                rCurr[j] = (factor4 * rCurr[j - 1] - rPrev[j - 1]) / (factor4 - 1.0);
            }

            //// Check for convergence: if the difference between the last two estimates is less than the specified epsilon, return the current estimate
            //if (i > 2 && Math.Abs(rPrev[i - 1] - rCurr[i]) < DefaultEpsilon)
            //    return rCurr[i];

            // Swap rPrev and rCurr for the next iteration, as we only need the last two rows of the Romberg table
            var temp = rPrev;
            rPrev = rCurr;
            rCurr = temp;
        }

        // If we reach here, it means we didn't converge within the specified number of segments. Return the best estimate we have.
        return rPrev[maxSteps - 1];

        double functionAbs(double val) => absoluteIntegral ? Math.Abs(val) : val;
    }
}
