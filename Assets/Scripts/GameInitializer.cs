using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameInitializer : MonoBehaviour
{
    // Start is called before the first frame update
    void Awake()
    {
        // 게임 시작 시 점수 초기화
        //PlayerPrefs.SetInt("Score", 0);
        PlayerPrefs.SetInt("FlappyScore", 0);    // 플래피 점수

      
        PlayerPrefs.Save(); // (선택) 저장 강제 반영

        Debug.Log("게임 초기화 완료: 점수 = 0");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
