using SignalAnalysis.Contracts.Numerical;

namespace SignalAnalysis.NumericalAlgorithms;

/// <summary>
/// Computes the derivative using the central three-points finite difference.
/// [f(x+h) - f(x-h)] / 2h
/// </summary>
/// <seealso cref="https://www.cantorsparadise.com/the-best-numerical-derivative-approximation-formulas-998703380948"/>
public sealed class CenteredThreePointStrategy : IDerivativeStrategy
{
    /// <summary>
    /// Computes the derivative of a function (which is discretised) using the central three-points finite difference.
    /// [f(x+h) - f(x-h)] / 2h
    /// </summary>
    /// <param name="function">Function to be derivated</param>
    /// <param name="lowerLimit">Differentiation lower limit</param>
    /// <param name="upperLimit">Differentiation upper limit</param>
    /// <param name="segments">Number of equal segments the differentiation interval is divided into</param>
    /// <returns>1D array (vector) with the discrete derivate for the discretised <paramref name="function"/></returns>
    /// <seealso cref="https://www.cantorsparadise.com/the-best-numerical-derivative-approximation-formulas-998703380948"/>
    public double[] Compute(Func<double, double> f, double lowerLimit, double upperLimit, int segments)
    {
        ArgumentNullException.ThrowIfNull(f);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(segments);
        if (lowerLimit >= upperLimit) throw new ArgumentException("lowerLimit must be < upperLimit", nameof(lowerLimit));

        int n = segments + 1;
        var result = new double[n];
        // This ensures that the first two and last two points are NaN, as they cannot be computed with the five-point formula.
        Array.Fill(result, double.NaN);

        double step = (upperLimit - lowerLimit) / segments;

        for (int j = 1; j < n - 1; j++)
        {
            double x = lowerLimit + j *step;
            result[j] = (f(x + step) - f(x - step)) / (2.0 * step);
        }

        return result;
    }

    public double[] ComputeFromSamples(ReadOnlySpan<double> samples, double samplingFrequency)
    {
        if (samples.Length == 0) return [];
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(samplingFrequency);

        int n = samples.Length;
        var result = new double[n];
        Array.Fill(result, double.NaN);

        if (n < 3)
        {
            return result;
        }

        double step = 1.0 / samplingFrequency;

        for (int i = 1; i < n - 1; i++)
            result[i] = (samples[i + 1] - samples[i - 1]) / (2.0 * step);

        return result;
    }
}
