using System;
using System.Collections;
using System.Collections.Generic;
//using System.Threading;
//using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LogicScript : MonoBehaviour
{

    public int playerScore;
    public int highScore;
    public Text scoreText;
    public Text highScoreText;
    public GameObject gameOverScreen;
    //private int firstStartDelaySec = 0;
    public AudioSource soundOnScore;
    private const String HIGH_SCORE_KEY = "flappyBirdHighScore";

    [ContextMenu("Increase Score")]
    public void addScore(int scoreToAdd){
        
        playerScore += scoreToAdd;
        scoreText.text = playerScore.ToString();
        if (playerScore > highScore) {
            highScoreText.text = "High score: " + playerScore.ToString();
            highScoreText.color = Color.green;
            PlayerPrefs.SetInt(HIGH_SCORE_KEY,playerScore);
        }
        soundOnScore.Play();
        //Debug.Log("scored");

    }

    public void restartGame() {

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

    }

    public void returnToMain() {

        SceneManager.LoadScene("TitleScene");

    }    

    public void gameOver()
    {
        gameOverScreen.SetActive(true);
    }

    /*private void delayStart()
    {
        firstStartDelaySec = 1;
        Thread.Sleep(firstStartDelaySec * 1000);
    }*/

    void Start ()
    {
        highScore = PlayerPrefs.GetInt(HIGH_SCORE_KEY);
        highScoreText.text = "High score: " + highScore.ToString();
    }

}
