using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject Player;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void Menu()
    {
        SceneManager.LoadScene("Main Menu");
    }

    public void MakeInvincible()
    {
        CharacterController2D play = Player.GetComponent<CharacterController2D>();
        play.Inventory["Invincibility"] += 1;
        play.Items();
    }

    public void InfiniteJumps()
    {
        CharacterController2D play = Player.GetComponent<CharacterController2D>();
        play.Inventory["Feather Cloak"] += 999;
        play.Items();
    }
}
