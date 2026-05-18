/******************************************************************************
 *
 *  File: UiFactory.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Creates shared UI controls used by game menus and HUD panels.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICEngine.core.controls;
using BICEngine.core.render;
using BICEngine.core.resources;
using Raylib_cs;
using System.Numerics;

namespace BICGame.src.ui;

/// <summary>
/// Creates shared UI controls used by game menus and HUD panels.
/// </summary>
internal static class UiFactory
{
    /// <summary>
    /// Creates the root control that owns the complete UI tree.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <returns>The root UI control.</returns>
    public static Control CreateRoot(Game game)
    {
        return new Control(game)
        {
            Position = Vector2.Zero,
            Size = new Vector2(game.Width, game.Height),
            IsSizeShowing = false,
            ZIndex = 900,
            TopLevel = true,
            ProcessMode = Node.ProcessModeOption.ProcessModeAlways
        };
    }

    /// <summary>
    /// Creates a positioned panel control.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="position">Panel position in screen space.</param>
    /// <param name="size">Panel size in pixels.</param>
    /// <param name="zIndex">Drawing order of the panel.</param>
    /// <param name="showPanel">True when the panel background should be drawn.</param>
    /// <returns>The configured panel control.</returns>
    public static Control CreatePanel(Game game, Vector2 position, Vector2 size, int zIndex, bool showPanel = true)
    {
        return new Control(game)
        {
            Position = position,
            Size = size,
            IsSizeShowing = showPanel,
            BackgroundColor = new Color(34, 48, 82, 228),
            ZIndex = zIndex,
            ProcessMode = Node.ProcessModeOption.ProcessModeAlways
        };
    }

    /// <summary>
    /// Creates a button with the shared menu style.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="text">Text displayed inside the button.</param>
    /// <param name="position">Button position in screen space.</param>
    /// <param name="size">Button size in pixels.</param>
    /// <param name="zIndex">Drawing order of the button.</param>
    /// <returns>The configured button.</returns>
    public static Button CreateButton(Game game, string text, Vector2 position, Vector2 size, int zIndex)
    {
        Button button = new(game)
        {
            Position = position,
            Size = size,
            IsSizeShowing = true,
            ZIndex = zIndex,
            ProcessMode = Node.ProcessModeOption.ProcessModeAlways
        };
        button.Label.Theme.FontSize = 22;
        button.Label.Text = text;

        return button;
    }

    /// <summary>
    /// Adds a button with a separate centered label so menu text stays aligned.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="parent">Control that receives the button and its text label.</param>
    /// <param name="text">Text displayed over the button.</param>
    /// <param name="position">Button position in the parent control.</param>
    /// <param name="size">Button size in pixels.</param>
    /// <param name="fontSize">Font size used for the button label.</param>
    /// <param name="zIndex">Drawing order of the button.</param>
    /// <returns>The configured button.</returns>
    public static Button AddTextButton(Game game, Control parent, string text, Vector2 position, Vector2 size, float fontSize, int zIndex)
    {
        Button button = CreateButton(game, "", position, size, zIndex);
        button.Label.Visible = false;

        Label label = CreateLabel(game, text, position, size, fontSize, zIndex + 1, AlignmentOption.Centered);
        button.VisibilityChanged.ConnectSignal(label, args => label.Visible = (bool)args[0]);

        parent.AddChild(button);
        parent.AddChild(label);

        return button;
    }

    /// <summary>
    /// Creates a label with the shared UI style.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="text">Text displayed by the label.</param>
    /// <param name="position">Label position in screen space.</param>
    /// <param name="size">Label size in pixels.</param>
    /// <param name="fontSize">Font size used for the label text.</param>
    /// <param name="zIndex">Drawing order of the label.</param>
    /// <returns>The configured label.</returns>
    public static Label CreateLabel(Game game, string text, Vector2 position, Vector2 size, float fontSize, int zIndex, AlignmentOption textAlignment = AlignmentOption.TopLeft)
    {
        Label label = new(game)
        {
            Position = position,
            Size = size,
            IsSizeShowing = false,
            ZIndex = zIndex,
            ProcessMode = Node.ProcessModeOption.ProcessModeAlways,
            MouseFilter = Control.MouseFilterOption.Ignore
        };
        label.Theme.FontSize = fontSize;
        label.TextAlignment = textAlignment;
        label.Text = text;

        return label;
    }

    /// <summary>
    /// Creates a texture icon for HUD objectives.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="texturePath">Path to the texture, relative to the texture asset root.</param>
    /// <param name="position">Icon position in the parent control.</param>
    /// <param name="scale">Icon scale.</param>
    /// <param name="zIndex">Drawing order of the icon.</param>
    /// <returns>The configured texture icon.</returns>
    public static TextureRect CreateIcon(Game game, string texturePath, Vector2 position, Vector2 scale, int zIndex)
    {
        TextureRect icon = new(game)
        {
            Position = position,
            Scale = scale,
            IsSizeShowing = false,
            ZIndex = zIndex,
            ProcessMode = Node.ProcessModeOption.ProcessModeAlways,
            Texture = AssetManager.LoadTexture(texturePath)
        };

        return icon;
    }

    /// <summary>
    /// Sets the visibility of a control group while preserving child visibility states.
    /// </summary>
    /// <param name="control">The control group to update.</param>
    /// <param name="visible">True to show the group; false to hide it.</param>
    public static void SetVisible(Control control, bool visible)
    {
        control.Visible = visible;
        if (!visible && control.Position.X > -4000)
        {
            control.Position = new Vector2(control.Position.X - 5000, control.Position.Y);
        }
        else if (visible && control.Position.X < -4000)
        {
            control.Position = new Vector2(control.Position.X + 5000, control.Position.Y);
        }
    }
}
