using UnityEngine;

namespace Character
{
    public class Player : MonoBehaviour , IPlayer
    {
        [field: SerializeField]
        public string Nickname { get; private set; }

        [field: SerializeField]
        public int Lives { get; private set; }

        public GameObject GameObject { get => gameObject; }
    }
}