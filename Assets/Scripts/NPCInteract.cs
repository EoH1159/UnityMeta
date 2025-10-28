using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NPCInteract : MonoBehaviour
{
    public GameObject dialogPrefab;
    public Canvas canvas;
    [TextArea] public string message = "난 밥이야.";

    private GameObject currentDialog;
    private bool isPlayerInRange = false;

    void Start()
    {
        // 자동으로 Canvas 찾기
        if (canvas == null)
            canvas = FindObjectOfType<Canvas>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(KeyCode.E))
        {
            if (currentDialog == null)
            {
                currentDialog = Instantiate(dialogPrefab, canvas.transform);
                currentDialog.SetActive(true);

                Text dialogText = currentDialog.GetComponentInChildren<Text>();
                dialogText.text = message;
                dialogText.color = Color.black;

                FollowNPCBubble follow = currentDialog.GetComponent<FollowNPCBubble>();
                follow.target = transform;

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
