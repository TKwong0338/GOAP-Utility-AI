using UnityEngine;

public class BaseManager : MonoBehaviour
{
    [SerializeField]
    private float baseHeal;
    private bool isDead = false;
    void Start()
    {
        baseHeal = 20000f;
    }
    public void TakeDamage(float amount)
    {
        if (isDead) return;

        baseHeal -= amount;

        if (baseHeal <= 0)
        {
            isDead = true;
            Destroy(gameObject);
        }
    }
    public bool GetIsDead()
    {
        return isDead;
    }

}
