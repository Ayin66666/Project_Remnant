using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// 하는 동작
// 1. 애니메이션 제어
// 2. 이펙트 & 데미지 이벤트 함수
// 3. 스킬의 세부 동작 & 조건은 상속받은 스크립트에서 구현

public abstract class SkillBase : MonoBehaviour
{
    [Header("---Setting---")]
    protected Coroutine useCoroutine;
    private Coroutine coinActionCoroutine;

    [Header("---Runtime Data---")]
    /// <summary>
    /// 조건을 만족하여 스킬 데미지에 영향을 줄 효과 리스트
    /// </summary>
    [SerializeField] protected List<SkillEffectRuntimeData> effectRuntimeList;
    /// <summary>
    /// 코인별로 동작 코루틴을 나눠서 저장한 List
    /// </summary>
    protected List<Func<IEnumerator>> corList = new List<Func<IEnumerator>>();
    /// <summary>
    /// 스킬 동작 데이터(타겟, 코인 파괴 여부, 코인 앞뒷면)
    /// </summary>
    [SerializeField] protected SkillUseData useData;

    [Header("---Component---")]
    [SerializeField] protected Animator anim;
    [SerializeField] protected SkillSO skillSO;
    [SerializeField] protected CharacterBase character;
    [SerializeField] protected Transform targetMovePos;
    protected List<Action> originalActions;
    public SkillSO SkillSO => skillSO;


    #region 계산 & 효과 로직
    /// <summary>
    /// 동작 조건 체크 로직 (조건에 부합하다면 True, 부합하지 않다면 False 반환)
    /// </summary>
    /// <param name="condition"></param>
    /// <returns></returns>
    private bool ConditionCheck(EffectNode.ConditionNode condition, CharacterBase checkTarget)
    {
        // 조건이 없다면 즉시 True 반환
        if (condition.compareType == EffectNode.CompareType.None)
            return true;

        // 조건 값 체크
        bool canUse = false;
        int total = 0;
        for (int i = 0; i < condition.values.Count; i++)
        {
            EffectRuntimeData data = checkTarget.GetEffect(condition.values[i].effect);
            if (data == null) continue;

            int val = condition.values[i].valueType == ValueType.Power ? data.power : data.count;
            total += val;
        }

        // 조건 확인
        switch (condition.compareType)
        {
            case EffectNode.CompareType.LessEqual:
                // 체크 값이 조건보다 작거나 같다면
                canUse = total <= condition.conditionValue;
                break;

            case EffectNode.CompareType.Equal:
                // 체크 값이 조건과 같다면
                canUse = total == condition.conditionValue;
                break;

            case EffectNode.CompareType.GreaterEqual:
                // 체크 값이 조건보다 크거나 같다면
                canUse = total >= condition.conditionValue;
                break;
        }

        // 결과값 반환
        return canUse;
    }

