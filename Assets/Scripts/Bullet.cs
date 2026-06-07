using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 8f;
    public float destroyY = 10f;

    void Update()
    {
        transform.position += Vector3.up * speed * Time.deltaTime;

        if (transform.position.y > destroyY)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            GameManager.instance.EnemyDestroyed();

            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}