using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NPCStack : MonoBehaviour
{
    [Header("대사 출력용 프리팹")]
    public GameObject dialogPrefab;

    [Header("UI 캔버스")]
    public Canvas canvas;

    private GameObject currentDialog;
    private bool isPlayerInRange = false;

    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (currentDialog == null)
            {
                ShowDialog();
            }
            else
            {
                Destroy(currentDialog);
            }
        }
    }

    void ShowDialog()
    {
        currentDialog = Instantiate(dialogPrefab, canvas.transform);
        Text dialogText = currentDialog.GetComponentInChildren<Text>();

        int lastScore = PlayerPrefs.GetInt("LastScore_Stack", 0);

        if (lastScore == 0)
            dialogText.text = "스택 미니게임 한 번 해볼래?";
        else if (lastScore < 5)
            dialogText.text = $"지난번엔 {lastScore}층까지 쌓았지. ";
        else
            dialogText.text = $"무려 {lastScore}층이야.";

        // NPC 위에 말풍선 띄우기
        FollowNPCBubble bubble = currentDialog.GetComponent<FollowNPCBubble>();
        if (bubble != null)
            bubble.target = transform;

        Destroy(currentDialog, 3f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            isPlayerInRange = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;
            if (currentDialog != null)
                Destroy(currentDialog);
        }
    }
}
