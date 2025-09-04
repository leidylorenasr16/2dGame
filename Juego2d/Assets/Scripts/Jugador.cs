using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Jugador : MonoBehaviour
{
    public float fuerzaSalto;
    public GameManager gameManager;
    public int contadorMonedas = 0; // Contador de monedas

    private Rigidbody2D rigidbody2d;
    private Animator animator;
    private int saltos = 2;

    void Start()
    {
        animator = GetComponent<Animator>();
        rigidbody2d = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && saltos > 0)
        {
            animator.SetBool("estaSaltando", true);
            rigidbody2d.AddForce(new Vector2(0, fuerzaSalto));
            saltos--;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Suelo")
        {
            animator.SetBool("estaSaltando", false);
            saltos = 2;
        }

        if (collision.gameObject.tag == "Obstaculo")
        {
            gameManager.gameOver = true;
        }

        if (collision.gameObject.tag == "Meta")
        {
            gameManager.gameOver = true;
            gameManager.menuGameOver.SetActive(true);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == "Moneda")
        {
            contadorMonedas++; 
            Destroy(other.gameObject); 
        }
    }
}
