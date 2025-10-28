using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;      // 따라갈 대상 (Player)
    public float smoothSpeed = 5f; // 따라가는 속도

    void LateUpdate()
    {
        if (target == null) return;

        // 카메라의 목표 위치 설정
        Vector3 targetPosition = target.position;
        targetPosition.z = -10f; // 카메라는 항상 z축 뒤쪽

        // 부드럽게 따라가기
        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );
    }
}
