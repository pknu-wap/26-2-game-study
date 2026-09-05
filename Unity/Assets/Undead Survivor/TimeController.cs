using UnityEngine;

public class TimeController
    //MonoBehaviour 가 아님.
    //MonoBehaviour 이 붙은 스크립트는 유니티의 오브젝트에 부품으로 직접 붙여서 써야하는 스크립트. - 유니티 함수 사용 가능
    //MonoBehaviour 가 없는 일반 c# 클래스 - 코드 자체 만으로 시스템 전체 제어 가능.

{
    public static void PauseGame()
        //static : 오브젝트를 찾거나 만들지 않고도 어디서든 즉시 호출할 수 있음.
    { 
        Time.timeScale = 0f;

        //유니티의 흐름 속도를 0배속 정지 상태로 만듦.
      

    }

    public static void ResumeGame()
    { Time.timeScale = 1f; }
    //다시 정배속

}
