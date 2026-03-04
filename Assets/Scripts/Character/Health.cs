using UnityEngine;
using System;

namespace Character
{
    /// <summary>
    /// Компонент здоровья
    /// </summary>
    public class Health : MonoBehaviour, IHealth
    {
        [field: SerializeField]
        public float MaxHealth { get; private set; }

        [field: SerializeField]
        public float CurrentHealth { get; private set; }

        [field: SerializeField]
        public bool IsDeath { get; private set; }

        public event Action OnChangeHealth;


        private void Awake()
        {
            ReserHealth();
        }

        public void Damage(float value)
        {
            CurrentHealth -= value;
            if (CurrentHealth <= 0)
            {
                CurrentHealth = 0;
                IsDeath = true;
            }
            OnChangeHealth?.Invoke();
        }

        public void ReserHealth()
        {
            CurrentHealth = MaxHealth;
            IsDeath = false;
        }
    }
}
