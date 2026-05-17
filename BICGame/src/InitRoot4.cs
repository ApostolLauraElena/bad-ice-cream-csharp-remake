using BICEngine.core;
using BICEngine.core.render;
using BICEngine.core.resources;
using BICEngine.core.systems;
using BICGame.src.characters;
using BICGame.src.map;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace BICGame.src
{
    public class InitRoot4 : IScene
    {
        public InitRoot4() { }

        public Node CreateScene(Game game)
        {
            InputMap.AddAction(ActionNames.MoveUp1, new InputEvent(Raylib_cs.KeyboardKey.Up));
            InputMap.AddAction(ActionNames.MoveDown1, new InputEvent(Raylib_cs.KeyboardKey.Down));
            InputMap.AddAction(ActionNames.MoveLeft1, new InputEvent(Raylib_cs.KeyboardKey.Left));
            InputMap.AddAction(ActionNames.MoveRight1, new InputEvent(Raylib_cs.KeyboardKey.Right));
            InputMap.AddAction(ActionNames.UseIceAbility1, new InputEvent(Raylib_cs.KeyboardKey.Space));

            // 1. Creăm nodul rădăcină al scenei
            Node scene = new(game);

            // 2. Inițializăm Grid-ul 
            // Folosim 20x20 sau dimensiunea din JSON-ul tău
            Grid grid = new Grid(game, 20, 20);
            grid.InitializeMap();
            scene.AddChild(grid);

            // Poziționăm grid-ul pe ecran (ajustează valorile dacă e nevoie)
            grid.Position = new Vector2(100.0f, 100.0f);

            // 3. Creăm Map-ul pentru navigație (inamicii au nevoie de el)
            Map navigationMap = new Map(game, grid);
            scene.AddChild(navigationMap);

            // 4. Creăm LevelManager-ul - Motorul nostru de automatizare
            LevelManager levelManager = new LevelManager(game, grid);
            scene.AddChild(levelManager);

            // 5. ÎNCĂRCAREA AUTOMATĂ
            // Asigură-te că fișierul grid.json este în folderul corect!
            // Dacă primești eroare de "File Not Found", încearcă calea completă: "src/map/grid.json"
            // Cele trei seturi de puncte urcă din bin/Debug/net10.0 până la folderul principal al proiectului
            levelManager.LoadLevel("..\\..\\..\\src\\map\\grid.json");

            // NOTĂ: LevelManager va crea automat Jucătorul, Inamicii și Fructele.
            // Nu mai este nevoie de Cam2D aici dacă Player-ul o are deja înăuntru,
            // dar dacă vrei să urmărești jucătorul, va trebui să extragem referința lui
            // din LevelManager după ce se încarcă.

            return scene;
        }
    }
}