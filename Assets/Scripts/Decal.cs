using UnityEngine;

// A mark on the ground, like a blood splat: picks one of its sprites, then fades away and disappears.
public class Decal : MonoBehaviour
{
    public Sprite[] sprites;
    public float life = 30f;
    public float fadeSeconds = 5f;

    SpriteRenderer sprite;
    float born;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        sprite.sprite = sprites[Random.Range(0, sprites.Length)];
        born = Time.time;
    }

    void Update()
    {
        float left = life - (Time.time - born);
        if (left <= 0) Destroy(gameObject);
        else if (left < fadeSeconds) sprite.color = new Color(1, 1, 1, left / fadeSeconds);
    }
}
