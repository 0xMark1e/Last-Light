using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage = 1;
    public Sound sound; // set by the gun that fired it

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.isTrigger || other.GetComponent<Buildable>()) return; // fly over pickups, other bullets and anything you built
        if (other.TryGetComponent(out Health health)) health.Damage(damage);
        else sound.Play(sound.bulletHitsWall, 0.4f);
        Destroy(gameObject);
    }
}
