using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StackCameraFollow : MonoBehaviour
{
    public StackManager stackManager;  // StackManager 연결
    public float offsetY = 6f;
    public float smoothSpeed = 3f;

    void LateUpdate()
    {
        if (stackManager == null || stackManager.lastBlock == null) return;

        // 카메라는 StackManager가 아니라 "마지막 블록"을 따라간다
        Vector3 targetPos = stackManager.lastBlock.position;
        Vector3 desiredPos = new Vector3(
            transform.position.x,
            targetPos.y + offsetY,
            transform.position.z
        );

        transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);
    }
}
