using Cinemachine;
using System.Collections;
using UnityEngine;


public class CameraManager : MonoBehaviour
{
    public static CameraManager instance;

    [Header("---Setting---")]
    [SerializeField] private bool isCamMoving;
    private Coroutine camMoveCoroutine;
    private Coroutine camZoomCoroutine;
    private Coroutine camShakeCoroutine;
    public bool IsCamMoving => isCamMoving;

    [Header("---Component---")]
    [SerializeField] private Camera cam;
    [SerializeField] private CinemachineVirtualCamera virtualCam;
    private CinemachineBasicMultiChannelPerlin virtualCamNoise;
    [SerializeField] private Transform originalCamPos;


    // 26.12.08
    // 카메라 리셋 기능은 흔들림은 즉시 제거, 줌인, 이동은 코루틴 종료 후 재호출로 동작하고 있음
    // 해당 방법이 더 자연스러울거라 판단하였으나, 게임 템포에 따라서는 즉시 원복으로 교체도 고려 필요

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        virtualCamNoise = virtualCam.GetCinemachineComponent<CinemachineBasicMultiChannelPerlin>();
    }


    #region Camera Effect
    /// <summary>
    /// 바라볼 대상 설정
    /// </summary>
    /// <param name="isLook"></param>
    /// <param name="target"></param>
    public void SetLookTarget(bool isLook, GameObject target)
    {
        Debug.Log($"카메라 타겟 세팅 : {isLook} / {target}");
        virtualCam.m_Follow = isLook ? target.transform : null;
    }


    /// <summary>
    /// 카메라 줌 인, 줌 아웃
    /// </summary>
    /// <param name="zoomAmount"></param>
    /// <param name="duration"></param>
    public void Zoom(float zoomAmount, float duration)
    {
        if (camZoomCoroutine != null) StopCoroutine(camZoomCoroutine);
        camZoomCoroutine = StartCoroutine(CorZoom(zoomAmount, duration));

        Debug.Log($"카메라 줌인 세팅 : {zoomAmount} / {duration}");
    }
    private IEnumerator CorZoom(float zoomAmount, float duration)
    {
        float timer = 0;
        float start = virtualCam.m_Lens.OrthographicSize;
        while (timer < 1)
        {
            timer += Time.deltaTime / duration;
            virtualCam.m_Lens.OrthographicSize = Mathf.Lerp(start, zoomAmount, timer);
            yield return null;
        }

        virtualCam.m_Lens.OrthographicSize = zoomAmount;
    }


    /// <summary>
    /// 카메라 이동
    /// </summary>
    /// <param name="targetPos"></param>
    /// <param name="duration"></param>
    public void CamMove(Transform targetPos, float duration)
    {
        if (camMoveCoroutine != null) StopCoroutine(camMoveCoroutine);
        camMoveCoroutine = StartCoroutine(CorCamMove(targetPos, duration));

        Debug.Log($"카메라 이동 세팅 : {targetPos} / {duration}");
    }
    private IEnumerator CorCamMove(Transform targetPos, float duration)
    {
        isCamMoving = true;

        Vector3 startPos = cam.transform.position;
        Vector3 endPos = targetPos.position;
        float timer = 0;
        while (timer < 1)
        {
            timer += Time.deltaTime / duration;
            cam.transform.position = Vector3.Lerp(startPos, endPos, timer);
            yield return null;
        }

        cam.transform.position = endPos;

        isCamMoving = false;
    }


    /// <summary>
    /// 카메라 흔들기
    /// </summary>
    /// <param name="duration"></param>
    /// <param name="power"></param>
    public void CamShake(float duration, float power)
    {
        if (camShakeCoroutine != null) StopCoroutine(camShakeCoroutine);
        camShakeCoroutine = StartCoroutine(CorCamShake(duration, power));

        Debug.Log($"카메라 흔들기 세팅 : {duration} / {power}");
    }
    private IEnumerator CorCamShake(float duration, float power)
    {
        // 시네머신 기반 카메라 흔들기 로직 구현 필요
        virtualCamNoise.m_AmplitudeGain = power;
        float timer = 0;

        while (timer < 1)
        {
            timer += Time.deltaTime / duration;
            virtualCamNoise.m_AmplitudeGain = Mathf.Lerp(power, 0, timer);
            yield return null;
        }

        virtualCamNoise.m_AmplitudeGain = 0;
    }


    /// <summary>
    /// 모든 효과 적용 해제 및 원복
    /// </summary>
    public void ResetCamera()
    {
        // 진행중인 코루틴 정지
        if (camMoveCoroutine != null) StopCoroutine(camMoveCoroutine);
        if (camZoomCoroutine != null) StopCoroutine(camZoomCoroutine);
        if (camShakeCoroutine != null) StopCoroutine(camShakeCoroutine);

        // 카메라 위치, 줌, 흔들기 초기화
        CamMove(originalCamPos, 1f);
        Zoom(6f, 1f);
        virtualCamNoise.m_AmplitudeGain = 0f;
    }
    #endregion
}
