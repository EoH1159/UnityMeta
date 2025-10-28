using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Gamemanager_Shooter : MonoBehaviour
{
    public float checkDelay = 3f; // 시작 후 검사까지의 지연시간
    private float timer = 0f;
    private bool gameStarted = false;  // 적이 한 번이라도 스폰된 이후에만 검사
    private bool gameEnded = false;


    void Update()
    {
        // ShooterScene일 때만 검사
        if (SceneManager.GetActiveScene().name != "ShooterScene")
            return;

        if (gameEnded) return;

        // 일정 시간(3초) 지나기 전엔 검사하지 않음
        timer += Time.deltaTime;
        if (timer < checkDelay) return;

        // EnemySpawner가 적을 생성했는지 확인
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies.Length > 0)
            gameStarted = true;

        // 적이 한 번이라도 생성된 이후 + 지금 0마리면 게임 종료
        if (gameStarted && enemies.Length == 0)
        {
            EndGame();
        }
    }

    void EndGame()
    {
        if (gameEnded) return;
        gameEnded = true;
        StartCoroutine(SaveAndReturn());

    }
    IEnumerator SaveAndReturn()
    {
        // 현재 점수 불러오기
        int lastScore = PlayerPrefs.GetInt("Score", 0);

        // 저장
        PlayerPrefs.SetInt("LastScore_Shooter", lastScore);
        PlayerPrefs.Save();
        Debug.Log($"[SAVE] LastScore_Shooter = {lastScore}");

        // 1프레임(또는 약간의 시간) 기다린 후 씬 전환
        yield return new WaitForEndOfFrame();

        SceneManager.LoadScene("MainScene");
    }
}
