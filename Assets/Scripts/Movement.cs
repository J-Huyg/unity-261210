using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField] private float _speed = 2;
    SpriteRenderer spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            transform.position += Vector3.up * Time.deltaTime * _speed;
        }
        if (Input.GetKey(KeyCode.D))
        {
            FlipSprite();
            transform.position += Vector3.right * Time.deltaTime * _speed;
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.position += Vector3.down * Time.deltaTime * _speed;
        }
        if (Input.GetKey(KeyCode.A))
        {
            FlipSprite();
            transform.position += Vector3.left * Time.deltaTime * _speed;
        }
    }

    void FlipSprite()
    {
        if (Input.GetKey(KeyCode.D))
        {
            spriteRenderer.flipX = true;
        }
        else if (Input.GetKey(KeyCode.A))
        {
            spriteRenderer.flipX = false;
        }
    }
}
