using UnityEngine;

// A speck that flies out, slows to a stop and fades: bullet sparks, blood bits, spent casings.
public class Debris : MonoBehaviour
{
    SpriteRenderer look;
    Color color;
    Vector2 velocity;
    float spin, drag, life, age;

    public static void Spawn(Sprite sprite, Material material, int order, Vector2 at, Vector2 velocity, Color color,
        Vector2 size, float life, float drag = 8f, float spin = 0f)
    {
        var debris = new GameObject("Debris").AddComponent<Debris>();
        debris.transform.SetPositionAndRotation(at, Quaternion.Euler(0, 0, Random.Range(0f, 360f)));
        debris.transform.localScale = size;
        debris.look = debris.gameObject.AddComponent<SpriteRenderer>();
        debris.look.sprite = sprite;
        debris.look.sharedMaterial = material;
        debris.look.sortingOrder = order;
        debris.look.color = color;
        debris.color = color;
        debris.velocity = velocity;
        debris.life = life;
        debris.drag = drag;
        debris.spin = spin;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        age += dt;
        transform.position += (Vector3)(velocity * dt);
        transform.Rotate(0, 0, spin * velocity.magnitude * dt);
        velocity *= Mathf.Exp(-drag * dt);
        look.color = new Color(color.r, color.g, color.b, color.a * Mathf.Clamp01((life - age) / 0.3f)); // fade out at the end
        if (age >= life) Destroy(gameObject);
    }
}
