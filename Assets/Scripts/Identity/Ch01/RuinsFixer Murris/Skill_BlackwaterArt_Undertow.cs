using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Skill_BlackwaterArt_Undertow : SkillBase
{
    // 1스킬 (강화)
    [Header("---Skill Setting---")]
    [SerializeField] private List<Transform> movePos;

    private void Start()
    {
        // 코인 코루틴 제작 후 List에 추가 필요
        // corList.Add(action);
    }

    // 1타 100% 데미지 비율
    // -> 해당 로직 변경 필요(기존 코루틴 오버라이드 없어짐)
    protected IEnumerator SkillAction(SkillUseData useData)
    {
        // 데미지 분배는 1타(50%) + 5타(10% x5)

        // 대상 바라보기
        SetFacing();

        // character.characterUI.ShowSkillUI();

        // 코인 토스 - 첫 토스에서 모든 결과가 나옴!
        List<bool> coinResult = character.CoinToss(skillSO.syncDatas[character.Sync].coins.Count);

        // 애니메이션 + 이동
        /*
        anim.SetTrigger("Action");
        anim.SetBool("isSkill_1-2", true);
        */

        Vector3 startPos = character.transform.position;
        Vector3 endPos = movePos[0].position;
        bool isAttack = false;
        float timer = 0;
        while (timer < 1)
        {
            if (timer > 0.5f && !isAttack)
            {
                isAttack = true;
                // Attack1_1();
            }

            timer += Time.deltaTime / 0.35f;
            character.transform.position = Vector3.Lerp(startPos, endPos, timer);
            yield return null;
        }

        // 추가타 호출
        // yield return StartCoroutine(Attack1_2());
        // anim.SetBool("isSkill_1-2", false);

        // 공격 종료
        character.SetAttackState(false);
    }
}
