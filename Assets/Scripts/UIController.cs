using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIController : MonoBehaviour
{
    public TextMeshProUGUI scoreText;

    public TetrisManager tetrisManager;

    public GameObject endGamePanel;

    public void UIUpdateScore()
    {
        scoreText.text = $"Score: {tetrisManager.score}";
    }
    public void UpdateGameOver()
    {
        // when the game over event is broadcast
        // the end game panel will show when the game is over
        // it will hide when the game resets
        endGamePanel.SetActive(tetrisManager.gameOver);
    }
    public void Restart()
    {
        // setting the game over to false resets the game
        tetrisManager.SetGameOver(false);
    }

}
