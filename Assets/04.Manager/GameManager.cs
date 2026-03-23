using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject gameClearText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private int totalCoin = 0;

    private bool isGameOver;
    private bool isGameClear;

    private void Start()
    {
        UpdateScoreText();
    }
    private void Update()
    {
        if (isGameOver || isGameClear)
        {
            Reset();
        }
    }
    //¸®¼Â
    public void Reset()
    {

        if (Input.GetKeyUp(KeyCode.R))
        {
            SceneManager.LoadScene("SampleScene");
        }

    }
    public void EndGame()
    {
        if (isGameOver || isGameClear) return; //Áßº¹ ¹æÁö
        SceneManager.LoadScene("GameOver");

    }
    //Game Over½Ã GameClearText°¡Á®¿È
    public void GameClear()
    {
        if (isGameClear || isGameOver) return;
        isGameClear = true;
        StartCoroutine(GameClearTextCo());

    }
    IEnumerator GameClearTextCo()
    {
        if (!gameClearText.TryGetComponent(out TextMeshProUGUI text))
        {
            yield break;
        }
        gameClearText.SetActive(true);
    }
    // coin È¹µæ½Ã totalCoin Ãß°¡
    public void IncreaseScore(int amount)
    {
        totalCoin += amount;
        UpdateScoreText();
    }
    public void UpdateScoreText()
    {
        scoreText.text = "Coin : " + totalCoin;
    }
}
