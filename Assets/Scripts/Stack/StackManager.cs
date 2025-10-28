using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StackManager : MonoBehaviour
{
    private const float BoundSize = 3.5f;
    private const float MovingBoundsSize = 3f;
    private const float StackMovingSpeed = 5.0f;
    private const float BlockMovingSpeed = 3.5f;
    private const float ErrorMargin = 0.1f;

    public GameObject originBlock = null;
    public Transform lastBlock; // 카메라가 이걸 따라감

    private Vector3 prevBlockPosition;
    private Vector3 desiredPosition;
    private Vector2 stackBounds = new Vector2(BoundSize, BoundSize);

    private bool isGameOver = false;
    private bool isMovingX = true;
    private int stackCount = -1;
    private float blockTransition = 0f;
    private float secondaryPosition = 0f;

    private Color prevColor;
    private Color nextColor;

    void Start()
    {
        prevColor = GetRandomColor();
        nextColor = GetRandomColor();
        prevBlockPosition = Vector3.zero;
        SpawnBlock();
    }

    void Update()
    {
        if (isGameOver) return;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (!PlaceBlock())
            {
                isGameOver = true;
                Debug.Log($"Game Over! Final Score: {stackCount}");
                GameOver();
                return;
            }
            else
                StartCoroutine(SpawnNextBlock());

        }

        MoveBlock();

        // StackManager 자체는 살짝 위로 올라가 시야 이동
        //transform.position = Vector3.Lerp(transform.position, desiredPosition, StackMovingSpeed * Time.deltaTime);
    }

    // 블록 생성
    void SpawnBlock()
    {
        if (lastBlock != null)
            prevBlockPosition = lastBlock.localPosition;

        GameObject newBlock = Instantiate(originBlock);
        newBlock.transform.parent = this.transform;

        // 블록 생성 위치 = 이전 블록보다 위로 한 칸
        newBlock.transform.localPosition = prevBlockPosition + Vector3.up;
        newBlock.transform.localRotation = Quaternion.identity;
        newBlock.transform.localScale = new Vector3(stackBounds.x, 1, stackBounds.y);
        newBlock.transform.localPosition =
    prevBlockPosition + Vector3.up + new Vector3(0, 0, stackCount * 0.001f);

        // 색상 랜덤
        ColorChange(newBlock);

        // 카메라가 마지막 블록을 인식할 수 있도록 갱신
        lastBlock = newBlock.transform;

        stackCount++;
        desiredPosition = Vector3.up * stackCount;

        isMovingX = !isMovingX;
        blockTransition = 0f;
    }

    // 블록 움직임
    void MoveBlock()
    {
        blockTransition += Time.deltaTime * BlockMovingSpeed;
        float move = Mathf.PingPong(blockTransition, BoundSize) - BoundSize / 2;

        if (isMovingX)
            lastBlock.localPosition = new Vector3(move * MovingBoundsSize, stackCount, secondaryPosition);
        else
            lastBlock.localPosition = new Vector3(secondaryPosition, stackCount, -move * MovingBoundsSize);
    }

    // 블록 놓기
    bool PlaceBlock()
    {
        Vector3 pos = lastBlock.localPosition;
        Vector3 prev = prevBlockPosition;

        if (isMovingX)
        {
            float deltaX = prev.x - pos.x;
            float abs = Mathf.Abs(deltaX);

            if (abs > ErrorMargin)
            {
                stackBounds.x -= abs;
                if (stackBounds.x <= 0) return false;

                float middle = (prev.x + pos.x) / 2f;
                lastBlock.localScale = new Vector3(stackBounds.x, 1, stackBounds.y);
                lastBlock.localPosition = new Vector3(middle, pos.y, pos.z);

                CreateRubble(
                    new Vector3(
                        pos.x + (deltaX > 0 ? stackBounds.x / 2 + abs / 2 : -stackBounds.x / 2 - abs / 2),
                        pos.y,
                        pos.z
                    ),
                    new Vector3(abs, 1, stackBounds.y)
                );
            }
        }
        else
        {
            float deltaZ = prev.z - pos.z;
            float abs = Mathf.Abs(deltaZ);

            if (abs > ErrorMargin)
            {
                stackBounds.y -= abs;
                if (stackBounds.y <= 0) return false;

                float middle = (prev.z + pos.z) / 2f;
                lastBlock.localScale = new Vector3(stackBounds.x, 1, stackBounds.y);
                lastBlock.localPosition = new Vector3(pos.x, pos.y, middle);

                CreateRubble(
                    new Vector3(
                        pos.x,
                        pos.y,
                        pos.z + (deltaZ > 0 ? stackBounds.y / 2 + abs / 2 : -stackBounds.y / 2 - abs / 2)
                    ),
                    new Vector3(stackBounds.x, 1, abs)
                );
            }
        }

        secondaryPosition = isMovingX ? lastBlock.localPosition.x : lastBlock.localPosition.z;
        prevBlockPosition = lastBlock.localPosition;
        return true;
    }

    // 떨어진 조각 생성 후 자동 삭제
    void CreateRubble(Vector3 pos, Vector3 scale)
    {
        GameObject rubble = Instantiate(lastBlock.gameObject);
        rubble.transform.parent = null; // 부모 해제 → StackManager에 영향 안 받음
        rubble.transform.position = pos;
        rubble.transform.localScale = scale;
        rubble.transform.localRotation = Quaternion.identity;

        Rigidbody rb = rubble.AddComponent<Rigidbody>();
        rb.mass = 1;
        rb.useGravity = true;

        // 충돌 방지용: Ground와 겹치지 않게 약간 아래로 생성
        rubble.transform.position += Vector3.down * 0.1f;

        // 충돌 무시 (다른 블록들과 겹쳐도 튀지 않게)
        Collider col = rubble.GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }

        // 빠르게 떨어지는 효과 (물리 속도 조정)
        rb.velocity = Vector3.down * 10f;

        // 1.5초 뒤 삭제
        Destroy(rubble, 1.5f);
    }

    // 색상 변화
    void ColorChange(GameObject go)
    {
        float t = ((stackCount % 10) / 10f);
        Color applyColor = Color.Lerp(prevColor, nextColor, t);

        Renderer rn = go.GetComponent<Renderer>();
        rn.material.color = applyColor;

        // 다음 색으로 완전히 넘어갈 때 새로 생성
        if (t >= 0.99f)
        {
            prevColor = nextColor;
            nextColor = GetRandomColor();
        }
    }

    Color GetRandomColor()
    {
        return new Color(Random.Range(0.4f, 1f), Random.Range(0.4f, 1f), Random.Range(0.4f, 1f));
    }

    IEnumerator SpawnNextBlock()
    {
        yield return new WaitForEndOfFrame(); // 한 프레임 기다린 후 생성
        SpawnBlock();
    }

    void GameOver()
    {
        Debug.Log($"Game Over! Final Score: {stackCount}");

        // 점수 저장 (MainScene에서 NPC가 읽을 수 있도록)
        PlayerPrefs.SetInt("LastScore_Stack", stackCount);
        PlayerPrefs.Save();

        // 2초 후 메인 신으로 복귀
        Invoke(nameof(ReturnToMainScene), 2f);
    }

    void ReturnToMainScene()
    {
        SceneManager.LoadScene("MainScene");
    }
}
