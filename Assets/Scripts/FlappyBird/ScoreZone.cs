using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScoreZone : MonoBehaviour
{
    public Text scoreText; // 실시간 점수 표시용
    private bool hasScored = false; // 중복 방지용

    void Start()
    {
        // 자동으로 ScoreText를 찾는다 (씬 안에서)
        GameObject textObj = GameObject.Find("ScoreText");
        if (textObj != null)
        {
            scoreText = textObj.GetComponent<Text>();
        }
        else
        {
            Debug.LogWarning("ScoreText 오브젝트를 찾지 못했습니다!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasScored) return;  // 이미 점수 올렸으면 무시
        if (!other.CompareTag("Player")) return;

        hasScored = true; // 다시 안 올라가게 잠금

        int score = PlayerPrefs.GetInt("FlappyScore", 0);
        score++;
        PlayerPrefs.SetInt("FlappyScore", score);
        PlayerPrefs.Save();

        if (scoreText != null)
            scoreText.text = $"점수: {score}";

        Debug.Log($"플래피 점수: {score}");
    }
}
