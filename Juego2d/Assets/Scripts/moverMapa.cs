using UnityEngine;

public class MoverMapa : MonoBehaviour
{
    public Vector2 direccion = new Vector2(-1f, 0f); // Dirección de movimiento (hacia la izquierda)
    public float velocidad = 5f; // Velocidad de movimiento del mapa.

    private GameManager gameManager;

    void Start()
    {
        // Buscar el objeto GameManager y obtener el componente.
        gameManager = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        // Mover el mapa solo si el juego ha empezado y no ha terminado.
        if (gameManager.start && !gameManager.gameOver)
        {
            // Crear un vector de movimiento basado en la dirección.
            Vector3 movimiento = new Vector3(direccion.x, direccion.y, 0f);

            // Mover el objeto Mapa.
            transform.position += movimiento * velocidad * Time.deltaTime;
        }
    }
}