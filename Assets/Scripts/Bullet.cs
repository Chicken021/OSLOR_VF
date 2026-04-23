using UnityEngine;

public class Bullet : MonoBehaviour {
    [Header("Ajustes de Movimiento")]
    public float speed = 15f; 
    public float lifeTime = 3f;

    [HideInInspector]
    public int damage; 

    void Start()
    {

        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime, Space.Self);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Enemy"))
        {
            
            EnemyBehaviour enemy = other.GetComponent<EnemyBehaviour>();

            if (enemy != null)
            {
                
                for (int i = 0; i < damage; i++)
                {
                    enemy.TakeDamage();
                }
            }

            // Destruimos la bala al impactar
            Destroy(gameObject);
        }
    }

}
