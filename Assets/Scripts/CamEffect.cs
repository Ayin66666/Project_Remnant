using System.Collections;
using UnityEngine;
using Cinemachine;


public class CamEffect : MonoBehaviour
{
    public static CamEffect instance;

    [Header("---Setting---")]
    [SerializeField] private bool isCamMoving;
    private Coroutine camMoveCoroutine;
    private Coroutine camShakeCoroutine;
    public bool IsCamMoving => isCamMoving;

    [Header("---Component---")]
    [SerializeField] private Camera cam;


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
    }


    #region Camera Effect
    /// <summary>
    /// 카메라 이동
    /// </summary>
    /// <param name="targetPos"></param>
    /// <param name="duration"></param>
    public void CamMove(Transform targetPos, float duration)
    {
        if(camMoveCoroutine != null) StopCoroutine(camMoveCoroutine);
        camMoveCoroutine = StartCoroutine(CamMoveCoroutine(targetPos, duration));
    }

    private IEnumerator CamMoveCoroutine(Transform targetPos, float duration)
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
        camShakeCoroutine = StartCoroutine(CamShakeCoroutine(power, duration));
    }

    private IEnumerator CamShakeCoroutine(float duration, float power)
    {
        // 시네머신 기반 카메라 흔들기 로직 구현 필요
        yield return null;
    }
    #endregion
}
