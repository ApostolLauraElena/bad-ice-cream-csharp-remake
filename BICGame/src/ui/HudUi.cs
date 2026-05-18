/******************************************************************************
 *
 *  File: HudUi.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Builds the in-game HUD shown during levels.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICEngine.core.controls;
using BICEngine.core.render;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace BICGame.src.ui;

/// <summary>
/// Builds the in-game HUD shown during levels.
/// </summary>
internal sealed class HudUi
{
    private readonly Dictionary<string, TextureRect> _fruitIcons = new(StringComparer.OrdinalIgnoreCase);

    private static readonly Dictionary<string, string> FruitTextures = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Apple"] = "fruits/mar.png",
        ["Banana"] = "fruits/banane.png",
        ["Cherry"] = "fruits/cirese.png",
        ["Cocos"] = "fruits/cocos.png",
        ["Coconut"] = "fruits/cocos.png",
        ["Nut"] = "fruits/nuca.png",
        ["Orange"] = "fruits/portocala.png",
        ["Pear"] = "fruits/para.png",
        ["Pepper"] = "fruits/ardei.png",
        ["Pineapple"] = "fruits/ananas.png",
        ["Strawberry"] = "fruits/capsuna.png",
        ["Watermelon"] = "fruits/pepene.png"
    };

    /// <summary>
    /// Initializes the score, fruit, time, and settings controls.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="signalOwner">Control that owns button signal connections.</param>
    /// <param name="onSettings">Action called when the settings button is pressed.</param>
    public HudUi(Game game, Control signalOwner, Action onSettings)
    {
        Root = UiFactory.CreatePanel(game, Vector2.Zero, new Vector2(game.Width, game.Height), 900, false);

        Control scorePanel = UiFactory.CreatePanel(game, new Vector2(20, 18), new Vector2(230, 54), 910);
        ScoreLabel = UiFactory.CreateLabel(game, "Score: 0", new Vector2(14, 14), new Vector2(200, 26), 24, 920);
        scorePanel.AddChild(ScoreLabel);
        Root.AddChild(scorePanel);

        Button settingsButton = UiFactory.AddTextButton(game, Root, "Settings", new Vector2(game.Width - 190, 18), new Vector2(170, 54), 20, 920);
        settingsButton.Pressed.ConnectSignal(signalOwner, onSettings);

        Control fruitPanel = UiFactory.CreatePanel(game, new Vector2(20, game.Height - 92), new Vector2(420, 66), 910);
        FruitsLabel = UiFactory.CreateLabel(game, "Fruits:", new Vector2(14, 20), new Vector2(90, 26), 20, 920);
        fruitPanel.AddChild(FruitsLabel);

        foreach ((string fruitName, string texturePath) in FruitTextures)
        {
            if (_fruitIcons.ContainsKey(fruitName))
                continue;

            TextureRect icon = UiFactory.CreateIcon(game, texturePath, new Vector2(110, 15), new Vector2(2, 2), 920);
            icon.Visible = false;
            _fruitIcons[fruitName] = icon;
            fruitPanel.AddChild(icon);
        }

        Root.AddChild(fruitPanel);
        SetFruitIcons("Cherry | Strawberry | Nut | Pineapple | Pear | Pepper");

        Control timePanel = UiFactory.CreatePanel(game, new Vector2(game.Width - 290, game.Height - 92), new Vector2(270, 66), 910);
        TimeLeftLabel = UiFactory.CreateLabel(game, "Time left: 03:00", new Vector2(14, 20), new Vector2(240, 26), 20, 920);
        timePanel.AddChild(TimeLeftLabel);
        Root.AddChild(timePanel);
    }

    /// <summary>
    /// Root control of the HUD group.
    /// </summary>
    public Control Root { get; }

    /// <summary>
    /// Label used by level logic to display the score.
    /// </summary>
    public Label ScoreLabel { get; }

    /// <summary>
    /// Label used by level logic to display the remaining time.
    /// </summary>
    public Label TimeLeftLabel { get; }

    /// <summary>
    /// Label used by level logic to display remaining fruits.
    /// </summary>
    public Label FruitsLabel { get; }

    /// <summary>
    /// Updates the fruit objective icons from a fruit name list.
    /// </summary>
    /// <param name="fruits">Fruit names separated by commas, pipes, or semicolons.</param>
    public void SetFruitIcons(string fruits)
    {
        foreach (TextureRect icon in _fruitIcons.Values)
            icon.Visible = false;

        string[] fruitNames = fruits.Split(['|', ',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        int iconIndex = 0;

        foreach (string fruitName in fruitNames)
        {
            string normalizedName = NormalizeFruitName(fruitName);

            if (!_fruitIcons.TryGetValue(normalizedName, out TextureRect? icon))
                continue;

            icon.Position = new Vector2(110 + iconIndex * 46, 15);
            icon.Visible = true;
            iconIndex++;
        }
    }

    /// <summary>
    /// Normalizes fruit names used by level logic before matching icons.
    /// </summary>
    /// <param name="fruitName">Fruit name received from level logic.</param>
    /// <returns>The normalized fruit name.</returns>
    private static string NormalizeFruitName(string fruitName)
    {
        return fruitName.Replace(" ", "").Replace("-", "");
    }
}
