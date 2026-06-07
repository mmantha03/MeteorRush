using UnityEngine;

public class MeteorScript : MonoBehaviour
{
    public float speed = 0.8f;

    private Vector3 moveDirection;

    void Start()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

        if (playerObject != null)
        {
            moveDirection = (playerObject.transform.position - transform.position).normalized;
        }
        else
        {
            moveDirection = Vector3.down;
        }
    }

    void Update()
    {
        transform.position += moveDirection * speed * Time.deltaTime;

        transform.Rotate(0f, 0f, 40f * Time.deltaTime);

        if (transform.position.y < -10f ||
            transform.position.y > 10f ||
            transform.position.x < -8f ||
            transform.position.x > 8f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.PlayerLose();
            Destroy(gameObject);
        }
    }
}