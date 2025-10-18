using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace FourtySevenSunshine.MaskProtoType.Grid
{
    public class MatchDetector
    {
        private readonly MaskTile[,] tiles;
        private readonly int width;
        private readonly int height;

        public MatchDetector(MaskTile[,] grid)
        {
            tiles = grid;
            width = grid.GetLength(0);
            height = grid.GetLength(1);
        }

        public List<MaskTile> DetectMatches()
        {
            HashSet<MaskTile> matchedTiles = new();
            for (int y = 0; y < height; y++)
            {
                int matchCount = 1;

                for (int x = 1; x < width; x++)
                {
                    bool same = tiles[x, y] != null && tiles[x - 1, y] != null &&
                                tiles[x, y].SpriteRender.sprite == tiles[x - 1, y].SpriteRender.sprite;

                    if (same)
                    {
                        matchCount++;
                    }
                    else
                    {
                        if (matchCount >= 3)
                        {
                            for (int i = 0; i < matchCount; i++)
                                matchedTiles.Add(tiles[x - 1 - i, y]);
                        }
                        matchCount = 1;
                    }

                    if (x == width - 1 && matchCount >= 3)
                    {
                        for (int i = 0; i < matchCount; i++)
                            matchedTiles.Add(tiles[x - i, y]);
                    }
                }
            }

            for (int x = 0; x < width; x++)
            {
                int matchCount = 1;

                for (int y = 1; y < height; y++)
                {
                    bool same = tiles[x, y] != null && tiles[x, y - 1] != null &&
                                tiles[x, y].SpriteRender.sprite == tiles[x, y - 1].SpriteRender.sprite;

                    if (same)
                    {
                        matchCount++;
                    }
                    else
                    {
                        if (matchCount >= 3)
                        {
                            for (int i = 0; i < matchCount; i++)
                                matchedTiles.Add(tiles[x, y - 1 - i]);
                        }
                        matchCount = 1;
                    }

                    if (y == height - 1 && matchCount >= 3)
                    {
                        for (int i = 0; i < matchCount; i++)
                            matchedTiles.Add(tiles[x, y - i]);
                    }
                }
            }

            return matchedTiles.ToList();
        }
    }
}
