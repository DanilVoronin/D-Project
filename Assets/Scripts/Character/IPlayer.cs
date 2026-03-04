using UnityEngine;

namespace Character
{
    public interface IPlayer
    {
        public string Nickname { get; }
        public int Lives { get; }
        public GameObject GameObject { get; }
    }
}
