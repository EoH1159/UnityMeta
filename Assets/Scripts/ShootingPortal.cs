using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ShootingPortal : MonoBehaviour
{
    public string targetSceneName = "ShooterScene"; // 이동할 씬 이름

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("포털 진입 → " + targetSceneName);
            SceneManager.LoadScene(targetSceneName);
        }
    }
}
