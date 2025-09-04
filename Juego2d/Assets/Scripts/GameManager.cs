using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject menuPrincipal;
    public GameObject menuGameOver;
    public GameObject menuYouWin;

    public bool gameOver = false;
    public bool theEnd = false;
    public bool start = false;
    public Renderer fondo;

    // Update is called once per frame
    void Update()
    {
        // Esperar a que el jugador presione "X" para iniciar el juego.
        if (!start)
        {
            if (Input.GetKeyDown(KeyCode.X))
            {
                start = true;
            }
        }

        // Mostrar el menú de Game Over y reiniciar el juego si se presiona "X".
        if (start && gameOver)
        {
            menuGameOver.SetActive(true);
            if (Input.GetKeyDown(KeyCode.X))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }

        if (start && !gameOver)
        {
            menuPrincipal.SetActive(false);

            fondo.material.mainTextureOffset += new Vector2(0.02f, 0) * Time.deltaTime;
        }
    }
}