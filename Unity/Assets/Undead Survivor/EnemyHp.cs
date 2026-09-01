using System.Runtime.CompilerServices;
using UnityEditor;
using UnityEngine;

public class EnemyHp : MonoBehaviour
{
    private const float MaxHp = 100f;
    [SerializeField] private GameObject expChip;
    //SerializeField : 직렬화 속성. (직접 표시하고 저장한다.)
    //적이 쓰러졌을 때 떨어드릴 경험치 칩 프리팹을 유니티 인스펙터 창에서 드래그앤 드롭(마우스로 끌어나다가 빈칸에 넣음)으로 넣을 수 있는 슬롯을 만든다.

    private float _currentHp = MaxHp;

    public void TakeDamage(float damage)
    {
        _currentHp -= damage;
        Debug.Log("적 체력" + _currentHp);
        if (_currentHp <= 0f)
        {
            Instantiate(expChip, transform.position, transform.rotation);
            //Instantiate (무엇을, 어디에, 어떤 각도로) 스폰한다.

         
            Destroy(gameObject);
        }   
    }
}
