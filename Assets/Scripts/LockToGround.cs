using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LockToGround : MonoBehaviour
{
   
    private Canvas canvas;

    void Awake()
    {
        canvas = GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay; // 항상 Overlay로
        canvas.sortingOrder = 0; // 필요 시 UI 순서 조정
    }

    void LateUpdate()
    {
        // 혹시라도 캔버스 위치가 바뀌면 다시 (0,0,0)에 고정
        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;
    }
}
