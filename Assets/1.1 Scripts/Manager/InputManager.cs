using UnityEngine;
using DG.Tweening;
using System.Collections;
using FourtySevenSunshine.MaskProtoType.Grid;
using SL = FourtySevenSunshine.MaskProtoType.ServiceLocator;

namespace FourtySevenSunshine.MaskProtoType.Manager {
    public class InputManager : MonoBehaviour
    {
        private GridManager gridManager;
        private Camera mainCam;
        private MaskTile firstTile;
        private MaskTile secondTile;

        private bool isSwapping = false;
        [SerializeField] private float swapDuration = 0.2f;

        private void Start()
        {
            SL.ServiceLocator.ForSceneOf(this).Get(out gridManager);
            mainCam = Camera.main;
        }

        private void Update()
        {
            if (isSwapping) return;
            HandleMouseInput();
        }

        private void HandleMouseInput()
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector2 mousePos = mainCam.ScreenToWorldPoint(Input.mousePosition);
                Collider2D hit = Physics2D.OverlapPoint(mousePos);

                if (hit && hit.TryGetComponent(out MaskTile tile))
                {
                    if (firstTile == null)
                    {
                        firstTile = tile;
                        Highlight(firstTile, true);
                    }
                    else if (secondTile == null && tile != firstTile)
                    {
                        secondTile = tile;
                        Highlight(secondTile, true);

                        if (AreAdjacent(firstTile, secondTile))
                            StartCoroutine(SwapTiles(firstTile, secondTile));
                        else
                            ResetSelection();
                    }
                }
            }
        }

        private bool AreAdjacent(MaskTile a, MaskTile b)
        {
            int dx = Mathf.Abs(a.X - b.X);
            int dy = Mathf.Abs(a.Y - b.Y);
            return (dx == 1 && dy == 0) || (dx == 0 && dy == 1);
        }

        private IEnumerator SwapTiles(MaskTile a, MaskTile b)
        {
            isSwapping = true;
            Vector3 posA = a.transform.position;
            Vector3 posB = b.transform.position;

            Sequence seq = DOTween.Sequence();
            seq.Join(a.transform.DOMove(posB, swapDuration))
               .Join(b.transform.DOMove(posA, swapDuration));
            yield return seq.WaitForCompletion();
            bool matched = gridManager.TrySwapAndCheck(a, b);

            if (!matched)
            {
                Sequence revert = DOTween.Sequence();
                revert.Join(a.transform.DOMove(posA, swapDuration * 0.7f).SetEase(Ease.OutBack));
                revert.Join(b.transform.DOMove(posB, swapDuration * 0.7f).SetEase(Ease.OutBack));
                yield return revert.WaitForCompletion();
            }

            ResetSelection();   
            isSwapping = false;
        }

        private void Highlight(MaskTile tile, bool active)
        {
            tile.SetHighlight(active);
        }

        private void ResetSelection()
        {
            if (firstTile != null) Highlight(firstTile, false);
            if (secondTile != null) Highlight(secondTile, false);
            firstTile = null;
            secondTile = null;
        }
    }
}

