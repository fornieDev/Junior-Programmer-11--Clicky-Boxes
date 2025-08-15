using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DifficultyButton : MonoBehaviour
{
    //Variables
    private Button button;
    private GameManager gameManager;
    public int difficulty;

    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
        button = GetComponent<Button>();
        button.onClick.AddListener(setDifficulty);
        Debug.Log("Listener added");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void setDifficulty() 
    {
        Debug.Log(gameObject.name + " was clicked");
        gameManager.startGame(difficulty);
    }
}
