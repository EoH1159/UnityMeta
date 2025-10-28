using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 1.5f;     // 이동 속도
    private Transform player;        // 플레이어 추적용
    private SpriteRenderer sr;
    private bool gameOver = false; // 중복 실행 방지

    // Start is called before the first frame update
    void Start()
    {
        // Player 태그 오브젝트 탐색
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        sr = GetComponent<SpriteRenderer>();

        // 생성 시에는 일단 보이지 않게
        sr.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver) return; // 게임오버 중엔 멈춤
        if (player == null) return;

        // 플레이어 방향으로 이동
        Vector2 direction = (player.position - transform.position).normalized;
        transform.Translate(direction * moveSpeed * Time.deltaTime);

        // 맵 안에 들어왔는지 감지
        if (!sr.enabled && IsInsideMap())
        {
            sr.enabled = true; // 맵 안에 들어오면 보이게
        }
    }

    bool IsInsideMap()
    {
        // ShootingGround의 범위 기준
        GameObject ground = GameObject.Find("ShootingGround");
        if (ground == null) return false;

        Vector3 gPos = ground.transform.position;
        Vector3 gScale = ground.transform.localScale;

        return transform.position.x > gPos.x - gScale.x / 2 &&
               transform.position.x < gPos.x + gScale.x / 2 &&
               transform.position.y > gPos.y - gScale.y / 2 &&
               transform.position.y < gPos.y + gScale.y / 2;
    }

    // 총알에 맞으면 파괴 (Bullet.cs에서도 처리 가능하지만 이중 안전장치)
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            // 점수 증가
            int score = PlayerPrefs.GetInt("Score", 0);
            PlayerPrefs.SetInt("Score", score + 1);
            PlayerPrefs.Save(); //  바로 저장 반영

            Debug.Log("현재 점수: " + PlayerPrefs.GetInt("Score"));

            Destroy(gameObject);
        }
        else if (other.CompareTag("Player") && !gameOver)
        {
            // 점수 저장 순서 먼저
            int lastScore = PlayerPrefs.GetInt("Score", 0);
            PlayerPrefs.SetInt("LastScore", lastScore);
            PlayerPrefs.Save();

            // 점수 초기화는 나중에 (씬 전환 이후)
            SceneManager.LoadScene("MainScene");

            gameOver = true;
            StartCoroutine(GameOverSequence(other.gameObject));
        }
    }

    IEnumerator GameOverSequence(GameObject player)
    {
        Debug.Log("플레이어 피격 → 게임오버 연출 중...");

        // 플레이어 깜빡임
        SpriteRenderer playerSr = player.GetComponent<SpriteRenderer>();
        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();
        if (rb) rb.velocity = Vector2.zero; // 움직임 정지

        float blinkTime = 1f;
        float elapsed = 0f;

        while (elapsed < blinkTime)
        {
            playerSr.enabled = !playerSr.enabled;
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }

        playerSr.enabled = true;

        // 잠시 후 메인 신 복귀
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene("MainScene");
    }
}
