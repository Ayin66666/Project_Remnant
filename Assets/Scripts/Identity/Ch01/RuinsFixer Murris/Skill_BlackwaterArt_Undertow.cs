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
        corList.Add(Coin1);
    }

    // 1타 100% 데미지 비율
    // -> 해당 로직 변경 필요(기존 코루틴 오버라이드 없어짐)
    protected IEnumerator Coin1()
    {
        // 돌진하며 발차기 + 후폭풍 공격
        // 데미지 분배는 1타(50%) + 5타(10% x5)

        // 대상 바라보기
        SetFacing();

        // 돌진 + 공격
        Vector3 startPos = character.transform.position;
        Vector3 endPos = movePos[0].position;
        bool isAttack = false;
        float timer = 0;
        while (timer < 1)
        {
            // 공격 체크
            if (timer > 0.5f && !isAttack)
            {
                isAttack = true;
                // Attack1_1();
            }

            timer += Time.deltaTime / 0.35f;
            character.transform.position = Vector3.Lerp(startPos, endPos, timer);
            yield return null;
        }

        // 딜레이
        yield return new WaitForSeconds(0.25f);

        // 추가타
        for (int i = 0; i < 5; i++)
        {
            // Attack1_2();
            yield return new WaitForSeconds(0.1f);
        }

        // 공격 종료
        character.SetAttackState(false);
    }
}
