using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FlappyGameManager : MonoBehaviour
{
    public Text scoreText;
    private int score;


    // Update is called once per frame
    void Update()
    {
        score = PlayerPrefs.GetInt("FlappyScore", 0);
        scoreText.text = $"Á¡¼ö: {score}";
    }

    public void EndGame()
    {
        PlayerPrefs.SetInt("LastScore", score);
        PlayerPrefs.SetInt("FlappyScore", 0);
        PlayerPrefs.Save();
        SceneManager.LoadScene("MainScene");
    }
}
