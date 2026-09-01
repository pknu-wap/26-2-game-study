using UnityEngine;

public class FarmerHp : MonoBehaviour 
{
    private const float MaxHp = 100f;

    private float _currentHp = MaxHp;
    //현재 체력을 담는 변수를 만들고 시작할 때 최대 체력으로 채워둔다. (이거는 고정적이지 않음. const가 없기 때문.)

    public void TakeDamage(float damage)
        //농부가 맞았을 때 전용 함수.
        //적이나 다른 공격이 농부의 TakeDamage를 불러서 데미지를 전달해주는 구조.
    {
        _currentHp -= damage;
        // _currentHp = _currentHp - damage
        Debug.Log("농부체력" + _currentHp);
        //화면 하단 유니티 콘솔 창에 현재 남은 체력을 숫자로 출력한다.
    }


}
