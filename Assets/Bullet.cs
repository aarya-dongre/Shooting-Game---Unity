using UnityEngine;

public class Bullet : MonoBehaviour
{
    void Start()
    {
        Destroy(gameObject, 3f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Target"))
        {
            Destroy(other.gameObject);
            Destroy(gameObject);
            GameObject.Find("GameManager").GetComponent<GameManager>().AddScore();
        }
    }
    
}