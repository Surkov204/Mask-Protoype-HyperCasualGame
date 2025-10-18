using UnityEngine;

namespace FourtySevenSunshine.MaskProtoType.ServiceLocator
{
    [AddComponentMenu("DatltExtend/ServiceLocator/GlobalBootstrapper")]
    public class ServiceLocatorGlobalBootstrapper : Bootstrapper
    {
        [SerializeField] private bool dontDestroyOnLoad = true;

        protected override void Bootstrap()
        {
            Container.ConfigureAsGlobal(dontDestroyOnLoad);
        }
    }
}
