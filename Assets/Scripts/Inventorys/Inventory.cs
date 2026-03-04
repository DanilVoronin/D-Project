using UnityEngine;
using System.Collections.Generic;

namespace Inventorys
{
    /// <summary>
    /// Базовый инвентарь
    /// Можно расположить на любой объект
    /// </summary>
    public class Inventory<Item> : MonoBehaviour where Item : Items.Item
    {
        public IReadOnlyList<Item> Items { get => items; }

        [SerializeField] private List<Item> items;

        public void AddItem(Item item)
        {
            items.Add(item);
        }
    }
}
