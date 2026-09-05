using System.Runtime.CompilerServices;
using UnityEngine;

public class FarmerLevel :MonoBehaviour
{
    private int _currentExp;
    private int _level = 1;
    private int _maxExp = 50;
    [SerializeField] private GameObject levelUpPanel;

    public void AddExp(int exp)
    {
        _currentExp += exp;
        while (_currentExp >= _maxExp)
            // (<->) if : if는 조건을 검사하고 딱 1번만 실행한 뒤에 끝냄.
            //while은 조건이 참인 동안 내용을 계속 반복 실행함.

        {
            _currentExp -= _maxExp;
            _level++;
            //레벨을 1증가시킨다.
            _maxExp = _level * 50;
            //레벨이 오를 때마다 다음 목표 경험치가 오른다.

            TimeController.PauseGame();

           
            levelUpPanel.SetActive(true);


        }

         Debug.Log("레벨" + _level + "경험치" + _currentExp);

        
    
    
    
    }
    public void LevelUp(int index)
    {
        levelUpPanel.SetActive(false);
        TimeController.ResumeGame();
    }



}
