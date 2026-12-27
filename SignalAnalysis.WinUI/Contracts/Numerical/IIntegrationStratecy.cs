namespace SignalAnalysis.Contracts.Numerical;

/// <summary>
/// Contract for integration strategies.
/// </summary>
public interface IIntegrationStrategy
{
    /// <summary>
    /// Computes the integral of a function.
    /// </summary>
    double Compute(Func<double, double> f, double lowerLimit, double upperLimit, int segments);

    /// <summary>
    /// Computes the integral from discrete uniform samples.
    /// </summary>
    double ComputeFromSamples(ReadOnlySpan<double> samples, double samplingFrequency);
}