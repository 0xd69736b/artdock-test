using Unity.Netcode;
using UnityEngine;

namespace Core.Player
{
    public class PlayerCameraRig : NetworkBehaviour
    {
        [SerializeField]
        private GameObject eyesCamera;
        [SerializeField]
        private Renderer[] bodyParts;

        private GameObject sceneMainCam;

        public override void OnNetworkSpawn()
        {
            if (!IsOwner)
                return;

            sceneMainCam = Camera.main.gameObject;
            sceneMainCam.SetActive(false);
            eyesCamera.SetActive(true);

            for (int i = 0; i < bodyParts.Length; ++i)
            {
                bodyParts[i].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
            }
        }

        public override void OnNetworkDespawn()
        {
            if (!IsOwner)
                return;

            eyesCamera.SetActive(false);

            if(sceneMainCam != null)
                sceneMainCam.SetActive(true);
        }





    }
}
