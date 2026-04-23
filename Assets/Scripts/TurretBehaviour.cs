using System.Collections.Generic;
using UnityEngine;

public class TurretBehaviour : MonoBehaviour {

    [Header("Referencias")]
    public GameObject balaPrefab;
    public Transform puntoDisparo;

    [Header("Atributos")]
    public float cadencia = 0.5f;
    public int dañoPorTiro = 1;
    public float anguloOffset = 0f; // Ajusta esto (90, -90, 180) si la torreta mira de lado

    private List<Transform> enemigosEnRango = new List<Transform>();
    private float cronometro;

    void Update()
    {
        // Limpiar la lista de enemigos destruidos
        enemigosEnRango.RemoveAll(item => item == null);

        if (enemigosEnRango.Count > 0)
        {
            // Apuntar al primer enemigo que entró
            Transform objetivo = enemigosEnRango[0];

            if (objetivo != null)
            {
                MirarAlObjetivo(objetivo);

                // Lógica de disparo
                cronometro += Time.deltaTime;
                if (cronometro >= cadencia)
                {
                    Disparar();
                    cronometro = 0;
                }
            }
        }
    }

    void MirarAlObjetivo(Transform objetivo)
    {
        // Calculamos la dirección en el plano 2D
        Vector3 direccion = objetivo.position - transform.position;

        // Atan2 nos da el ángulo en radianes, lo pasamos a grados
        float angulo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;

        // Aplicamos la rotación en Z sumando el offset por si el sprite está rotado
        transform.rotation = Quaternion.Euler(0, 0, angulo + anguloOffset);
    }

    void Disparar()
    {
        // Instanciamos la bala con la misma rotación que tiene la torreta actualmente
        GameObject nuevaBala = Instantiate(balaPrefab, puntoDisparo.position, puntoDisparo.rotation);

        Bullet scriptBala = nuevaBala.GetComponent<Bullet>();
        if (scriptBala != null)
        {
            scriptBala.damage = dañoPorTiro;
        }
    }

    // --- DETECCIÓN POR TRIGGER ---
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            enemigosEnRango.Add(other.transform);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            enemigosEnRango.Remove(other.transform);
        }
    }
}

