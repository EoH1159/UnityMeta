using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShooterPlayer : MonoBehaviour
{
    public float moveSpeed = 5f;
    public GameObject bulletPrefab;
    public Transform firePoint;

    private Vector2 moveInput;


    // Update is called once per frame
    void Update()
    {
        // 이동 입력 받기
        float moveX = Input.GetAxisRaw("Horizontal"); // A, D or ← →
        float moveY = Input.GetAxisRaw("Vertical");   // W, S or ↑ ↓
        moveInput = new Vector2(moveX, moveY).normalized;

        //  이동 적용
        transform.Translate(moveInput * moveSpeed * Time.deltaTime);

        // 3 이동 방향 기준으로 회전 (마지막 이동 방향 유지)
        if (moveInput != Vector2.zero)
        {
            float angle = Mathf.Atan2(moveInput.y, moveInput.x) * Mathf.Rad2Deg;
            firePoint.rotation = Quaternion.Euler(0, 0, angle - 90f);
        }

        // 발사 (Space 키)
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        if (bulletPrefab == null) return;
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
}
