using UnityEngine;

namespace FourtySevenSunshine.MaskProtoType.ServiceLocator
{
    [AddComponentMenu("DatltExtend/ServiceLocator/SceneBootstrapper")]
    public class ServiceLocatorSceneBootstrapper : Bootstrapper
    {
        protected override void Bootstrap()
        {
            Container.ConfigureForScene();
        }
    }
}
