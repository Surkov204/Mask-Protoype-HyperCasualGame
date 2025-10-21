using System.Collections.Generic;
using UnityEngine;
namespace FourtySevenSunshine.MaskProtoType.UISYSTEM
{
    public enum CanvasType
    {
        FullScreen,
        HUD,
        Popup,
        Loading
    }

    public class UIManager : MonoBehaviour
    {
        [SerializeField] private UIData uiData;
        [SerializeField] private Transform uiRoot;

        private UIBase currentFullScreen;
        private UIBase currentHUD;
        private Stack<UIBase> popupStack = new();

        private Dictionary<System.Type, List<UIBase>> spawned = new();

        public bool HasPopupOnTop => popupStack.Count > 0;

        private void Start()
        {
            foreach (var pair in uiData.GetAll())
            {
                if (pair.prefab != null && pair.prefab.Preload)
                {
                    var instance = Instantiate(pair.prefab, uiRoot);
                    instance.gameObject.SetActive(false);

                    var type = pair.prefab.GetType();
                    if (!spawned.ContainsKey(type))
                        spawned[type] = new List<UIBase>();

                    spawned[type].Add(instance);
                }
            }
        }

        private T GetOrSpawn<T>() where T : UIBase
        {
            var pair = uiData.Get<T>();
            if (pair == null)
            {
                Debug.LogWarning($"[UiManager] No config found for {typeof(T).Name}");
                return null;
            }

            if (spawned.TryGetValue(typeof(T), out var uiList))
            {
                foreach (var ui in uiList)
                {
                    if (ui != null && !ui.IsVisible)
                        return (T)ui;
                }
            }
            else
            {
                spawned[typeof(T)] = new List<UIBase>();
            }

            var instance = Instantiate(pair.prefab, uiRoot);
            var baseUI = instance.GetComponent<T>();
            spawned[typeof(T)].Add(baseUI);
            return baseUI;
        }

        public void Show<T>(object args = null) where T : UIBase
        {
            var ui = GetOrSpawn<T>();
            if (ui == null) return;

            switch (ui.CanvasType)
            {
                case CanvasType.FullScreen:
                    if (currentFullScreen != null) currentFullScreen.OnHide();
                    currentFullScreen = ui;
                    break;

                case CanvasType.HUD:
                    if (currentHUD != null) currentHUD.OnHide();
                    currentHUD = ui;
                    break;

                case CanvasType.Popup:
                    popupStack.Push(ui);
                    break;

                case CanvasType.Loading:
                    if (currentFullScreen != null) currentFullScreen.OnHide();
                    currentFullScreen = ui;
                    break;
            }

            ui.OnShow(args);
            UpdateTimeScale();
        }

        public void Hide<T>() where T : UIBase
        {
            if (!spawned.TryGetValue(typeof(T), out var uiList)) return;

            var ui = uiList.Find(x => x.IsVisible);
            if (ui == null) return;

            switch (ui.CanvasType)
            {
                case CanvasType.FullScreen:
                    if (currentFullScreen == ui) currentFullScreen = null;
                    break;

                case CanvasType.HUD:
                    if (currentHUD == ui) currentHUD = null;
                    break;

                case CanvasType.Popup:
                    if (popupStack.Count > 0 && popupStack.Peek() == ui)
                        popupStack.Pop();
                    break;

                case CanvasType.Loading:
                    if (currentFullScreen == ui) currentFullScreen = null;
                    break;
            }

            ui.OnHide();

            if (!ui.KeepAlive)
            {
                uiList.Remove(ui);
                Destroy(ui.gameObject);
            }

            UpdateTimeScale();
        }

        private void UpdateTimeScale()
        {
            foreach (var uiList in spawned.Values)
            {
                foreach (var ui in uiList)
                {
                    if (ui != null && ui.IsVisible && ui.PauseGameOnShow)
                    {
                        Time.timeScale = 0f;
                        return;
                    }
                }
            }
            Time.timeScale = 1f;
        }

        public bool IsVisible<T>() where T : UIBase
        {
            if (spawned.TryGetValue(typeof(T), out var uiList))
            {
                foreach (var ui in uiList)
                {
                    if (ui.IsVisible) return true;
                }
            }
            return false;
        }

        public void Back()
        {
            if (popupStack.Count > 0)
            {
                var top = popupStack.Pop();
                top.OnHide();

                if (popupStack.Count > 0)
                {
                    var prev = popupStack.Peek();
                    prev.OnShow(null);
                }

                UpdateTimeScale();
            }
        }
    }

}

