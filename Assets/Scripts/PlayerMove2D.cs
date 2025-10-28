using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove2D : MonoBehaviour
{
    public float moveSpeed = 5f;    // 이동 속도
    private Rigidbody2D rb;
    private Vector2 moveInput;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        // 입력 받기 (Input Manager의 기본 Horizontal/Vertical 사용)
        float moveX = Input.GetAxisRaw("Horizontal"); // A, D or ← →
        float moveY = Input.GetAxisRaw("Vertical");   // W, S or ↑ ↓

        moveInput = new Vector2(moveX, moveY).normalized;
    }

    void FixedUpdate()
    {
        // 물리 이동
        rb.velocity = moveInput * moveSpeed;

        // --- 경계 제한 ---
        // Ground 오브젝트의 크기 가져오기
        GameObject ground = GameObject.Find("Ground");
        if (ground != null)
        {
            // Ground의 중심과 크기 계산
            Vector3 groundPos = ground.transform.position;
            Vector3 groundScale = ground.transform.localScale;

            // 플레이어 반지름(충돌기준 약간 보정)
            float offset = 0.5f;

            // 제한 범위 계산
            float minX = groundPos.x - groundScale.x / 2 + offset;
            float maxX = groundPos.x + groundScale.x / 2 - offset;
            float minY = groundPos.y - groundScale.y / 2 + offset;
            float maxY = groundPos.y + groundScale.y / 2 - offset;

            // 플레이어 좌표를 제한
            Vector2 clampedPos = new Vector2(
                Mathf.Clamp(rb.position.x, minX, maxX),
                Mathf.Clamp(rb.position.y, minY, maxY)
            );

            rb.position = clampedPos;
        }
    }
}
