namespace CrappyBird.Core.Controllers;

/// <summary>
/// Anything that can drive a bird: keyboard, mouse, gamepad or CPU. The flight never knows
/// which one is behind each bird, so they are interchangeable.
/// </summary>
public interface IBirdController
{
    /// <summary>Decides what the bird should do in this step.</summary>
    /// <param name="flight">Read-only view of the flight.</param>
    /// <param name="flyerIndex">Which bird this controller drives.</param>
    /// <param name="deltaSeconds">Duration of the step.</param>
    BirdCommand GetCommand(IFlightView flight, int flyerIndex, float deltaSeconds);
}
