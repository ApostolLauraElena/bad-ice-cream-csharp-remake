/******************************************************************************
 *
 *  File: HowToPlayMenuUi.cs
 *  Copyright: 2026, Gheorghiu Adelina Ioana
 *  Description: Builds the how-to-play menu.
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
/// Builds the how-to-play menu.
/// </summary>
internal sealed class HowToPlayMenuUi
{
    /// <summary>
    /// Initializes the how-to-play text and back button.
    /// </summary>
    /// <param name="game">Reference to the main game object.</param>
    /// <param name="signalOwner">Control that owns button signal connections.</param>
    /// <param name="onBack">Action called when the back button is pressed.</param>
    public HowToPlayMenuUi(Game game, Control signalOwner, Action onBack)
    {
        Root = UiFactory.CreatePanel(game, new Vector2(295, 105), new Vector2(900, 555), 1000);

        Label title = UiFactory.CreateLabel(game, "How to play", new Vector2(40, 42), new Vector2(800, 48), 30, 1010, AlignmentOption.Centered);
        Label playerOneHelp = UiFactory.CreateLabel(game, "Player 1: W A S D to move. Tab uses the ice ability.", new Vector2(60, 130), new Vector2(530, 34), 18, 1010);
        Label playerTwoHelp = UiFactory.CreateLabel(game, "Player 2: Arrow keys to move. Space uses the ice ability.", new Vector2(60, 180), new Vector2(530, 34), 18, 1010);
        Label abilityHelp = UiFactory.CreateLabel(game, "Ice ability: create ice in front of you, or break existing ice.", new Vector2(60, 230), new Vector2(530, 34), 18, 1010);
        Label goalHelp = UiFactory.CreateLabel(game, "Goal: collect all fruits, avoid enemies, and finish before time runs out.", new Vector2(60, 280), new Vector2(530, 34), 18, 1010);
        Button backButton = UiFactory.AddTextButton(game, Root, "Back", new Vector2(205, 460), new Vector2(450, 58), 20, 1010);

        backButton.Pressed.ConnectSignal(signalOwner, onBack);

        Root.AddChild(title);
        Root.AddChild(playerOneHelp);
        Root.AddChild(playerTwoHelp);
        Root.AddChild(abilityHelp);
        Root.AddChild(goalHelp);
    }

    /// <summary>
    /// Root control of the how-to-play menu group.
    /// </summary>
    public Control Root { get; }
}
