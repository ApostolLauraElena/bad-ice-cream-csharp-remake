using BICEngine;
using BICEngine.core;
using BICGame.src.map.effects;
using BICGame.src.map.obstacles;
using BICGame.src.map.tiles;
using System;
using System.Collections.Generic;
using System.Numerics;

namespace BICGame.src.map
{
    public class Grid : Node2D
    {
        public const int TILE_SIZE = 32;


        private int[,] _layer1Data;
        private Dictionary<int, Tile> _layer1Nodes = new Dictionary<int, Tile>();

        private Dictionary<int, Zid> _layer2Nodes = new Dictionary<int, Zid>();

        private Dictionary<int, Campfire> _layer4Nodes = new Dictionary<int, Campfire>();

        public int Width { get; private set; }
        public int Height { get; private set; }

        public Grid(Game game, int width, int height)
            : base(game, new Vector2(0, 0), new Vector2(1, 1), 0f)
        {
            this.Width = width;
            this.Height = height;
            _layer1Data = new int[width, height];
        }

        /// <summary>
        /// Converts 2D grid coordinates to a unique 1D dictionary key.
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public int GetKey(int x, int y) => x + (y * Width);


        public void InitializeMap()
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    if (x == 0 || y == 0 || x == Width - 1 || y == Height - 1)
                    {
                        AddObstacle(x, y, new IndestructibleWall(this.Game));
                    }
                    else
                    {

                        _layer1Data[x, y] = 1;
                    }
                }
            }

            GenerateLayer1Visuals();
        }


        /// <summary>
        /// Spawns visual nodes for the background layer (Layer 1) based on the grid data.
        /// </summary>
        private void GenerateLayer1Visuals()
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    int type = _layer1Data[x, y];
                    Tile? tile = null;

                    // Mapping IDs to their respective Tile classes as defined in GDD
                    switch (type)
                    {
                        case 0:
                            tile = new DecorationTile(this.Game);
                            break;
                        case 1:
                            tile = new IceFloorTile(this.Game);
                            break;
                        case 2:
                            tile = new HeatTile(this.Game);
                            break;
                        case 3:
                            tile = new RegenTile(this.Game);
                            break;
                        case 4:
                            tile = new SpeedTile(this.Game);
                            break;
                        case 6:
                            tile = new TeleportTile(this.Game);
                            break;
                    }

                    if (tile != null)
                    {
                        tile.Position = new Vector2(x * TILE_SIZE, y * TILE_SIZE);
                        this.AddChild(tile);
                        _layer1Nodes[GetKey(x, y)] = tile;
                    }
                }
            }
        }
        /// <summary>
        /// Places an obstacle on Layer 2 and handles cleanup of old ones.
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <param name="zid"></param>
        public void AddObstacle(int x, int y, Zid zid)
        {
            int key = GetKey(x, y);
            zid.Position = new Vector2(x * TILE_SIZE, y * TILE_SIZE);

            if (_layer2Nodes.ContainsKey(key))
            {
                Zid zidVechi = _layer2Nodes[key];

             
                this.Game.PendFree(zidVechi);
            }

            _layer2Nodes[key] = zid;
            this.AddChild(zid);
        }

        /// <summary>
        /// Checks if Layer 2 is occupied at the specified coordinates.
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns></returns>
        public bool IsSpaceOccupied(int x, int y)
        {
            return _layer2Nodes.ContainsKey(GetKey(x, y));
        }

        public void LoadMapFromStrings(string[] layout)
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    _layer1Data[x, y] = 1;
                }
            }

            GenerateLayer1Visuals();


            for (int y = 0; y < Height; y++)
            {
                string rand = layout[y];
                for (int x = 0; x < Width; x++)
                {
                    char c = rand[x];
                    if (c == 'W')
                    {
                        AddObstacle(x, y, new IndestructibleWall(this.Game));
                    }
                    else if (c == 'I')
                    {
                        AddObstacle(x, y, new IceWall(this.Game));
                    }
                }
            }
        }

        public void AddSpecialEntity(int x, int y, SpecialEntity entity)
        {
            entity.Position = new Vector2(x * TILE_SIZE, y * TILE_SIZE);
            this.AddChild(entity);

            foreach (var comp in entity.GetComponents())
            {
                int gridX = x + (int)(comp.Position.X / TILE_SIZE);
                int gridY = y + (int)(comp.Position.Y / TILE_SIZE);
                _layer2Nodes[GetKey(gridX, gridY)] = comp;
            }
        }
        public void AddCampfire(int x, int y, Campfire fire)
        {
            fire.Position = new Vector2(x * TILE_SIZE, y * TILE_SIZE);
            _layer4Nodes[GetKey(x, y)] = fire;
            this.AddChild(fire);
        }
    }
}