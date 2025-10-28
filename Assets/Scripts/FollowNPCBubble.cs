using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowNPCBubble : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 1.5f, 0);

    private Camera mainCam;
    private RectTransform rectTransform;
    private Canvas canvas;

    // Start is called before the first frame update
    void Start()
    {
        mainCam = Camera.main;
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (target == null || mainCam == null || canvas == null) return;

        Vector3 screenPos = mainCam.WorldToScreenPoint(target.position + offset);
        Vector2 localPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            screenPos,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera,
            out localPos
        );
        rectTransform.localPosition = localPos;
    }
}
