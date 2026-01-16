using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossAttackDamage : MonoBehaviour
{
    [SerializeField] private float SwordDamages = 20f;

    public float GetDamagePerSecond()
    {
        return SwordDamages;
    }
}
