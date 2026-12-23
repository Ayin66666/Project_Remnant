using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static System.Collections.Specialized.BitVector32;


public class SkillResuitUI : MonoBehaviour
{
    [Header("---Runtime Data---")]
    [SerializeField] private CharacterBase character;
    [SerializeField] private SkillSO skillSO;
    [SerializeField] private bool isCrushUI;
    [SerializeField] private List<GameObject> coins;
    private Coroutine crushCoroutine;

    [Header("---UI---")]
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI skillNameText;
    [SerializeField] private TextMeshProUGUI coinPowerText;
    [SerializeField] private TextMeshProUGUI totalPowerText;
    [SerializeField] private RectTransform coinRect;
    [SerializeField] private GameObject coinPrefab;


    // 코인은 합 진행 시 1개씩 표시되는 형태
    // 공격 진행 시 코인 전체 표시 후 앞 뒷면에 따라 컬러가 변경되는 형식


    /// <summary>
    /// 스킬 데이터를 받아 UI세팅 or 초기화
    /// </summary>
    /// <param name="isOn"></param>
    /// <param name="so"></param>
    public void SetUp(bool isOn, CharacterBase character, SkillSO so)
    {
        if (isOn)
        {
            // Null 체크
            if (so == null)
            {
                Debug.Log("스킬 SO가 null 상태에서 호출됨!");
                return;
            }

            if(character == null)
            {
                Debug.Log("캐릭터가 null 상태에서 호출됨!");
                return;
            }

            // 데이터 세팅
            skillSO = so;
            this.character = character;

            // UI 세팅
            icon.sprite = skillSO.Icon;
            skillNameText.text = skillSO.SkillName;
            coinPowerText.text = $"{skillSO.syncDatas[character.Sync].coinPower}";
            totalPowerText.text = $"{skillSO.syncDatas[character.Sync].originalPower}\n{skillSO.syncDatas[character.Sync].originalPower + (skillSO.syncDatas[character.Sync].coinPower * skillSO.syncDatas[character.Sync].coins.Count)}";
        }
        else
        {
            // 데이터 초기화
            skillSO = null;
            this.character = null;

            // UI 초기화
            icon.sprite = null;
            skillNameText.text = string.Empty;
            coinPowerText.text = string.Empty;
            totalPowerText.text = string.Empty;
            foreach (var coin in coins)
            {
                Destroy(coin);
            }

            coins.Clear();
        }
    }


    /// <summary>
    /// 합 진행 시 스킬의 위력 표시 UI 로직
    /// </summary>
    /// <param name="power"></param>
    public void CrushUI(List<bool> coinResuit, float delayTime)
    {
        // 스킬 위력 표시를 위해 필요한 데이터
        // 스킬, 동기화, 버프, 앞뒷면

        // 여기서 스킬, 동기화는 이미 데이터가 SetUp()에서 들어옴
        // 버프 = character 데이터가 있으니 여기서 뽑아낸다 치면 될듯
        // 앞뒷면 = 이거 어디서 가져오지?

        if (crushCoroutine != null) StopCoroutine(crushCoroutine);
        crushCoroutine = StartCoroutine(CorCrushUI(coinResuit, delayTime));
    }
    private IEnumerator CorCrushUI(List<bool> coinResuit, float delayTime)
    {
        isCrushUI = true;

        // 값 설정
        int sync = character.Sync;
        int basePower = skillSO.syncDatas[sync].originalPower;
        int coinPower = skillSO.syncDatas[sync].coinPower;
        int totalPower = 0;

        // 코인의 개수만큼 동작
        float delay = delayTime / skillSO.syncDatas[sync].coins.Count;
        totalPowerText.text = $"{totalPower}";
        for (int i = 0; i < skillSO.syncDatas[sync].coins.Count; i++)
        {
            // 코인 표시
            SetCoin(skillSO.syncDatas[sync].coins[i].Coin, coinResuit[i]);

            // 앞면이면 코인 위력만큼 값 추가 - 아니라면 추가 x
            totalPower = basePower + (coinResuit[i] ? (coinPower * (i + 1)) : 0);
            totalPowerText.text = $"{totalPower}";

            // 연출 딜레이
            yield return new WaitForSeconds(delay);
        }

        isCrushUI = false;
    }


    /// <summary>
    /// 표시 UI에 코인 표시 로직
    /// </summary>
    /// <param name="type"></param>
    /// <param name="isFront"></param>
    public void SetCoin(CoinType type, bool isFront)
    {
        // 코인 생성
        GameObject coin = Instantiate(coinPrefab, coinRect);

        // 타입별 컬러 세팅
        Image coinImage = coin.GetComponent<Image>();
        coinImage.color = type switch
        {
            CoinType.Normal => Color.white,
            CoinType.Unbroken => Color.red,
            _ => Color.white
        };

        // 코인 앞 뒷면 세팅
        coinImage.color *= isFront ? 1.0f : 0.7f;

        // 리스트 추가
        coins.Add(coin);
    }

    public void SetTotalPower()
    {

    }
}
