using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlappyPlayer : MonoBehaviour
{
    public float jumpForce = 5f;
    private Rigidbody2D rb;
    private bool isAlive = true;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 1.5f;
    }

    // Update is called once per frame
    void Update()
    {
        if (isAlive && Input.GetKeyDown(KeyCode.Space))
        {
            rb.velocity = Vector2.up * jumpForce;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isAlive) return;
        isAlive = false;
        int lastScoreF = PlayerPrefs.GetInt("FlappyScore", 0);
        PlayerPrefs.SetInt("LastScore_Flappy", lastScoreF); // 플래피용
        PlayerPrefs.SetInt("FlappyScore", 0);
        // 점수 저장 후 메인 씬으로 복귀
        PlayerPrefs.Save();
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainScene");
    }
}
