using SignalAnalysis.Contracts.Numerical;

namespace SignalAnalysis.NumericalAlgorithms;

/// <summary>
/// Computes the derivative of a function (which is discretised) using the Savitzky-Golay cubic/quartic nine-point coefficients.
/// [-86f(x+4h) + 142f(x+3h) + 193f(x+2h) + 126f(x+h) - 126f(x-h) - 193f(x-2h) + 142f(x-3h) - 86f(x-4h)] / 1188h
/// </summary>
/// <seealso cref="https://en.wikipedia.org/wiki/Savitzky%E2%80%93Golay_filter"/>
public sealed class SGCubicNinePointStrategy : IDerivativeStrategy
{
    /// <summary>
    /// Computes the derivative of a function (which is discretised) using the Savitzky-Golay cubic/quartic nine-point coefficients.
    /// [-86f(x+4h) + 142f(x+3h) + 193f(x+2h) + 126f(x+h) - 126f(x-h) - 193f(x-2h) + 142f(x-3h) - 86f(x-4h)] / 1188h
    /// </summary>
    /// <param name="function">Function to be derivated</param>
    /// <param name="lowerLimit">Differentiation lower limit</param>
    /// <param name="upperLimit">Differentiation upper limit</param>
    /// <param name="segments">Number of equal segments the differentiation interval is divided into</param>
    /// <returns>1D array (vector) with the discrete derivate for the discretised <paramref name="function"/></returns>
    /// <seealso cref="https://en.wikipedia.org/wiki/Savitzky%E2%80%93Golay_filter"/>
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
        double step4 = 4 * step;

        for (int j = 4; j < n - 4; j++)
        {
            double x = lowerLimit + j * step;

            result[j] = (86.0 * (function(x - step4) - function(x + step4))
                         + 142.0 * (function(x + step3) - function(x - step3))
                         + 193.0 * (function(x + step2) - function(x - step2))
                         + 126.0 * (function(x + step) - function(x - step)))
                        / (1188.0 * step);
        }

        return result;
    }

    public double[] ComputeFromSamples(ReadOnlySpan<double> samples, double samplingFrequency)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samplingFrequency);
        if (samples.Length == 0) return [];

        int n = samples.Length;
        var result = new double[n];
        Array.Fill(result, double.NaN);

        // If we have less than 9 points, we cannot apply the formula, so we return NaN for all points
        if (n < 9)
        {
            return result;
        }

        double step = 1.0 / samplingFrequency;

        for (int i = 4; i < n - 4; i++)
        {
            result[i] = (86.0 * (samples[i - 4] - samples[i + 4])
                         + 142.0 * (samples[i + 3] - samples[i - 3])
                         + 193.0 * (samples[i + 2] - samples[i - 2])
                         + 126.0 * (samples[i + 1] - samples[i - 1]))
                        / (1188.0 * step);
        }

        return result;
    }
}