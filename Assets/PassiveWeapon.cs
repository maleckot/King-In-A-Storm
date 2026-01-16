using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PassiveWeapon : MonoBehaviour
{
    public GameObject[] allAbilities;  // Array to hold all abilities
    private List<GameObject> activeAbilities = new List<GameObject>(); // List to store active abilities

    private void Start()
    {
        // Initially hide all abilities
        foreach (GameObject ability in allAbilities)
        {
            ability.SetActive(false);
        }
    }

    // This method assigns an ability and makes it visible
    public void AssignAbility(GameObject abilityPrefab)
    {
        // Check if the abilityPrefab is valid
        if (abilityPrefab != null)
        {
            // Check if the abilityPrefab is in the allAbilities array
            if (System.Array.Exists(allAbilities, ability => ability == abilityPrefab))
            {
                // If the ability is not already active, make it visible
                if (!activeAbilities.Contains(abilityPrefab))
                {
                    activeAbilities.Add(abilityPrefab);  // Add it to the activeAbilities list
                    abilityPrefab.SetActive(true);  // Make the prefab visible
                    Debug.Log(abilityPrefab.name + " is now visible.");
                }
                else
                {
                    Debug.Log(abilityPrefab.name + " is already active and visible.");
                }
            }
            else
            {
                Debug.Log("The abilityPrefab is not part of the allAbilities array.");
            }
        }
        else
        {
            Debug.Log("Attempted to assign a null abilityPrefab.");
        }
    }

}
