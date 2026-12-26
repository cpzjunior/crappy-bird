using Microsoft.Xna.Framework.Input;
using CrappyBird.Core;
using CrappyBird.Core.Controllers;
using CrappyBird.Settings;

namespace CrappyBird.Input;

/// <summary>Creates the controller that matches the player's chosen <see cref="ControlScheme"/>.</summary>
public static class BirdControllerFactory
{
    /// <summary>Returns a controller for a scheme.</summary>
    /// <param name="scheme">Chosen device.</param>
    /// <param name="input">Shared input snapshot.</param>
    public static IBirdController Create(ControlScheme scheme, InputState input) => scheme switch
    {
        ControlScheme.Mouse => new MouseBirdController(input),
        ControlScheme.Gamepad => new GamePadBirdController(input),
        ControlScheme.Touch => new TouchBirdController(input),
        _ => new KeyboardBirdController(input),
    };
}

/// <summary>
/// Space, W or Up flaps; S, Down or P drops a bomb. Only the moment a key goes down counts:
/// holding a key does not repeat, so every flap is a decision.
/// </summary>
public sealed class KeyboardBirdController : IBirdController
{
    private readonly InputState _input;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public KeyboardBirdController(InputState input)
    {
        _input = input;
    }

    /// <inheritdoc />
    public BirdCommand GetCommand(IFlightView flight, int flyerIndex, float deltaSeconds) => new(
        _input.Pressed(Keys.Space) || _input.Pressed(Keys.W) || _input.Pressed(Keys.Up),
        _input.Pressed(Keys.S) || _input.Pressed(Keys.Down) || _input.Pressed(Keys.P));
}

/// <summary>Left click flaps, right click drops a bomb.</summary>
public sealed class MouseBirdController : IBirdController
{
    private readonly InputState _input;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public MouseBirdController(InputState input)
    {
        _input = input;
    }

    /// <inheritdoc />
    public BirdCommand GetCommand(IFlightView flight, int flyerIndex, float deltaSeconds) =>
        new(_input.LeftClicked, _input.RightClicked);
}

/// <summary>A or RB flaps; X, B or the right trigger drops a bomb.</summary>
public sealed class GamePadBirdController : IBirdController
{
    private readonly InputState _input;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public GamePadBirdController(InputState input)
    {
        _input = input;
    }

    /// <inheritdoc />
    public BirdCommand GetCommand(IFlightView flight, int flyerIndex, float deltaSeconds) => new(
        _input.Pressed(Buttons.A) || _input.Pressed(Buttons.RightShoulder),
        _input.Pressed(Buttons.X) || _input.Pressed(Buttons.B) || _input.RightTriggerPulled);
}

/// <summary>A tap flaps; the bomb has its own button (see <see cref="TouchBird"/>).</summary>
public sealed class TouchBirdController : IBirdController
{
    private readonly InputState _input;

    /// <summary>Creates the controller.</summary>
    /// <param name="input">Shared input snapshot.</param>
    public TouchBirdController(InputState input)
    {
        _input = input;
    }

    /// <inheritdoc />
    public BirdCommand GetCommand(IFlightView flight, int flyerIndex, float deltaSeconds) => TouchBird.Read(_input.Touches);
}
