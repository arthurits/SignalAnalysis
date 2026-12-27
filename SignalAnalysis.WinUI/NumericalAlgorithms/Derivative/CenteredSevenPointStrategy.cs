using SignalAnalysis.Contracts.Numerical;

namespace SignalAnalysis.NumericalAlgorithms;

/// <summary>
/// Computes the derivative using the central seven-points finite difference.
/// [f(x+3h) - 9f(x+2h) + 45f(x+h) - 45f(x-h) + 9f(x-2h) - f(x-3h)] / 60h
/// </summary>
/// <seealso cref="https://en.wikipedia.org/wiki/Finite_difference_coefficient"/>
public sealed class CenteredSevenPointStrategy : IDerivativeStrategy
{
    /// <summary>
    /// Computes the derivative of a function (which is discretised) using the central seven-points finite difference.
    /// [f(x+3h) - 9f(x+2h) + 45f(x+h) - 45f(x-h) + 9f(x-2h) - f(x-3h)] / 60h
    /// </summary>
    /// <param name="function">Function to be derivated</param>
    /// <param name="lowerLimit">Differentiation lower limit</param>
    /// <param name="upperLimit">Differentiation upper limit</param>
    /// <param name="segments">Number of equal segments the differentiation interval is divided into</param>
    /// <returns>1D array (vector) with the discrete derivate for the discretised <paramref name="function"/></returns>
    /// <seealso cref="https://en.wikipedia.org/wiki/Finite_difference_coefficient"/>
    public double[] Compute(Func<double, double> function, double lowerLimit, double upperLimit, int segments)
    {
        ArgumentNullException.ThrowIfNull(function);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(segments);
        if (lowerLimit >= upperLimit) throw new ArgumentException("lowerLimit must be < upperLimit", nameof(lowerLimit));

        int n = segments + 1;
        var result = new double[n];
        // This ensures that the first two and last two points are NaN, as they cannot be computed with the five-point formula.
        Array.Fill(result, double.NaN);

        double step = (upperLimit - lowerLimit) / segments;
        double step2 = 2 * step;
        double step3 = 3 * step;

        for (int j = 3; j < n - 3; j++)
        {
            double x = lowerLimit + j * step;

            // formula (rearranged): (f(x+3h) - f(x-3h) + 9*(f(x-2h) - f(x+2h)) + 45*(f(x+h) - f(x-h))) / (60*h)
            result[j] = (function(x + step3) - function(x - step3) + 9.0 * (function(x - step2) - function(x + step2)) + 45.0 * (function(x + step) - function(x - step))) / (60.0 * step);
        }

        return result;
    }

    public double[] ComputeFromSamples(ReadOnlySpan<double> samples, double samplingFrequency)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samplingFrequency);

        if (samples.Length == 0)
            return [];
        
        int n = samples.Length;
        var result = new double[n];
        Array.Fill(result, double.NaN);

        // If we have less than 7 points, we cannot apply the formula, so we return NaN for all points
        if (n < 7)
        {
            return result;
        }

        double step = 1.0 / samplingFrequency;

        for (int i = 3; i < n - 3; i++)
        {
            // indices: i-3, i-2, i-1, i+1, i+2, i+3
            result[i] = (samples[i + 3] - samples[i - 3] + 9.0 * (samples[i - 2] - samples[i + 2]) + 45.0 * (samples[i + 1] - samples[i - 1])) / (60.0 * step);
        }

        return result;
    }
}
