using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using SL = FourtySevenSunshine.MaskProtoType.ServiceLocator;
using DG.Tweening;
using Unity.Cinemachine;
using FourtySevenSunshine.MaskProtoType.Manager.Mission;

namespace FourtySevenSunshine.MaskProtoType.Grid
{
    public class GridManager : MonoBehaviour
    {
        [Header("GridManager")]
        [SerializeField] private int width = 6;
        [SerializeField] private int height = 6;
        [SerializeField] private float spacing = 1.1f;
        [SerializeField] private MaskTile[] maskPrefabs;
        [SerializeField] private ParticleSystem clearEffect;
        [SerializeField] private CinemachineImpulseSource impulseSource;

        private MaskTile[,] maskTiles;

        private float tileSpacing;
        private Vector2 startPos;

        private MissionManager missionManager;

        private void Awake()
        {
            SL.ServiceLocator.ForSceneOf(this).Register(this);
        }

        private void Start()
        {
            SL.ServiceLocator.ForSceneOf(this).Get(out missionManager);

            GenerateGrid();
            StartCoroutine(CheckAndClearMatches());
        }

        private void GenerateGrid()
        {
            maskTiles = new MaskTile[width, height];

            float tileSize = maskPrefabs[0].SpriteRender.bounds.size.x;
            tileSpacing = tileSize * spacing;

            startPos = new Vector2(
                -((width - 1) * tileSpacing) / 2f,
                -((height - 1) * tileSpacing) / 2f
            );

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    Vector3 spawnPos = GetWorldPos(x, y);
                    SpawnRandomTile(x, y, spawnPos);
                }
            }
        }

        private Vector3 GetWorldPos(int x, int y) =>
            new Vector3(startPos.x + x * tileSpacing, startPos.y + y * tileSpacing, 0f);

        private void SpawnRandomTile(int x, int y, Vector3 position)
        {
            MaskTile prefab = maskPrefabs[Random.Range(0, maskPrefabs.Length)];
            MaskTile newTile = Instantiate(prefab, position, Quaternion.identity, transform);
            newTile.Init(x, y, newTile.SpriteRender.sprite);
            maskTiles[x, y] = newTile;
        }

        public void SwapInGrid(MaskTile a, MaskTile b)
        {
            int ax = a.X, ay = a.Y;
            int bx = b.X, by = b.Y;

            maskTiles[ax, ay] = b;
            maskTiles[bx, by] = a;

            a.Init(bx, by, a.SpriteRender.sprite);
            b.Init(ax, ay, b.SpriteRender.sprite);

            StartCoroutine(CheckAndClearMatches());
        }

        public bool TrySwapAndCheck(MaskTile a, MaskTile b)
        {
            int ax = a.X, ay = a.Y;
            int bx = b.X, by = b.Y;

            maskTiles[ax, ay] = b;
            maskTiles[bx, by] = a;
            a.Init(bx, by, a.SpriteRender.sprite);
            b.Init(ax, ay, b.SpriteRender.sprite);

            MatchDetector detector = new(maskTiles);
            var matches = detector.DetectMatches();

            if (matches.Count > 0)
            {
                StartCoroutine(CheckAndClearMatches());
                return true;
            }

            maskTiles[ax, ay] = a;
            maskTiles[bx, by] = b;
            a.Init(ax, ay, a.SpriteRender.sprite);
            b.Init(bx, by, b.SpriteRender.sprite);
            return false;
        }

        private IEnumerator CheckAndClearMatches()
        {
            yield return new WaitForSeconds(0.05f);

            MatchDetector detector = new(maskTiles);
            List<MaskTile> matches = detector.DetectMatches();

            if (matches.Count > 0)
            {
                yield return ClearMatches(matches);
                yield return DropMask();
                yield return new WaitForSeconds(0.05f);
                StartCoroutine(CheckAndClearMatches());
            }
        }

        private IEnumerator ClearMatches(List<MaskTile> matches)
        {
            foreach (var tile in matches)
            {
                if (clearEffect != null) Instantiate(clearEffect, tile.transform.position, Quaternion.identity);
                if (impulseSource != null)
                {
                    float intensity = Mathf.Clamp(matches.Count / 7f, 0.2f, 0.5f);
                    Vector3 shakeDir = Vector3.up * 0.25f * intensity;
                    impulseSource.GenerateImpulse(shakeDir);
                }
                maskTiles[tile.X, tile.Y] = null;
                Destroy(tile.gameObject);
            }
            if (missionManager != null)
            {
                int score = 30 + Mathf.Max(0, (matches.Count - 3)) * 10;
                missionManager.ProgressMission(MissionType.Score, score);
                Debug.Log($"[Mission] Type=Score | +{score} điểm | Total={missionManager.GetTotalScore()}");
            }
            yield return null;
        }

        private IEnumerator DropMask()
        {
            for (int x = 0; x < width; x++)
            {
                int nextFillY = 0;

                for (int y = 0; y < height; y++)
                {
                    var tile = maskTiles[x, y];
                    if (tile == null) continue;

                    if (y != nextFillY)
                    {
                        maskTiles[x, nextFillY] = tile;
                        maskTiles[x, y] = null;

                        Vector3 targetPos = GetWorldPos(x, nextFillY);
                        tile.transform
                            .DOMove(targetPos, 0.3f)
                            .SetEase(Ease.OutCubic)
                            .SetDelay(Random.Range(0f, 0.05f)); 
                        tile.Init(x, nextFillY, tile.SpriteRender.sprite);
                    }

                    nextFillY++;
                }

                for (int y = nextFillY; y < height; y++)
                {
                    Vector3 targetPos = GetWorldPos(x, y);
                    Vector3 spawnPos = targetPos + Vector3.up * (tileSpacing * 2f);

                    MaskTile prefab = maskPrefabs[Random.Range(0, maskPrefabs.Length)];
                    MaskTile newTile = Instantiate(prefab, spawnPos, Quaternion.identity, transform);
                    newTile.Init(x, y, newTile.SpriteRender.sprite);
                    maskTiles[x, y] = newTile;

                    newTile.transform
                        .DOMove(targetPos, 0.25f)
                        .SetEase(Ease.OutCubic)
                        .SetDelay(Random.Range(0f, 0.05f)); 
                }
            }

            yield return new WaitForSeconds(0.4f);
        }
    }
}
