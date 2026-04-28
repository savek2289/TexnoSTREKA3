using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class CameraDepthFix : MonoBehaviour
{
    private Camera cam;
    private UniversalAdditionalCameraData camData;

    void Start()
    {
        cam = GetComponent<Camera>();
        camData = cam.GetUniversalAdditionalCameraData();

        // Отключаем проблемные настройки
        if (camData != null)
        {
            camData.requiresDepthTexture = false;
            camData.requiresColorTexture = false;
        }

        // Настройки глубины
        cam.depthTextureMode = DepthTextureMode.None;
    }
}