    /// <summary>
    /// 스킬 효과 발동 함수
    /// </summary>
    protected void ApplyEffect(EffectNode effectNode, List<CharacterBase> targets)
    {
        // 타겟 체크 (사망 혹은 이외의 이유로 없어졌다면 종료)
        if (effectNode.Condition.checkTarget != EffectNode.TargetType.Self && targets.Count == 0)
            return;

        // 동작 조건 체크 -> Targets 의 0번은 메인 타겟 고정
        CharacterBase checkTarget = effectNode.Condition.checkTarget ==
            EffectNode.TargetType.Self ? character : targets[0];

        if (!ConditionCheck(effectNode.Condition, checkTarget))
            return;

        // 동작 타입 체크
        switch (effectNode.Action.actionType)
        {
            case ActionType.None:
                break;

            case ActionType.AddEffect:
                EffectRuntimeData effectData = new EffectRuntimeData()
                {
                    effectSO = effectNode.Action.valueNode.effect,
                    power = effectNode.Action.valueNode.value,
                    count = effectNode.Action.valueNode.duration,
                };

                foreach (var target in targets)
                {
                    target.AddEffect(effectData);
                }
                break;

            case ActionType.RemoveEffect:
                effectData = new EffectRuntimeData()
                {
                    effectSO = effectNode.Action.valueNode.effect,
                    power = effectNode.Action.valueNode.value,
                    count = effectNode.Action.valueNode.duration,
                };

                foreach (var target in targets)
                {
                    target.RemoveEffect(effectData);
                }
                break;

            case ActionType.SkillEffect:
                // 26.08.05
                // 스킬 이펙트의 경우 무조건 사용자에게 부여되는 효과임!
                // 조건 만족 시 런타임 데이터를 제작해서 List에 넣고,
                // 스킬 데미지 계산 시 해당 List를 확인 후
                // 데미지 계산에 적용하는 방식으로 구현함!

                // 데이터 생성
                SkillEffectRuntimeData runtimeData = new SkillEffectRuntimeData(
                    (SkillEffectSO)effectNode.Action.valueNode.effect,
                    EffectRange.Skill,
                    effectNode.Action.valueNode.value
                    );

                effectRuntimeList.Add(runtimeData);
                break;

            case ActionType.Original:
                UseOriginalEffect(effectNode.Action.originalActionId);
                break;
        }
    }

    /// <summary>
    /// 해당 코인의 데미지 계산 후 반환
    /// -> 즉시 타겟에세 전달하지 않는 이유는 데미지 연출(틱뎀)표현은 skill 스크립트에서 진행하기 때문
    /// </summary>
    protected AttackInfo MakeDamageInfo(int coinIndex, CharacterBase target)
    {
        // 계산을 위한 데이터 제작
        CalInfo info = new CalInfo
        {
            attacker = character,
            skill = skillSO,
            coinValue = skillSO.syncDatas[character.Sync].coins[coinIndex].DamagePercent * 0.01f,
            isFront = true,
            isCritical = false,
            isBreak = false,
            actions = null,
            defender = target
        };

        // 데미지 정보 제작
        AttackInfo attackInfo = new AttackInfo
        {
            attackType = skillSO.attackType,
            sinType = skillSO.sinType,
            isCritical = false,
            damage = DamageCalculator.CalculateDamage(info)
        };

        // 데미지 전달
        return attackInfo;
    }

    /// <summary>
    /// 오리지널 액션을 호출하는 함수
    /// </summary>
    /// <param name="index"></param>
    protected void UseOriginalEffect(int index)
    {
        if (originalActions.Count < index || index < 0)
            return;

        originalActions[index]?.Invoke();
    }

    [System.Serializable]
    /// <summary>
    /// 스킬 효과 런타임 데이터
    /// </summary>
    public class SkillEffectRuntimeData
    {
        [Header("---Skill EffectRuntime Data---")]
        public SkillEffectSO so;
        public EffectRange effectRange;
        public int value;

        /// <summary>
        /// 생성자 - 데이터 생성 시 무조건 데이터가 빈 곳이 없도록 만들어야 함!
        /// </summary>
        /// <param name="so"></param>
        /// <param name="effectRange"></param>
        /// <param name="value"></param>
        public SkillEffectRuntimeData(SkillEffectSO so, EffectRange effectRange, int value)
        {
            this.so = so;
            this.effectRange = effectRange;
            this.value = value;
        }
    }
    #endregion


    #region 동작 로직
    /// <summary>
    /// 스킬 동작 호출 함수
    /// </summary>
    public virtual void Use(SkillUseData useData)
    {
        // 체크
        if(useData.coinToss == null || useData.isCoinDestroy == null || useData.targets == null)
        {
            Debug.LogError($"데이터가 온전하지 않아 스킬 동작 불가 {useData.coinToss} / {useData.isCoinDestroy} / {useData.targets}");
            return;
        }

        // 동작 초기화
        SkillReset();

        // 데이터 세팅
        this.useData = useData;
        character.SetAttackState(true);
        character.characterUI.skillUI.SetUp(true, character.Sync, skillSO);

        // 적 위치 조절 (내 앞으로 이동)
        foreach (CharacterBase ch in useData.targets)
        {
            ch.SetPos(targetMovePos);
        }

        // 사용 시 효과 적용
        for (int i = 0; i < skillSO.syncDatas[character.Sync].skillEffects.Count; i++)
        {
            ApplyEffect(skillSO.syncDatas[character.Sync].skillEffects[i], useData.targets);
        }

        // 공격 액션 동작
        if (useCoroutine != null) StopCoroutine(useCoroutine);
        useCoroutine = StartCoroutine(SkillAction(useData));
    }

