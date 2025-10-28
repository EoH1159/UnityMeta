using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StackPortal : MonoBehaviour
{
    [Header("이동할 씬 이름")]
    public string targetSceneName = "StackScene";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("포털 진입 → " + targetSceneName);

            // 점수 초기화 (중복 방지용)
            PlayerPrefs.SetInt("StackScore", 0);
            PlayerPrefs.Save();

            SceneManager.LoadScene(targetSceneName);
        }
    }
}

