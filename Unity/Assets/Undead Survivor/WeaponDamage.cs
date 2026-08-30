using UnityEngine;

public class WeaponDamage : MonoBehaviour 
{
    private const float Damage = 20f;

    private void OnTriggerEnter2D(Collider2D other)

    //삽이 무언가에 처음 닿는 순간 딱 한번만 실행하는 유니티의 충돌감지 함수
    // <-> OnTriggerStay2D : is Trigger 가 켜진 충돌체 안에 다른 물체가 머물러 있는 동안 매 물리 프레임 마다 계속 실행되는 유니티 약속 함수.

    {
        other.GetComponent<EnemyHp>().TakeDamage(Damage); 
        //삽이 닿은 상대방의 주머니를 뒤져서 EnemyHp라는 스크립트를 찾아낸다. 찾아낸 적의 스크립트에 있는 TakeDamage 함수를 실행시킨다.
    }



}
