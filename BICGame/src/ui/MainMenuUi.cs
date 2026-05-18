/******************************************************************************
 *
 *  File: MainMenuUi.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Builds the main menu shown when the application starts.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICEngine.core.controls;
using BICEngine.core.render;
using System.Numerics;

namespace BICGame.src.ui;

/// <summary>
/// Builds the main menu shown when the application starts.
/// </summary>
internal sealed class MainMenuUi
{
    /// <summary>
    /// Initializes the main menu buttons and connects their actions.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="signalOwner">Control that owns button signal connections.</param>
    /// <param name="onLevels">Action called when the levels button is pressed.</param>
    /// <param name="onHowToPlay">Action called when the how-to-play button is pressed.</param>
    /// <param name="onExit">Action called when the exit button is pressed.</param>
    public MainMenuUi(Game game, Control signalOwner, Action onLevels, Action onHowToPlay, Action onExit)
    {
        Root = UiFactory.CreatePanel(game, new Vector2(470, 105), new Vector2(500, 555), 1000);

        Label title = UiFactory.CreateLabel(game, "Bad Ice Cream", new Vector2(40, 58), new Vector2(420, 54), 34, 1010, AlignmentOption.Centered);
        Label subtitle = UiFactory.CreateLabel(game, "Main Menu", new Vector2(145, 120), new Vector2(210, 30), 18, 1010, AlignmentOption.Centered);
        Button levelsButton = UiFactory.AddTextButton(game, Root, "Levels", new Vector2(100, 190), new Vector2(300, 64), 24, 1010);
        Button howToPlayButton = UiFactory.AddTextButton(game, Root, "How to play", new Vector2(100, 280), new Vector2(300, 64), 24, 1010);
        Button exitButton = UiFactory.AddTextButton(game, Root, "Exit", new Vector2(100, 370), new Vector2(300, 64), 24, 1010);

        levelsButton.Pressed.ConnectSignal(signalOwner, onLevels);
        howToPlayButton.Pressed.ConnectSignal(signalOwner, onHowToPlay);
        exitButton.Pressed.ConnectSignal(signalOwner, onExit);

        Root.AddChild(title);
        Root.AddChild(subtitle);
    }

    /// <summary>
    /// Root control of the main menu group.
    /// </summary>
    public Control Root { get; }
}
