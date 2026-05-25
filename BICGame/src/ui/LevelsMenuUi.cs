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
using System.Collections.ObjectModel;
using System.Numerics;

namespace BICGame.src.ui;

/// <summary>
/// Builds the level selection menu.
/// </summary>
internal sealed class LevelsMenuUi
{
    /// <summary>
    /// Total number of level buttons shown by the menu.
    /// </summary>
    public readonly int TotalLevels = 10;

    /// <summary>
    /// Holds the number of unlocked levels. Can be updated dynamically from outside.
    /// </summary>
    public int LevelsUnlocked = 10;

    /// <summary>
    /// Initializes the buttons for levels and returning to the main menu.
    /// </summary>
    public LevelsMenuUi(Game game, Control signalOwner, Action<int> onLevelSelected, Action onBack)
    {
        Root = UiFactory.CreatePanel(game, new Vector2(510, 150), new Vector2(420, 420), 1000);

        Label title = UiFactory.CreateLabel(game, "Levels", new Vector2(140, 42), new Vector2(140, 50), 32, 1010);

        Root.AddChild(title);

        for (int i = 1; i <= TotalLevels; i++)
        {
            int currentLevel = i;

            // position of the button on the level grid
            int row = (i - 1) / 5;
            int col = (i - 1) % 5;

            //space between buttons
            float spaceX = 30 + (col * 75);
            float spaceY = 100 + (row * 80);

            Button levelButton = UiFactory.AddTextButton(game, Root, $"Lvl {i}", new Vector2(spaceX, spaceY), new Vector2(65, 58), 18, 1010);
            if(i > LevelsUnlocked)
            {
                levelButton.IsDisabled = true;
            }
            else
            {
                levelButton.Pressed.ConnectSignal(signalOwner, () => onLevelSelected(currentLevel));
            }
        }

        Button backButton = UiFactory.AddTextButton(game, Root, "Back", new Vector2(90, 320), new Vector2(240, 58), 22, 1010);
        backButton.Pressed.ConnectSignal(signalOwner, onBack);

    }

    /// <summary>
    /// The root control of the levels menu.
    /// </summary>
    public Control Root { get; }
}
