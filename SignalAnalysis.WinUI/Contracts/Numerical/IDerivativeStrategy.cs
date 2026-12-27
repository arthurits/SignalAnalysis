namespace SignalAnalysis.Contracts.Numerical;

/// <summary>
/// Contract for derivative strategies.
/// </summary>
public interface IDerivativeStrategy
{
    /// <summary>
    /// Computes the derivative of a function.
    /// </summary>
    double[] Compute(Func<double, double> f, double lowerLimit, double upperLimit, int segments);

    /// <summary>
    /// Computes the derivative from discrete uniform samples.
    /// The result has the same length as samples.
    /// </summary>
    double[] ComputeFromSamples(ReadOnlySpan<double> samples, double samplingFrequency);
}
