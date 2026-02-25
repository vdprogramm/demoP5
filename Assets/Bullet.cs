using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;

    void Update()
    {
        transform.Translate(Vector2.up * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Debug.Log("Hit Enemy");
            Destroy(other.gameObject); // Xóa enemy
            Destroy(gameObject);       // Xóa bullet
        }
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}