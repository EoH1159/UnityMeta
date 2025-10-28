using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NPCShooter : MonoBehaviour
{
    public GameObject dialogPrefab; // 말풍선 프리팹
    public Canvas canvas;           // 씬의 UI(Canvas)
    private GameObject currentDialog;
    private bool isPlayerInRange = false;


    // Update is called once per frame
    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (currentDialog == null)
            {
                // 말풍선 생성
                currentDialog = Instantiate(dialogPrefab, canvas.transform);

                // 텍스트 찾기
                Text dialogText = currentDialog.GetComponentInChildren<Text>();

                // 점수 불러오기
                int lastScore = PlayerPrefs.GetInt("LastScore_Shooter", 0);

                // 점수에 따른 대사
                if (lastScore == 0)
                    dialogText.text = "여기는 슈팅게임이야.";
                else
                    dialogText.text = $"{lastScore}점이네. ";
                StartCoroutine(ResetAfterDelay());
                // NPC 머리 위 위치 지정
                currentDialog.GetComponent<FollowNPCBubble>().target = transform;

                // 3초 후 사라지기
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
    private IEnumerator ResetAfterDelay()
    {
        yield return null; // 한 프레임 기다림
        PlayerPrefs.SetInt("LastScore_Shooter", 0);
        PlayerPrefs.Save();
        Debug.Log("[NPCShooter] 점수 리셋 완료!");
    }
}
