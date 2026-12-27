
using NUnit.Framework.Interfaces;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    public void SpawnItem(ItemData item, Vector2 position)
    {
        if (item == null)
        {
            return;
        }

        if (item.itemPrefab == null)
        {
            return;
        }

        Instantiate(item.itemPrefab, position, Quaternion.identity);
    }
}
