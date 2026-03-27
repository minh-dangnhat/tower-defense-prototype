using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace TowerDefensePrototype.Core
{
    public sealed class GameStateController : MonoBehaviour
    {
        [FormerlySerializedAs("startingBaseHealth")]
        [Min(1)]
        [SerializeField] private int _startingBaseHealth = 20;

        public event Action<int> BaseHealthChanged;
        public event Action<int> ScoreChanged;
        public event Action GameOverTriggered;

        public int CurrentBaseHealth { get; private set; }
        public int CurrentScore { get; private set; }
        public bool IsGameOver { get; private set; }

        private void Awake()
        {
            ResetState();
        }

        private void OnDestroy()
        {
            if (Application.isPlaying)
            {
                Time.timeScale = 1f;
            }
        }

        public void Configure(int baseHealth)
        {
            _startingBaseHealth = Mathf.Max(1, baseHealth);
            ResetState();
        }

        public void ResetState()
        {
            Time.timeScale = 1f;
            CurrentBaseHealth = _startingBaseHealth;
            CurrentScore = 0;
            IsGameOver = false;

            BaseHealthChanged?.Invoke(CurrentBaseHealth);
            ScoreChanged?.Invoke(CurrentScore);
        }

        public void AddScore(int amount)
        {
            if (amount <= 0 || IsGameOver)
            {
                return;
            }

            CurrentScore += amount;
            ScoreChanged?.Invoke(CurrentScore);
        }

        public void ApplyBaseDamage(int damage)
        {
            if (damage <= 0 || IsGameOver)
            {
                return;
            }

            CurrentBaseHealth = Mathf.Max(0, CurrentBaseHealth - damage);
            BaseHealthChanged?.Invoke(CurrentBaseHealth);

            if (CurrentBaseHealth > 0)
            {
                return;
            }

            IsGameOver = true;
            Time.timeScale = 0f;
            GameOverTriggered?.Invoke();
        }
    }
}
