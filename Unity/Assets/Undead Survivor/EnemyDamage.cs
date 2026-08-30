using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    private const float Damage = 0.5f;

    private void OnTriggerStay2D(Collider2D other)
    //OnTriggerStay2D : is Trigger 가 켜진 충돌체 안에 다른 물체가 머물러 있는 동안 매 물리 프레임 마다 계속 실행되는 유니티 약속 함수.
    //collider2d other : 내 몸에 닿은 상대방 정보가 other이라는 변수에 담겨 들어온다.
    {
        if (other.CompareTag("Player")) other.GetComponent<FarmerHp>().TakeDamage(Damage);
        //충돌 대상의 태그가 플레이어인지 확인하고 부딪힌 상대방, 즉 플레이어(농부)의 컴포넌트 중 FarmerHp라는 스크립트를 꺼내온다.그러고는 아까 농부 스크립트에서 만들어둔 public void TakeDamage 함수를 원격으로 실행한다. 
    }

}
