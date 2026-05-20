/******************************************************************************
 *
 *  File: GameUi.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Coordinates all game UI menus and HUD states.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICEngine.core.controls;
using Raylib_cs;
using System.Numerics;

namespace BICGame.src.ui;

/// <summary>
/// Coordinates all game UI menus and HUD states.
/// </summary>
public class GameUi
{
    private readonly Game _game;
    private readonly MainMenuUi _mainMenu;
    private readonly LevelsMenuUi _levelsMenu;
    private readonly HowToPlayMenuUi _howToPlayMenu;
    private readonly HudUi _hud;
    private readonly OverlayMenuUi _overlayMenu;
    private readonly Control _mainBackground;

    /// <summary>
    /// Initializes every UI group and shows the main menu.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    public GameUi(Game game)
    {
        _game = game;
        Root = UiFactory.CreateRoot(game);

        _mainBackground = UiFactory.CreatePanel(game, Vector2.Zero, new Vector2(game.Width, game.Height), 950, true);
        _mainBackground.BackgroundColor = new Color(20, 30, 50, 255);

        _mainMenu = new MainMenuUi(game, Root, ShowLevelsMenu, ShowHowToPlayMenu, game.RequestExit);
        _levelsMenu = new LevelsMenuUi(game, Root, (levelId) => StartLevel(), ShowMainMenu);
        _howToPlayMenu = new HowToPlayMenuUi(game, Root, ShowMainMenu);
        _hud = new HudUi(game, Root, ShowSettingsMenu);
        _overlayMenu = new OverlayMenuUi(game, Root, ResumeLevel, RestartLevel, StartLevel, ShowMainMenu);

        Root.AddChild(_mainBackground);
        Root.AddChild(_mainMenu.Root);
        Root.AddChild(_levelsMenu.Root);
        Root.AddChild(_howToPlayMenu.Root);
        Root.AddChild(_hud.Root);
        Root.AddChild(_overlayMenu.Root);

        ShowMainMenu();
    }

    /// <summary>
    /// Root control of the entire game UI.
    /// </summary>
    public Control Root { get; }

    /// <summary>
    /// Score label exposed for level logic.
    /// </summary>
    public Label ScoreLabel => _hud.ScoreLabel;

    /// <summary>
    /// Remaining time label exposed for level logic.
    /// </summary>
    public Label TimeLeftLabel => _hud.TimeLeftLabel;

    /// <summary>
    /// Fruit list label exposed for level logic.
    /// </summary>
    public Label FruitsLabel => _hud.FruitsLabel;

    /// <summary>
    /// Updates the visible score text.
    /// </summary>
    /// <param name="score">The score value to display.</param>
    public void SetScore(int score)
    {
        ScoreLabel.Text = $"Score: {score}";
    }

    /// <summary>
    /// Updates the visible remaining time text.
    /// </summary>
    /// <param name="timeLeft">The remaining time text to display.</param>
    public void SetTimeLeft(string timeLeft)
    {
        TimeLeftLabel.Text = $"Time left: {timeLeft}";
    }

    /// <summary>
    /// Updates the visible fruit objective text.
    /// </summary>
    /// <param name="fruits">The fruit objective text to display.</param>
    public void SetFruitsToCollect(string fruits)
    {
        FruitsLabel.Text = "Fruits:";
        _hud.SetFruitIcons(fruits);
    }

    /// <summary>
    /// Shows the main menu and hides gameplay UI.
    /// </summary>
    public void ShowMainMenu()
    {
        HideMenus();
        UiFactory.SetVisible(_hud.Root, false);
        UiFactory.SetVisible(_mainBackground, true);
        UiFactory.SetVisible(_mainMenu.Root, true);
        _game.Paused = true;
    }

    /// <summary>
    /// Shows the level selection menu.
    /// </summary>
    public void ShowLevelsMenu()
    {
        HideMenus();
        UiFactory.SetVisible(_hud.Root, false);
        UiFactory.SetVisible(_mainBackground, true);
        UiFactory.SetVisible(_levelsMenu.Root, true);
        _game.Paused = true;
    }

    /// <summary>
    /// Shows the how-to-play menu.
    /// </summary>
    public void ShowHowToPlayMenu()
    {
        HideMenus();
        UiFactory.SetVisible(_hud.Root, false);
        UiFactory.SetVisible(_mainBackground, true);
        UiFactory.SetVisible(_howToPlayMenu.Root, true);
        _game.Paused = true;
    }

    /// <summary>
    /// Shows the HUD and resumes gameplay.
    /// </summary>
    public void StartLevel()
    {
        HideMenus();
        UiFactory.SetVisible(_hud.Root, true);
        _game.Paused = false;
    }

    /// <summary>
    /// Shows the settings overlay and pauses gameplay.
    /// </summary>
    public void ShowSettingsMenu()
    {
        _overlayMenu.ShowSettings();
        UiFactory.SetVisible(_overlayMenu.Root, true);
        _game.Paused = true;
    }

    /// <summary>
    /// Shows the lose overlay and pauses gameplay.
    /// </summary>
    public void ShowLoseMenu()
    {
        _overlayMenu.ShowLose();
        UiFactory.SetVisible(_overlayMenu.Root, true);
        _game.Paused = true;
    }

    /// <summary>
    /// Shows the win overlay and pauses gameplay.
    /// </summary>
    public void ShowWinMenu()
    {
        _overlayMenu.ShowWin();
        UiFactory.SetVisible(_overlayMenu.Root, true);
        _game.Paused = true;
    }

    /// <summary>
    /// Restarts the current level view.
    /// </summary>
    private void RestartLevel()
    {
        SetScore(0);
        SetTimeLeft("03:00");
        StartLevel();
    }

    /// <summary>
    /// Resume the current level from a paused state.
    /// </summary>
    private void ResumeLevel()
    {
        UiFactory.SetVisible(_overlayMenu.Root, false);
        _game.Paused = false;
    }

    /// <summary>
    /// Hides every menu and overlay group.
    /// </summary>
    private void HideMenus()
    {
        UiFactory.SetVisible(_mainBackground, false);
        UiFactory.SetVisible(_mainMenu.Root, false);
        UiFactory.SetVisible(_levelsMenu.Root, false);
        UiFactory.SetVisible(_howToPlayMenu.Root, false);
        UiFactory.SetVisible(_overlayMenu.Root, false);
    }
}
