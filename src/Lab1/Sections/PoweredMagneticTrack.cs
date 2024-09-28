using Itmo.ObjectOrientedProgramming.Lab1.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab1.Models;

namespace Itmo.ObjectOrientedProgramming.Lab1.Sections;

public class PoweredMagneticTrack : IRouteSection
{
    private readonly Length _length;

    private readonly double _force;

    public PoweredMagneticTrack(Length length, double force)
    {
        _length = length;
        _force = force;
    }

    public SectionResult Travel(Train train)
    {
        return !train.ApplyForce(_force)
            ? new SectionResult.Failure("Force applied to train more than maximum force")
            : train.CalculateTravelTime(_length.Value);
    }
}