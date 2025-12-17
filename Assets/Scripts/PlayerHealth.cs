using UnityEngine;
using System.Collections;
using System.Collections.Generic; // Necesario para List<Image>
using UnityEngine.UI; // Necesario para la clase Image

public class PlayerHealth : MonoBehaviour
{
    [Header("Vidas")]
    public int maxLives = 3;
    public int currentLives;

    public GameObject loseTextObject;
    [Header("Invencibilidad")]
    public float invincibleTime = 1f;
    private bool isInvincible = false;

    // --- SECCIÓN DE UI DE VIDA ---
    [Header("UI Hearts")]
    
    public List<Image> hearts;
    

    void Start()
    {
        currentLives = maxLives;
        loseTextObject.SetActive(false);
        // Asegura que la UI se muestre correctamente al inicio (3 corazones)
        UpdateHealthUI(); 
    }

    public void TakeDamage(int damage)
    {
        if (isInvincible) return;

        currentLives -= damage;
        Debug.Log("Vidas restantes: " + currentLives);
        
        // ACTUALIZA LA INTERFAZ GRÁFICA INMEDIATAMENTE
        UpdateHealthUI();

        if (currentLives <= 0)
        {
            Die();
            loseTextObject.SetActive(true);
        }
        else
        {
            // INICIA EL PERÍODO DE INVENCIBILIDAD
            StartCoroutine(Invincibility());
        }
    }

    // Método para actualizar la visualización de los corazones
    void UpdateHealthUI()
    {
        // Itera sobre las imágenes de corazón
        for (int i = 0; i < hearts.Count; i++)
        {
            // Si el índice del corazón (i) es menor que las vidas actuales, se activa.
            if (i < currentLives)
            {
                hearts[i].enabled = true; // Muestra el corazón
            }
            else
            {
                hearts[i].enabled = false; // Oculta el corazón
            }
        }
    }

    IEnumerator Invincibility()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibleTime);
        isInvincible = false;
    }

    void Die()
    {
        Debug.Log("PLAYER MUERTO");
        gameObject.SetActive(false);
    }
}