using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipePrefab;     // Pipe 프리팹
    public float spawnInterval = 1.5f; // 생성 주기
    public float heightRange = 2f;    // 랜덤 위치 범위
    public float gapSize = 2f;        // 위아래 파이프 간격

    void Start()
    {
        InvokeRepeating(nameof(SpawnPipeSet), 0f, spawnInterval);
    }

    void SpawnPipeSet()
    {
        // 세트 중심 높이 랜덤
        float centerY = Random.Range(-heightRange, heightRange);

        // 프리팹 생성
        GameObject newPipe = Instantiate(pipePrefab, transform.position, Quaternion.identity);

        // 파이프 자식들 찾기
        Transform top = newPipe.transform.Find("TopPipe");
        Transform bottom = newPipe.transform.Find("BottomPipe");
        Transform scoreZone = newPipe.transform.Find("ScoreZone");

        if (top != null && bottom != null && scoreZone != null)
        {
            // 위 파이프
            top.localPosition = new Vector3(0, gapSize / 2f, 0);
            // 아래 파이프
            bottom.localPosition = new Vector3(0, -gapSize / 2f, 0);
            // 중앙 점수 구간
            scoreZone.localPosition = Vector3.zero;

            // 세트 전체 위치 조정 (중심 높이 적용)
            newPipe.transform.position = new Vector3(transform.position.x, centerY, 0);
        }
        else
        {
            Debug.LogWarning("PipePrefab 구조에 TopPipe / BottomPipe / ScoreZone 중 일부가 없음!");
        }
    }
}
