using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuMamager : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene(2);
    }
}
