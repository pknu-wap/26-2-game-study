using UnityEngine;
using UnityEngine.EventSystems;

//유니티 엔진 기본 기능을 가져다 쓰겠다
using UnityEngine.InputSystem;
//키보드 마우스 입력 감지 시스템을 갖다 쓰겠다.

public class FarmerMovement : MonoBehaviour
//public class : 누구나 가져다 쓸 수 있는 새로운 부품을 만들겠다.
//MonoBehaviour : 이 C# 스크립트를 유니티에 적용할 수 있게 만들겠다.
{
    private const float Speed = 10f;
    //private : 내부에서 다뤄야 되는 핵심 데이터
    //const : 상수. 한 번 정해놓으면 게임이 끝날 때까지 절대 값을 바꿀 수 없는 변수
    //float : 소수점 7자리까지 있는 미세한 숫자를 담는 자료형 (int : 정수만 담는 자료형)
    //10f : 소수점이 들어간 숫자를 그냥 적으면 컴퓨터가 더블 자료형(소수점 아래 15-17자리까지 정확하게 담는 자료형)으로 인식해서 f를 써서 float 자료형임을 표현한다.
    private Vector3 _moveDirection;
    //왜 2D인데 백터3인가? : 유니티에서는 기본적으로 위치담당 매개변수를 백터3로 받는다. 거기에 2D의 경우 (X,Y,0)으로 자동으로 Z값을 0으로 맞춘다.
    //moveDirection : 이거는 임의로 정한 백터 3 이름
        private void Update()
        //void : 이 함수가 작업을 다 끝마쳤을 때 나에게 돌려주는 결과값이 아무것도 없다. 그러니까 그냥 안에 적힌 행동만 묵묵히 처리하고 끝나는 함수.
        //update : 화면이 1장 넘어갈 때마다(매 프레임 마다) 업데이트 안의 코드가 딱 1번씩 실행된다.
    {
        transform.Translate(Time.deltaTime * Speed * _moveDirection);
        //컴퓨터 사양에 상관없이 이번 프레임에 캐릭터를 정해진 속도와 방향으로 한 걸음 옮겨라.
        //transform : 이 스크립트가 붙어있는 캐릭터의 위치, 회전, 크기 정보를 담고 있는 컴포넌트
        //Translate : 평행이동하다. 괄호 안에 적힌 수치만큼 캐릭터를 현재 위치에서 슥 밀어서 이동 시킴.
        //Time.deltaTime : 이전 프레임 화면이 그려지고 지금 화면이 그려지기까지 걸린 시간 - 컴퓨터 사양에 상관없이 똑같이 1초에 정해진 거리만큼 이동하도록 함.
        //Speed * moveDirection : 아까 위에서 고정해 둔 속도 숫자(10f) * 키보드로 입력 받은 방향 좌표

    }
    private void OnMove(InputValue value)
     //OnMove : 약속된 함수 이름으로 키보드가 눌러지거나 떼어질 때마다 유니티가 자동으로 이 함수를 찾아 실행한다.
     //플레이어가 누른 키가 OnMove뒤의 () 여기에 저장됨
    {
        _moveDirection = value.Get<Vector2>();

        //들어온 입력 상자 ()에서 상하좌우 2차원 평면 좌표 형태의 데이터만 쏙 빼온다.
        _moveDirection.Normalize();
        //대각선 보정. 이걸 안 해놓으면 대각선으로 달릴 때 더 빨리 달림. 그래서 항상 직선 방향 이동과 대각선 방향 이동 속도를 같게 만든다.
        //
    }

}
