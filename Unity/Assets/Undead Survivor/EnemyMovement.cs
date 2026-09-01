using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    private const float speed = 5f;
    private Transform _playerTransform;
    //쫓아갈 대상인 플레이어의 우치 정보를 담아둘 비공개 상자(_playerTrnasform)를 만들어 둠.
    private void Awake()
    //오브젝트가 태어나는 순간 딱 한 번 실행되는 함수.
    {
        _playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        //유니티 맵 전체를 뒤져서 태그가 플레이어로 붙어있는 대상을 찾아낸다. 그 플레이어 위치정보(transform)을 꺼내 _playerTransform에 저장해둔다.
    }
    private void Update()
        //매 프레임 플레이어 쪽으로 추적 이동
    {
        var direction = _playerTransform.position - transform.position;
        //도착지(플레이어 위치)-출발지(적의 위치)를 빼서 적이 플레이어를 향해 뻗는 화살표를 구함.
        //var은 컴퓨터가 알아서 데이터종류를 판단해 맞춰줌. (여기서는 백터3)
        direction.Normalize();
        //플레이어가 멀리 있든 가까이 잇든 상관없이 방향 화살표 길이를 딱 1로 정규화한다. 순수하게 방향만 남기는 작업.
        transform.Translate (Time.deltaTime * speed*direction);
    }
}
