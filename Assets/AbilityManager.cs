using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AbilityManager : MonoBehaviour
{
    [Header("Ability Cards")]
    [SerializeField] private List<GameObject> statCards; // Stat-related abilities
    [SerializeField] private List<GameObject> passiveCards; // Passive-related abilities
    [SerializeField] private int visibleCardCount = 3; // Number of cards to show

    [Header("UI Components")]
    [SerializeField] private List<Image> iconSlots; // Slots to display selected abilities

    private List<GameObject> currentVisibleCards = new List<GameObject>();
    private List<GameObject> usedStatCards = new List<GameObject>(); // Tracks used stat cards
    private List<GameObject> usedPassiveCards = new List<GameObject>(); // Tracks used passive cards
    private List<Sprite> assignedIcons = new List<Sprite>();

    private const int MaxAbilitiesPerCategory = 4;

    private Dictionary<string, int> abilityLevels = new Dictionary<string, int>();

    private void Start()
    {
        InitializeIconSlots();
    }

    public void ShowRandomAbilityCards()
    {
        // Disable all cards before showing new ones
        DeactivateAllCards();

        // Clear current visible cards
        currentVisibleCards.Clear();

        // Generate random abilities: Half stat cards, half passive cards
        int statsToShow = Mathf.CeilToInt(visibleCardCount / 2f);
        int passivesToShow = visibleCardCount - statsToShow;

        ShowRandomCardsFromCategory(statCards, usedStatCards, statsToShow);
        ShowRandomCardsFromCategory(passiveCards, usedPassiveCards, passivesToShow);
    }

    public void SelectAbility(GameObject selectedCard)
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.lvlUpSelectSFX);    
        // Get the AbilityCardDisplay component
        AbilityCardDisplay cardDisplay = selectedCard.GetComponent<AbilityCardDisplay>();
        if (cardDisplay == null)
        {
            Debug.LogError("The selected card does not have an AbilityCardDisplay component.");
            return;
        }

        // Get the skill icon from the AbilityCardDisplay
        Sprite skillIcon = cardDisplay.AbilityIcon.sprite;
        if (skillIcon == null)
        {
            Debug.LogError("Selected card does not have a valid skill icon.");
            return;
        }

        // Check if the icon is already assigned
        if (assignedIcons.Contains(skillIcon))
        {
            Debug.LogWarning($"Skill {selectedCard.name} is already assigned to a slot!");

            // If this is a weapon card, increment its DPS
            IWeapon weapon = selectedCard.GetComponent<IWeapon>();
            if (weapon != null)
            {
                weapon.IncrementDPS(); // Increment DPS using the interface method
                Debug.Log($"{selectedCard.name}'s DPS has been increased!");
                Debug.Log($"{selectedCard.name} selection count: {weapon.GetAbilitySelectionCount()}"); // Log selection count for the weapon
            }
            return;
        }

        // Find the first empty slot
        Image emptySlot = iconSlots.Find(slot => slot.sprite == null);
        if (emptySlot != null)
        {
            // Assign the skill icon to the slot
            emptySlot.sprite = skillIcon;
            emptySlot.color = new Color(1f, 1f, 1f, 1f);

            // Track the assigned icon
            assignedIcons.Add(skillIcon);

            Debug.Log($"Assigned skill {selectedCard.name} to a slot.");

            // Mark the card as used
            if (statCards.Contains(selectedCard))
            {
                usedStatCards.Add(selectedCard);
            }
            else if (passiveCards.Contains(selectedCard))
            {
                usedPassiveCards.Add(selectedCard);
            }
        }
        else
        {
            Debug.LogWarning("No empty icon slots available!");
        }
    }


    private void ShowRandomCardsFromCategory(List<GameObject> categoryCards, List<GameObject> usedCategoryCards, int count)
    {
        int maxAbilitiesReached = MaxAbilitiesPerCategory;

        // If max abilities are selected, limit the pool to the already selected abilities
        List<GameObject> pool = usedCategoryCards.Count >= maxAbilitiesReached
            ? usedCategoryCards
            : categoryCards;

        int attempts = 0;
        for (int i = 0; i < count && attempts < pool.Count; i++)
        {
            GameObject randomCard = GetRandomCardFromPool(pool, currentVisibleCards);
            if (randomCard != null)
            {
                randomCard.SetActive(true);
                currentVisibleCards.Add(randomCard);
                Debug.Log($"Showing card: {randomCard.name}");
            }
            else
            {
                Debug.LogWarning("No more unique cards available in this category.");
                break;
            }
            attempts++;
        }
    }

    private GameObject GetRandomCardFromPool(List<GameObject> pool, List<GameObject> excludeList)
    {
        // Create a copy of the pool, excluding any cards already in the exclude list
        List<GameObject> availableCards = new List<GameObject>(pool);
        availableCards.RemoveAll(excludeList.Contains);

        // Remove cards that have an IWeapon component and have been selected 5 or more times
        availableCards.RemoveAll(card =>
        {
            AbilityCardDisplay cardDisplay = card.GetComponent<AbilityCardDisplay>();
            if (cardDisplay != null)
            {
                int selectionCount = cardDisplay.GetAbilitySelectionCount(); // Get selection count from the AbilityCardDisplay

                Debug.Log($"Checking ability selection count for card: {card.name}, selectionCount: {selectionCount}");

                // Exclude the card if its ability selection count is 5 or more
                return selectionCount >= 5;
            }
            else
            {
                Debug.LogWarning($"No AbilityCardDisplay found on card: {card.name}");
                return false; // Don't exclude if there's no AbilityCardDisplay on the card
            }
        });

        // If there are available cards left, select one randomly
        if (availableCards.Count > 0)
        {
            return availableCards[Random.Range(0, availableCards.Count)];
        }

        return null; // No unique cards left
    }




    private void DeactivateAllCards()
    {
        foreach (GameObject card in statCards)
        {
            card.SetActive(false);
        }
        foreach (GameObject card in passiveCards)
        {
            card.SetActive(false);
        }
    }

    private void InitializeIconSlots()
    {
        foreach (Image slot in iconSlots)
        {
            slot.sprite = null; // Ensure sprite is null
            slot.color = new Color(1f, 1f, 1f, 0f); // Set transparent white
        }
    }
}
