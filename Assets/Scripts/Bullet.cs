using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out Health health)) health.Damage(damage);
        Destroy(gameObject);
    }
}
