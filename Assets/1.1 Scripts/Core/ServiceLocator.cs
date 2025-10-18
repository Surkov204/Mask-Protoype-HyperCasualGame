using System;
using System.Collections.Generic;
using DatltExtend;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FourtySevenSunshine.MaskProtoType.ServiceLocator
{
    [AddComponentMenu("DatltExtend/ServiceLocator")]
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-1000)]
    public class ServiceLocator : MonoBehaviour
    {
        private static ServiceLocator global;
        private static Dictionary<Scene, ServiceLocator> sceneContainers = new();
        private readonly ServiceManager serviceManager = new();

        private const string k_globalServiceLocatorName = "[Global] ServiceLocator";
        private const string k_sceneServiceLocatorName = "[Scene] ServiceLocator";

        public void ConfigureAsGlobal(bool donDestroyOnLoad)
        {
            if (global == this)
            {
                DLogger.LogWarn("Global ServiceLocator is already configured.");
            }
            else if (global != null)
            {
                DLogger.LogError("Global ServiceLocator is already configured. Cannot reconfigure.");
            }
            else
            {
                global = this;
                if (donDestroyOnLoad)
                {
                    DontDestroyOnLoad(gameObject);
                }
            }
        }

        public void ConfigureForScene()
        {
            Scene scene = gameObject.scene;

            if (sceneContainers.ContainsKey(scene))
            {
                DLogger.LogError("ServiceLocator for this scene is already configured.");
                return;
            }

            sceneContainers.Add(scene, this);
        }

        public static ServiceLocator Global
        {
            get
            {
                if (global != null) return global;

                if (FindFirstObjectByType<ServiceLocatorGlobalBootstrapper>() is { } found)
                {
                    found.BootstrapOnDemand();
                    return global;
                }

                var container = new GameObject(k_globalServiceLocatorName, typeof(ServiceLocator));
                container.AddComponent<ServiceLocatorGlobalBootstrapper>().BootstrapOnDemand();

                return global;
            }
        }

        public static ServiceLocator ForSceneOf(MonoBehaviour monoBehaviour)
        {
            Scene scene = monoBehaviour.gameObject.scene;

            if (sceneContainers.TryGetValue(scene, out ServiceLocator container) && container != monoBehaviour)
            {
                return container;
            }

            var bootstrapper = FindFirstObjectByType<ServiceLocatorSceneBootstrapper>();
            if (bootstrapper != null && bootstrapper.Container != monoBehaviour)
            {
                bootstrapper.BootstrapOnDemand();
                return bootstrapper.Container;
            }

            var serviceLocatorObj = new GameObject(k_sceneServiceLocatorName, typeof(ServiceLocator), typeof(ServiceLocatorSceneBootstrapper));
            bootstrapper = serviceLocatorObj.GetComponent<ServiceLocatorSceneBootstrapper>();
            bootstrapper.BootstrapOnDemand();

            DLogger.LogInfo($"Created new ServiceLocator for scene: {scene.name}");
            return bootstrapper.Container;
        }

        public ServiceLocator Register<T>(T service)
        {
            serviceManager.Register(service);
            return this;
        }

        public ServiceLocator Register(Type type, object service)
        {
            serviceManager.Register(type, service);
            return this;
        }

        public ServiceLocator Get<T>(out T service) where T : class
        {
            if (TryGetService(out service))
            {
                return this;
            }

            if (typeof(T).IsSubclassOf(typeof(MonoBehaviour)))
            {
                throw new ArgumentException($"MonoBehaviour-derived service of type {typeof(T).FullName} not registered and cannot be auto-created.", nameof(T));
            }

            service = Activator.CreateInstance<T>();
            Register(typeof(T), service);

            return this;
        }

        private bool TryGetService<T>(out T service) where T : class
        {
            return serviceManager.TryGet(out service);
        }

        private void OnDestroy()
        {
            if (this == global)
            {
                global = null;
            }
            else if (sceneContainers.ContainsValue(this))
            {
                sceneContainers.Remove(gameObject.scene);
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            global = null;
            sceneContainers = new Dictionary<Scene, ServiceLocator>();
        }

#if UNITY_EDITOR
        [MenuItem("GameObject/ServiceLocator/Add Global")]
        private static void AddGlobal()
        {
            var gameObject = new GameObject(k_globalServiceLocatorName, typeof(ServiceLocatorGlobalBootstrapper));
        }

        [MenuItem("GameObject/ServiceLocator/Add Scene")]
        private static void AddScene()
        {
            var gameObject = new GameObject(k_sceneServiceLocatorName, typeof(ServiceLocatorSceneBootstrapper));
        }
#endif
    }
}
