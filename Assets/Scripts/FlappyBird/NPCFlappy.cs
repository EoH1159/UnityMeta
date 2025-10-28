using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NPCFlappy : MonoBehaviour
{
    public GameObject dialogPrefab;
    public Canvas canvas;
    private GameObject currentDialog;
    private bool isPlayerInRange = false;


    // Update is called once per frame
    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (currentDialog == null)
            {
                currentDialog = Instantiate(dialogPrefab, canvas.transform);
                Text dialogText = currentDialog.GetComponentInChildren<Text>();

                int lastScoreF = PlayerPrefs.GetInt("LastScore_Flappy", 0);
                if (lastScoreF == 0)
                    dialogText.text = "플래피 버드 미니게임이야.";
                else if (lastScoreF < 5)
                    dialogText.text = $"지난번엔 {lastScoreF}점이었지.";
                else
                    dialogText.text = $"{lastScoreF}점이야.";
                //  대사 출력 후 바로 리셋 (1회용)
                PlayerPrefs.SetInt("LastScore_Flappy", 0);
                PlayerPrefs.Save();

                currentDialog.GetComponent<FollowNPCBubble>().target = transform;
                Destroy(currentDialog, 3f);
            }
            else
            {
                Destroy(currentDialog);
            }
        }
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
