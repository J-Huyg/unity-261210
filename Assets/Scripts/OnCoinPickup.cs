using UnityEngine;

public class OnCoinPickup : MonoBehaviour
{
    private CircleCollider2D cc;
    private Rigidbody2D rb;
    private Counter counter;

    void Start()
    {
        cc = gameObject.GetComponent<CircleCollider2D>();
        rb = gameObject.GetComponent<Rigidbody2D>();
        counter = FindFirstObjectByType<Counter>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Player collided with coin");
        counter.Plus(1);
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        Debug.Log("Coin destroyed");
    }
}
