using UnityEngine;

public class WeaponRotate : MonoBehaviour
{
    private const float Speed = 50f;

    private void Update()
        //화면이 새로 그려지는 매 프레임마다 실행된다.
    {
        transform.RotateAround(transform.parent.position, Vector3.back, Speed * Time.deltaTime);

        //transform.RotateAround(기준점, 회전축, 회전각도)
        //transform.parent.position : 내 부모 오브젝트(농부)의 현재 위치를 중심축으로 삼겠다.
        //Vector3.back : 화면 안쪽/바깥쪽을 뚫고 지나가는 z축을 의미한다. 시계방향으로 돌리라는 뜻.
    
    }


}
