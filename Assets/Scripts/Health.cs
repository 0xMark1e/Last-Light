using UnityEngine;

// Hit points for anything that can be damaged. The owner decides what dying means by listening to Died.
public class Health : MonoBehaviour
{
    public int max = 3;
    public SpriteRenderer flash; // turns red for a moment when hit, stays red once dead

    public int Current { get; private set; }
    public event System.Action Died;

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
        if (Current <= 0) Died?.Invoke();
    }

    void Unflash()
    {
        if (Current > 0) flash.color = normal;
    }
}
