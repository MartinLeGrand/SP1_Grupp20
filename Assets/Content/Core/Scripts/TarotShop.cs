using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;
 
// Decides which tarot cards are offered in the shop.
public class TarotShop : MonoBehaviour
{
    [Tooltip("The physical card objects in the shop (3 or 4)")]
    [SerializeField] private List<TarotCardObject> slots;
 
    [Tooltip("Every tarot card that exists in the game, one asset per card")]
    [SerializeField] private List<EffectDefinition> allCards;
 
    private DiceBag _diceBag;
    private DiceManager _diceManager;
 
    private void Awake()
    {
        _diceBag = FindFirstObjectByType<DiceBag>();
        _diceManager = FindFirstObjectByType<DiceManager>();
    }

    public void ShowShop(bool show)
    {
        foreach (TarotCardObject tarotCardObject in slots)
        {
            tarotCardObject.TarotDock.gameObject.SetActive(show);
        }
    }
 
    public void Restock()
    {
        HashSet<EffectDefinition> owned = GetOwnedCards();
 
        // Build the pool of cards that are allowed to show up this visit
        List<EffectDefinition> available = new List<EffectDefinition>();
        foreach (EffectDefinition card in allCards)
        {
            if (card != null && !owned.Contains(card) && !available.Contains(card))
                available.Add(card);
        }
 
        foreach (TarotCardObject slot in slots)
        {
            // Not enough cards left to fill every slot
            if (available.Count == 0)
            {
                slot.Clear();
                continue;
            }
 
            int index = Random.Range(0, available.Count);
            slot.Stock(available[index]);
 
            // Removing it means two slots can never show the same card
            available.RemoveAt(index);
        }
    }
 
    // A card is owned if any die, in the bag or on the table, carries it
    private HashSet<EffectDefinition> GetOwnedCards()
    {
        HashSet<EffectDefinition> owned = new HashSet<EffectDefinition>();
 
        foreach (DieInstance instance in _diceBag.Dice)
            AddCardsFrom(instance, owned);
 
        foreach (DiceBehaviour die in _diceManager.AllDice)
        {
            if (die != null)
                AddCardsFrom(die.Instance, owned);
        }
 
        return owned;
    }
 
    private static void AddCardsFrom(DieInstance instance, HashSet<EffectDefinition> owned)
    {
        if (instance == null || instance.Effects == null) return;
 
        foreach (EffectInstance effect in instance.Effects)
            owned.Add(effect.Definition);
    }

    public bool HasEmptyDie()
    {
        foreach (DiceBehaviour die in _diceManager.AllDice)
        {
            if (die.Instance.Effects.Count == 0)
                return true;
        }
        return false;
    }

    public bool CheckForForgottenCards()
    {
        if (!HasEmptyDie()) return false;

        foreach (TarotCardObject cardObject in slots)
        {
            if (cardObject.Unapplied)
            {
                Debug.Log("Forgotten Tarot Card");
                return true;
            }
        }
        return false;
    }
}
 