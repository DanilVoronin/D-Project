using System;

namespace Character
{
    public interface IHealth
    {
        public float MaxHealth { get; }
        public float CurrentHealth { get; }
        public bool IsDeath { get; }

        public event Action OnChangeHealth;

        public void Damage(float value);
        public void ReserHealth();
    }
}
