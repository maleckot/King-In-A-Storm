using UnityEngine;

public class LaserDamage : MonoBehaviour
{
    [SerializeField] private float laserDamage = 300f;

    public float GetDamagePerSecond()
    {
        return laserDamage;
    }
}
