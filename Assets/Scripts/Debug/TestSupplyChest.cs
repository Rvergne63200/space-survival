using System.Collections.Generic;
using UnityEngine;

// Test tool: fills the storage it sits on (crate, cabinet) with the items of its list when the game starts, to test
// without gathering or crafting. A stackable item gets "stacks" full stacks, an item that does not stack gets "singles"
// copies (each its own object: an item with a gauge must not be shared). Left alone when the storage already holds
// something (content restored from a save). Not for the real game.
[RequireComponent(typeof(ItemStorage))]
public class TestSupplyChest : MonoBehaviour
{
    [SerializeField] private List<ItemData> items = new List<ItemData>();

    [Tooltip("Full stacks given for each stackable item")]
    [SerializeField] private int stacks = 1;

    [Tooltip("Copies given for each item that does not stack")]
    [SerializeField] private int singles = 3;

    private void Start()
    {
        ItemStorage storage = GetComponent<ItemStorage>();
        if (storage.Content == null || storage.Content.Slots == null)
        {
            Debug.LogWarning($"TestSupplyChest on {name}: the storage has no slots, nothing added.");
            return;
        }

        foreach (var slot in storage.Content.Slots)
        {
            if (!slot.IsEmpty()) return;
        }

        int left = 0;
        foreach (ItemData data in items)
        {
            if (data == null) continue;

            if (data.StackMax > 1)
            {
                for (int i = 0; i < stacks; i++) left += storage.Add(Item.CreateFromData(data), data.StackMax);
            }
            else
            {
                for (int i = 0; i < singles; i++) left += storage.Add(Item.CreateFromData(data), 1);
            }
        }

        if (left > 0) Debug.LogWarning($"TestSupplyChest on {name}: the storage is full, {left} items not added.");
    }
}
