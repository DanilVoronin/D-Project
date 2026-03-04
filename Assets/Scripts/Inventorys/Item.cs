using UnityEngine;

namespace Inventorys.Items
{
    public abstract class Item : ScriptableObject
    {
        [field: SerializeField] public string ItemID { get; private set; }
        [field: SerializeField] public string Name { get; private set; }
    }
}
