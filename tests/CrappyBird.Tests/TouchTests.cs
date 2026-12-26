using CrappyBird.Core;
using CrappyBird.Input;
using CrappyBird.Rendering;
using Microsoft.Xna.Framework;
using Xunit;

namespace CrappyBird.Tests;

public class TouchBirdTests
{
    private static readonly Vector2 Sky = new(900f, 300f);

    [Fact]
    public void A_tap_flaps_once_and_holding_does_not_repeat()
    {
        Assert.Equal(new BirdCommand(true, false), TouchBird.Read(new[] { new TouchPoint(1, true, Sky) }));
        Assert.Equal(new BirdCommand(false, false), TouchBird.Read(new[] { new TouchPoint(1, false, Sky) }));
    }

    [Fact]
    public void Both_thumbs_work_together()
    {
        var touches = new[] { new TouchPoint(1, true, TouchLayout.Bomb), new TouchPoint(2, true, Sky) };

        Assert.Equal(new BirdCommand(true, true), TouchBird.Read(touches));
    }

    [Fact]
    public void The_buttons_never_flap()
    {
        Assert.Equal(new BirdCommand(false, true), TouchBird.Read(new[] { new TouchPoint(1, true, TouchLayout.Bomb) }));
        Assert.Equal(new BirdCommand(false, false), TouchBird.Read(new[] { new TouchPoint(1, true, TouchLayout.Pause) }));
    }
}

public class TouchMenuButtonTests
{
    /// <summary>The widest menus (the career) go from here to 1280 minus here.</summary>
    private const float RowsStart = 210f;

    [Theory]
    [InlineData(0f, -60f, MenuButton.Up)]
    [InlineData(20f, 60f, MenuButton.Down)]
    [InlineData(-90f, 10f, MenuButton.Left)]
    [InlineData(40f, -30f, MenuButton.Right)]
    public void The_side_of_the_pad_gives_the_direction(float x, float y, MenuButton expected) =>
        Assert.Equal(expected, TouchLayout.MenuButtonAt(TouchLayout.MenuPad + new Vector2(x, y)));

    [Fact]
    public void The_middle_of_the_pad_and_the_rows_are_not_buttons()
    {
        Assert.Null(TouchLayout.MenuButtonAt(TouchLayout.MenuPad));
        for (var y = 0f; y < 720f; y += 4f)
        {
            Assert.Null(TouchLayout.MenuButtonAt(new Vector2(RowsStart, y)));
            Assert.Null(TouchLayout.MenuButtonAt(new Vector2(1280f - RowsStart, y)));
        }
    }

    [Fact]
    public void A_button_counts_once_per_press()
    {
        Assert.Equal(MenuButton.Confirm, TouchLayout.PressedMenuButton(new[] { new TouchPoint(1, true, TouchLayout.MenuConfirm) }));
        Assert.Equal(MenuButton.Back, TouchLayout.PressedMenuButton(new[] { new TouchPoint(1, true, TouchLayout.MenuBack) }));
        Assert.Null(TouchLayout.PressedMenuButton(new[] { new TouchPoint(1, false, TouchLayout.MenuConfirm) }));
    }

    [Fact]
    public void Lowered_buttons_are_pressed_where_they_are_drawn()
    {
        var lowered = new[] { new TouchPoint(1, true, TouchLayout.MenuPad + new Vector2(0f, 60f + TouchLayout.LowMenuShift)) };

        Assert.Equal(MenuButton.Down, TouchLayout.PressedMenuButton(lowered, TouchLayout.LowMenuShift));
        Assert.True(TouchLayout.MenuPad.Y + TouchLayout.LowMenuShift + TouchLayout.MenuPadRadius <= 720f);
        Assert.True(TouchLayout.MenuConfirm.Y + TouchLayout.LowMenuShift + TouchLayout.MenuConfirmRadius <= 720f);
    }
}
