using UnityEngine;

// Hit points for anything that can be damaged. The owner decides what getting hurt and dying mean by listening to Hurt and Died.
public class Health : MonoBehaviour
{
    public int max = 3;
    public SpriteRenderer flash; // turns red for a moment when hit, stays red once dead

    public int Current { get; private set; }
    public event System.Action Hurt, Died;

    Color normal;

    void Awake()
    {
        Current = max;
        if (flash) normal = flash.color;
    }

    public void Damage(int amount)
    {
        if (Current <= 0) return;
        Current -= amount;
        if (flash)
        {
            flash.color = Color.red;
            Invoke(nameof(Unflash), 0.1f);
        }
        Hurt?.Invoke();
        if (Current <= 0) Died?.Invoke();
    }

    void Unflash()
    {
        if (Current > 0) flash.color = normal;
    }
}
