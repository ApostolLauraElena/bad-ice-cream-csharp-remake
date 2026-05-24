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
using BICGame.src.exceptions;
using BICGame.src.map;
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

    private LevelManager? _levelManager;
    private int _currentLevelId = 1;
    /// <summary>
    /// Initializes every UI group and shows the main menu.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    public GameUi(Game game)
    {
        _game = game;
        Root = UiFactory.CreateRoot(game);

        _mainBackground = UiFactory.CreatePanel(game, Vector2.Zero, new Vector2(game.Width, game.Height), 950);
        Root.AddChild(_mainBackground);

        _levelsMenu = new LevelsMenuUi(game, Root, (levelId) => StartSelectedLevel(levelId), ShowMainMenu);
        Root.AddChild(_levelsMenu.Root);

        _howToPlayMenu = new HowToPlayMenuUi(game, Root, ShowMainMenu);
        Root.AddChild(_howToPlayMenu.Root);

        _overlayMenu = new OverlayMenuUi(game, Root, ResumeLevel, RestartLevel, NextLevel, ShowMainMenu);
        Root.AddChild(_overlayMenu.Root);

        _hud = new HudUi(game, Root, ShowSettingsMenu);
        Root.AddChild(_hud.Root);

        _mainMenu = new MainMenuUi(game, Root, ShowLevelsMenu, ShowHowToPlayMenu, _game.RequestExit); Root.AddChild(_mainMenu.Root);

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
    /// Connects the UI context explicitly to the level automation system.
    /// </summary>
    public void LinkGameplaySystems(LevelManager levelManager)
    {
        // Detach old signals first so restart flows do not duplicate menu callbacks.
        if (_levelManager != null)
        {
            _levelManager.OnLevelCompleted -= ShowWinMenu;
            _levelManager.OnLevelFailed -= ShowLoseMenu;
            _levelManager.OnTimeUpdated -= SetTimeLeft;
            _levelManager.OnScoreUpdated -= SetScore;
        }

        _levelManager = levelManager;

        // Attach the active level manager to the existing UI callbacks.
        if (_levelManager != null)
        {
            _levelManager.OnLevelCompleted += ShowWinMenu;
            _levelManager.OnLevelFailed += ShowLoseMenu;
            _levelManager.OnTimeUpdated += SetTimeLeft;
            _levelManager.OnScoreUpdated += SetScore;
        }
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
        HelpSystem.TryOpenUserHelp();

        HideMenus();
        UiFactory.SetVisible(_hud.Root, false);
        UiFactory.SetVisible(_mainBackground, true);
        UiFactory.SetVisible(_howToPlayMenu.Root, true);
        _game.Paused = true;
    }

    /// <summary>
    /// Shows the HUD and resumes gameplay.
    /// Manages the dynamic loading of level files based on the selected ID.
    /// </summary>
    private void StartLevel()
    {
        HideMenus();
        UiFactory.SetVisible(_hud.Root, true);
        UiFactory.SetVisible(_mainBackground, false);
        _game.Paused = false;

        SetScore(0);
        SetTimeLeft("03:00");

        if (_levelManager != null)
        {
            // Build the dynamic filename (grid.json for Level 1, grid2.json for Level 2, etc.).
            string fileName = (_currentLevelId == 1) ? "grid.json" : $"grid{_currentLevelId}.json";

            // Combine it with the path to the map folder.
            string baseDirectory = "..\\..\\..\\src\\map\\";
            string jsonPath = System.IO.Path.Combine(baseDirectory, fileName);

            try
            {
                _levelManager.LoadLevel(jsonPath);
            }
            catch (BadIceCreamException exception)
            {
                // Level loading failures are reported with custom game exceptions.
                Console.WriteLine($"[Level Loading] {exception.Message}");
                SetTimeLeft("00:00");
                ShowLoseMenu();
                return;
            }

            // Update the UI with the fruits for the current level.
            var currentData = _levelManager.CurrentLevelData;
            if (currentData?.Layers?.Layer3 != null)
            {
                var targetFruits = currentData.Layers.Layer3.Select(b => b.Type);
                string fruitsListString = string.Join(" | ", targetFruits);
                SetFruitsToCollect(fruitsListString);
            }
        }
    }

    /// <summary>
    /// Stores the selected level ID and starts it.
    /// </summary>
    /// <param name="levelId">Level number selected from the level menu.</param>
    private void StartSelectedLevel(int levelId)
    {
        _currentLevelId = levelId;
        StartLevel();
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
        UiFactory.SetVisible(_overlayMenu.Root, false);
        StartLevel(); // Triggers ClearLevel() and reloads the map automatically.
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
    /// Advances to the next level or returns to the main menu after the last unlocked level.
    /// </summary>
    private void NextLevel()
    {
        _currentLevelId++;
        if (_currentLevelId > _levelsMenu.TotalLevels)
        {
            _currentLevelId = 1;
            ShowMainMenu();
            return;
        }
        UiFactory.SetVisible(_overlayMenu.Root, false);
        StartLevel();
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
