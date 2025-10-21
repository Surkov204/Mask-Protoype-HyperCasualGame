using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FourtySevenSunshine.MaskProtoType.UISYSTEM {

    [RequireComponent(typeof(CanvasGroup))]
    public class UIBase : MonoBehaviour
    {
        [Header("Base Settings")]
        [SerializeField] private CanvasType canvasType = CanvasType.FullScreen;
        [SerializeField] private bool pauseGameOnShow = false;
        [SerializeField] private bool keepAlive = true;
        [SerializeField] private bool preload = false;

        [Header("Animation Settings")]
        [SerializeField] private float fadeDuration = 0.2f;
        [SerializeField] private Ease fadeEase = Ease.InQuad;
        [SerializeField] private Ease scaleEaseIn = Ease.OutBack;
        [SerializeField] private Ease scaleEaseOut = Ease.InQuad;

        [Header("Optional: Control Buttons")]
        [SerializeField] private List<Button> listButtonControl = new();

        private CanvasGroup canvasGroup;
        private Tween fadeTween, scaleTween;

        public bool IsVisible { get; private set; }
        public bool IsAnimating { get; private set; }

        public CanvasType CanvasType => canvasType;
        public bool PauseGameOnShow => pauseGameOnShow;
        public bool KeepAlive => keepAlive;
        public bool Preload => preload;

        protected virtual void Awake()
        {
            canvasGroup = GetComponent<CanvasGroup>();
            canvasGroup.alpha = 0f;
            gameObject.SetActive(false);
            OnInit();
        }

        protected virtual void OnInit() { }

        public virtual void OnShow(object args = null)
        {
            OnBeforeShow(args);
            PlayFadeIn();
        }

        public virtual void OnHide(System.Action onComplete = null)
        {
            PlayFadeOut(onComplete);
        }

        protected virtual void OnBeforeShow(object args) { }
        protected virtual void OnAfterShow() { }
        protected virtual void OnAfterHide() { }

        private void PlayFadeIn()
        {
            if (IsAnimating) return;
            IsAnimating = true;
            IsVisible = true;
            gameObject.SetActive(true);
            transform.SetAsLastSibling();

            fadeTween?.Kill();
            scaleTween?.Kill();

            canvasGroup.alpha = 0f;
            transform.localScale = Vector3.one * 0.8f;

            fadeTween = canvasGroup.DOFade(1f, fadeDuration)
                .SetEase(fadeEase)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    canvasGroup.alpha = 1f;
                    IsAnimating = false;
                    OnAfterShow();
                });

            scaleTween = transform.DOScale(1f, fadeDuration)
                .SetEase(scaleEaseIn)
                .SetUpdate(true);
        }

        private void PlayFadeOut(System.Action onComplete = null)
        {
            if (IsAnimating || !IsVisible) return;
            IsAnimating = true;
            IsVisible = false;

            fadeTween?.Kill();
            scaleTween?.Kill();

            fadeTween = canvasGroup.DOFade(0f, fadeDuration)
                .SetEase(fadeEase)
                .SetUpdate(true);

            scaleTween = transform.DOScale(0.9f, fadeDuration)
                .SetEase(scaleEaseOut)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    gameObject.SetActive(false);
                    IsAnimating = false;
                    OnAfterHide();
                    onComplete?.Invoke();
                });
        }

        public void BlockMultiClick(float delay = 0.2f)
        {
            foreach (var btn in listButtonControl)
                btn.interactable = false;

            DOVirtual.DelayedCall(delay, () =>
            {
                foreach (var btn in listButtonControl)
                    btn.interactable = true;
            });
        }

        public void SetInteractableControlButton(bool value)
        {
            foreach (var button in listButtonControl)
                button.interactable = value;
        }
    }
}
