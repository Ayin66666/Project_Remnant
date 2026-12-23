using System.Collections;
using UnityEngine;
using DG.Tweening;


public class Skill_BlackwaterArt_SinkingCurrent : SkillBase
{
    [Header("---Skill Setting---")]
    [SerializeField] private Transform[] movePos;
    [SerializeField] private GameObject rushEffect1;
    [SerializeField] private GameObject rushEffect2;

    // 적을 지나치며 강한 일격
    // 뒤로 후려차며 2타
    // 데미지 분배는 1타(40%) + 1타(60%)
    private void Start()
    {
        // 코인 코루틴 List에 추가하는 로직
        corList.Add(Coin1);
        corList.Add(Coin2);
    }

    /// <summary>
    /// 1번 코인 동작 코루틴 (40% 데미지)
    /// </summary>
    /// <returns></returns>
    private IEnumerator Coin1()
    {
        // 대상 바라보기
        SetFacing();

        // 자신을 주시 대상으로 설정
        CameraManager.instance.SetLookTarget(true, character.gameObject);

        // 1타 - 공격하며 뒤로 넘어가기(40%)
        bool isAttack = false;
        Vector3 startPos = character.transform.position;
        Vector3 endPos = movePos[0].transform.position;
        float timer = 0;
        while (timer < 1)
        {
            timer += Time.deltaTime / 0.15f;
            character.transform.position = Vector3.Lerp(startPos, endPos, timer);

            if(rushEffect1 != null) 
                rushEffect1.SetActive(true);

            if (timer > 0.5f && !isAttack)
            {
                // 1타 (40%)
                isAttack = true;
                for (int i = 0; i < useData.targets.Count; i++)
                {
                    AttackInfo info = MakeDamageInfo(0, useData.targets[i]);
                    useData.targets[i].TakeDamage(info);
                }

                // 카메라 효과
                CameraManager.instance.CamShake(0.25f, 3f);
                CameraManager.instance.Zoom(4f, 0.15f);
            }

            yield return null;
        }

        // 딜레이
        yield return new WaitForSeconds(0.5f);
    }

    /// <summary>
    /// 2번 코인 동작 코루틴 (60% 데미지 / 단일 60 & 후폭풍 5타 40%)
    /// </summary>
    /// <returns></returns>
    private IEnumerator Coin2()
    {
        // 대상 바라보기
        SetFacing();

        // 2타 - 뒤로 후려차기(60%)
        Vector3 startPos = character.transform.position;
        Vector3 endPos = movePos[1].transform.position;
        float timer = 0;
        while (timer < 1)
        {
            timer += Time.deltaTime / 0.075f;
            character.transform.position = Vector3.Lerp(startPos, endPos, timer);

            yield return null;
        }

        // 카메라 효과
        CameraManager.instance.CamShake(0.25f, 5f);
        CameraManager.instance.Zoom(6f, 0.15f);

        // 2타 (60%)
        // 단일 공격 - 데미지 
        for (int i = 0; i < useData.targets.Count; i++)
        {
            AttackInfo info = MakeDamageInfo(1, useData.targets[i]);
            StartCoroutine(DCor(info, useData.targets[i]));
        }

        // 이펙트 딜레이
        yield return new WaitForSeconds(0.4f);

        // 주시 대상 해제
        CameraManager.instance.SetLookTarget(false, null);
    }

    /// <summary>
    /// 후폭풍 데미지 전달을 위한 코루틴
    /// </summary>
    /// <param name="info"></param>
    /// <param name="target"></param>
    /// <returns></returns>
    private IEnumerator DCor(AttackInfo info, CharacterBase target)
    {
        // 강한 1타(60%)
        int oDamage = info.damage;
        info.damage = (int)(oDamage * 0.6f);
        target.TakeDamage(info);

        // 딜레이
        yield return new WaitForSeconds(0.1f);

        // 후폭풍 5타(40 / 5%)
        info.damage = oDamage / 5;
        for (int i = 0; i < 5; i++)
        {
            target.TakeDamage(info);

            // 다음 데미지 딜레이
            yield return new WaitForSeconds(0.05f);
        }
    }
}
