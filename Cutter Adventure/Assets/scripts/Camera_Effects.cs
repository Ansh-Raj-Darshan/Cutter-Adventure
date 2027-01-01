using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using Unity.Cinemachine;
public class Camera_Effects : MonoBehaviour
{
    [SerializeField] private Volume slowMotionEffect;
    [SerializeField] private float CameraSize_SlowMotion = 4.5f;
    [SerializeField] private float CameraSize_Normal = 5f;

    [SerializeField] private CinemachineCamera MainCamera;
    [SerializeField] private float duration = 0.3f;

    private Coroutine _activeFadeCoroutine;

    void Awake()
    {
        slowMotionEffect.weight = 0f;
    }

    public void SlowMotion(bool isActive)
    {
        if (_activeFadeCoroutine != null)
        {
            StopCoroutine(_activeFadeCoroutine);
        }

        if (isActive)
        {
            _activeFadeCoroutine = StartCoroutine(SmoothTransition(0.6f, CameraSize_SlowMotion, duration));
        }
        else
        {
            _activeFadeCoroutine = StartCoroutine(SmoothTransition(0f, CameraSize_Normal, duration));
        }
    }

    private IEnumerator SmoothTransition(float targetWeight, float targetCamSize, float duration)
    {
        float startWeight = slowMotionEffect.weight;
        float startCamSize = MainCamera.Lens.OrthographicSize;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsedTime / duration);
            
            // t = Mathf.SmoothStep(0f, 1f, t);

            slowMotionEffect.weight = Mathf.Lerp(startWeight, targetWeight, t);
            MainCamera.Lens.OrthographicSize = Mathf.Lerp(startCamSize, targetCamSize, t);
            
            yield return null;
        }

        slowMotionEffect.weight = targetWeight;
        MainCamera.Lens.OrthographicSize = targetCamSize;
        _activeFadeCoroutine = null;
    }
}