    /// <summary>
    /// 코인 파괴 여부 체크 후 코인 별 동작 코루틴 호출 함수
    /// </summary>
    /// <param name="useData"></param>
    /// <returns></returns>
    public IEnumerator SkillAction(SkillUseData useData)
    {
        Debug.Log("스킬 동작 시작");
        Debug.Log($"코인 개수 : {corList.Count}");

        // 코인 개수만큼 체크
        for (int i = 0; i < corList.Count; i++)
        {
            Debug.Log($"{corList.Count}번 코인 동작 호출");

            // 기존 코루틴 동작 정지(중복 호출 방지용)
            if (coinActionCoroutine != null) 
                StopCoroutine(coinActionCoroutine);

            // 코인 타입 체크
            switch (skillSO.syncDatas[character.Sync].coins[i].Coin)
            {
                case CoinType.Normal:
                    // 코인 파괴 여부 체크
                    if (useData.isCoinDestroy[i]) 
                        continue;
                    else
                        coinActionCoroutine = StartCoroutine(corList[i]());
                    break;

                case CoinType.Unbroken:
                    coinActionCoroutine = StartCoroutine(corList[i]());
                    break;
            }

            // 동작 대기 -> 코루틴 내에 동작이 끝날때까지 대기하는 로직이 들어가 있음!
            yield return coinActionCoroutine;
        }
    }

    /// <summary>
    /// 캐릭터의 바라보는 방향을 타겟에 맞춰 설정해주는 함수
    /// </summary>
    public void SetFacing()
    {
        // 바라볼 대상 오브젝트 설정
        // (0번이 메인 타겟인데 사망했을 경우, 다음 타겟을 메인으로 잡는 로직)
        Transform target = null;
        for(int i = 0; i < useData.targets.Count; i++)
        {
            if (useData.targets[i] != null)
            {
                target = useData.targets[i].transform;
                break;
            }
        }

        if(target == null)
        {
            Debug.LogError("타겟이 존재하지 않아 바라보는 방향을 설정할 수 없음");
            return;
        }

        CharacterBase.Facing fa = (character.transform.position.x - target.position.x) > 0 ? 
        CharacterBase.Facing.Left : CharacterBase.Facing.Right;
        character.SetFacing(fa);
    }

    /// <summary>
    /// 동작 초기화
    /// </summary>
    public virtual void SkillReset()
    {
        // 스킬 동작 정지
        if(useCoroutine != null) StopCoroutine(useCoroutine);
        if (coinActionCoroutine != null) StopCoroutine(coinActionCoroutine);

        // 적용 효과 리스트 초기화
        effectRuntimeList.Clear();

        // 스킬 사용 데이터 초기화
        useData.isCoinDestroy.Clear();
        useData.targets.Clear();
        useData.coinToss.Clear();

        // 이펙트 초기화는 override해서 진행
    }
    #endregion
}


[System.Serializable]
public struct SkillUseData
{
    [Header("---Use Data---")]
    /// <summary>
    /// 공격 대상
    /// </summary>
    public List<CharacterBase> targets;
    /// <summary>
    /// 코인 파괴 여부
    /// </summary>
    public List<bool> isCoinDestroy;
    /// <summary>
    /// 코인 앞뒷면 여부 (앞면 : true, 뒷면 : false)
    /// </summary>
    public List<bool> coinToss;
}