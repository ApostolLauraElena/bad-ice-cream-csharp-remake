/******************************************************************************
 *
 *  File: OverlayMenuUi.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Builds the pause, lose, and win overlay menus.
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
/// Builds the pause, lose, and win overlay menus.
/// </summary>
internal sealed class OverlayMenuUi
{
    private readonly Label _title;
    private readonly Label _message;
    private readonly Button _restartButton;
    private readonly Button _resumeButton;
    private readonly Button _nextLevelButton;
    private readonly Button _exitToMainButton;

    /// <summary>
    /// Initializes the overlay controls and connects their actions.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="signalOwner">Control that owns button signal connections.</param>
    /// <param name="onResume">Action called when returning to the level.</param>
    /// <param name="onRestart">Action called when restart is selected.</param>
    /// <param name="onNextLevel">Action called when next level is selected.</param>
    /// <param name="onExitToMain">Action called when returning to the main menu.</param>
    public OverlayMenuUi(Game game, Control signalOwner, Action onResume, Action onRestart, Action onNextLevel, Action onExitToMain)
    {
        Root = UiFactory.CreatePanel(game, new Vector2(470, 180), new Vector2(500, 360), 1100);

        _title = UiFactory.CreateLabel(game, "Settings", new Vector2(50, 42), new Vector2(400, 48), 32, 1110, AlignmentOption.Centered);
        _message = UiFactory.CreateLabel(game, "", new Vector2(50, 105), new Vector2(400, 34), 18, 1110, AlignmentOption.Centered);
        _resumeButton = UiFactory.AddTextButton(game, Root, "Resume", new Vector2(120, 85), new Vector2(260, 58), 16, 1110);
        _restartButton = UiFactory.AddTextButton(game, Root, "Restart", new Vector2(120, 165), new Vector2(260, 58), 20, 1110);
        _nextLevelButton = UiFactory.AddTextButton(game, Root, "Next level", new Vector2(120, 165), new Vector2(260, 58), 20, 1110);
        _exitToMainButton = UiFactory.AddTextButton(game, Root, "Exit to main menu", new Vector2(120, 245), new Vector2(260, 58), 18, 1110);

        _resumeButton.Pressed.ConnectSignal(signalOwner, onResume);
        _restartButton.Pressed.ConnectSignal(signalOwner, onRestart);
        _nextLevelButton.Pressed.ConnectSignal(signalOwner, onNextLevel);
        _exitToMainButton.Pressed.ConnectSignal(signalOwner, onExitToMain);

        Root.AddChild(_title);
        Root.AddChild(_message);
    }

    /// <summary>
    /// Root control of the overlay menu group.
    /// </summary>
    public Control Root { get; }

    /// <summary>
    /// Shows the pause settings overlay.
    /// </summary>
    public void ShowSettings()
    {
        _title.Text = "Settings";
        _message.Text = "";
        UiFactory.SetVisible(_resumeButton, true);
        UiFactory.SetVisible(_nextLevelButton, false);
        UiFactory.SetVisible(_restartButton, true);
        UiFactory.SetVisible(_exitToMainButton, true);
    }

    /// <summary>
    /// Shows the lose overlay.
    /// </summary>
    public void ShowLose()
    {
        _title.Text = "You lost";
        _message.Text = "Try again and avoid the enemies.";
        UiFactory.SetVisible(_resumeButton, false);
        UiFactory.SetVisible(_nextLevelButton, false);
        UiFactory.SetVisible(_restartButton, true);
        UiFactory.SetVisible(_exitToMainButton, true);
    }

    /// <summary>
    /// Shows the win overlay.
    /// </summary>
    public void ShowWin()
    {
        _title.Text = "Level complete";
        _message.Text = "All fruits were collected.";
        UiFactory.SetVisible(_resumeButton, false);
        UiFactory.SetVisible(_restartButton, false);
        UiFactory.SetVisible(_nextLevelButton, true);
        UiFactory.SetVisible(_exitToMainButton, true);
    }
}
