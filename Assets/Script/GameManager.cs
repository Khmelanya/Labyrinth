using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private BallController _ballController;
    [SerializeField] private Life _life;
    [SerializeField] private LabyrinthManagement _labyrinthManagement;
    [SerializeField] private LifeBonus _lifeBonus;
    [SerializeField] private ObstacleBomb _obstacleBomb;

    private void Start()
    {
        StartGame();
    }
    private void Update()
    {
        if (Input.GetKeyUp(KeyCode.F))
        {
            StartGame();
        }  
    }
    private void StartGame()
   {
        _labyrinthManagement.ResetLabyrinth();
        _life.ResetLife();
        _lifeBonus.gameObject.SetActive(true);
        _ballController.ResetBall();
        _obstacleBomb.gameObject.SetActive(true);
    }
}
