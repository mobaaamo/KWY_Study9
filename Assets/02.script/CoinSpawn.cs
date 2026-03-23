using System.Collections.Generic;
using UnityEngine;

public class CoinSpawn : MonoBehaviour
{
    [Header("코인 설정")]
    [SerializeField] private Coin coinPrefab;        // 코인 프리팹
    [SerializeField] private GameManager gameManager; // 게임 매니저 연결
    [SerializeField] private Transform[] spawnPoints; // 원하는 위치들
    [SerializeField] private int maxCoin = 5;         // 최대 코인 개수

    private List<Coin> activeCoins = new List<Coin>();

    private void Start()
    {
        // 풀 생성
        Managers.Pool.CreatPool(coinPrefab, maxCoin);

        // 시작 시 바로 생성
        SpawnCoinsAtFixedPoints();
    }

    private void SpawnCoinsAtFixedPoints()
    {
        // 위치 개수와 최대 코인 개수 중 작은 값까지만 생성
        int spawnCount = Mathf.Min(spawnPoints.Length, maxCoin);

        for (int i = 0; i < spawnCount; i++)
        {
            Transform point = spawnPoints[i];
            Coin coin = Managers.Pool.GetFromPool(coinPrefab);

            if (coin != null)
            {
                coin.transform.position = point.position;
                coin.Init(gameManager); // GameManager 연결
                coin.gameObject.SetActive(true);
                activeCoins.Add(coin);
            }
        }
    }

}
