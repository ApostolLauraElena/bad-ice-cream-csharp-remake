/******************************************************************************
 *
 *  File: LevelsMenuUi.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Builds the level selection menu.
 *
 *  This code and information are provided "as is" without warranty of any kind.
 *  You are free to use this source code in the Bad Ice Cream project as long as
 *  the original copyright notice is included.
 *
 ******************************************************************************/

using BICEngine.core;
using BICEngine.core.controls;
using System.Numerics;

namespace BICGame.src.ui;

/// <summary>
/// Builds the level selection menu.
/// </summary>
internal sealed class LevelsMenuUi
{
    /// <summary>
    /// Initializes the buttons for levels and returning to the main menu.
    /// </summary>
    public LevelsMenuUi(Game game, Control signalOwner, Action onLevelOne, Action onBack)
    {
        Root = UiFactory.CreatePanel(game, new Vector2(510, 150), new Vector2(420, 420), 1000);

        Label title = UiFactory.CreateLabel(game, "Levels", new Vector2(140, 42), new Vector2(140, 50), 32, 1010);
        Button level1Button = UiFactory.AddTextButton(game, Root,  "Lvl 1", new Vector2(90, 110), new Vector2(240, 58), 22, 1010);
        Button backButton = UiFactory.AddTextButton(game, Root, "Back", new Vector2(90, 230), new Vector2(240, 58), 22, 1010);

        level1Button.Pressed.ConnectSignal(signalOwner, onLevelOne);
        backButton.Pressed.ConnectSignal(signalOwner, onBack);

        Root.AddChild(title);
    }

    /// <summary>
    /// The root control of the levels menu.
    /// </summary>
    public Control Root { get; }
}
