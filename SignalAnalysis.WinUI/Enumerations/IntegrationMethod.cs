namespace SignalAnalysis.Enumerations;

/// <summary>
/// Integration algorithms supported by the library.
/// Each method corresponds to a specific numerical integration strategy.
/// </summary>
public enum IntegrationMethod
{
    LeftPointRule,
    MidPointRule,
    RightPointRule,
    TrapezoidalUniformRule,
    SimpsonRule3,
    SimpsonRule8,
    SimpsonComposite,
    Romberg
}
