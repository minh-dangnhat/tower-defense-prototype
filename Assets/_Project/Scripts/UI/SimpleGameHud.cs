using TowerDefensePrototype.Core;
using UnityEngine;
using UnityEngine.Serialization;

namespace TowerDefensePrototype.UI
{
    public sealed class SimpleGameHud : MonoBehaviour
    {
        [FormerlySerializedAs("gameStateController")]
        [SerializeField] private GameStateController _gameStateController;
        [FormerlySerializedAs("worldCamera")]
        [SerializeField] private Camera _worldCamera;

        private static Texture2D _enemyBarBackgroundTexture;
        private static Texture2D _enemyBarFillTexture;
        private static Texture2D _enemyBarBorderTexture;

        private GUIStyle _panelStyle;
        private GUIStyle _labelStyle;
        private GUIStyle _titleStyle;

        private void Awake()
        {
            if (_gameStateController == null)
            {
                _gameStateController = FindAnyObjectByType<GameStateController>();
            }
        }

        public void Initialize(GameStateController controller)
        {
            _gameStateController = controller;
        }

        private void OnGUI()
        {
            if (_gameStateController == null)
            {
                return;
            }

            EnsureStyles();

            GUILayout.BeginArea(new Rect(16f, 16f, 320f, 180f), _panelStyle);
            GUILayout.Label("Tower Defense", _titleStyle);
            GUILayout.Label($"Base HP: {_gameStateController.CurrentBaseHealth}", _labelStyle);
            GUILayout.Label($"Score: {_gameStateController.CurrentScore}", _labelStyle);
            GUILayout.Space(8f);
            GUILayout.Label("Left click an enemy to deal bonus damage.", _labelStyle);

            if (_gameStateController.IsGameOver)
            {
                GUILayout.Space(10f);
                GUILayout.Label("Game Over", _titleStyle);
            }

            GUILayout.EndArea();
            DrawEnemyHealthBars();
        }

        private void EnsureStyles()
        {
            if (_panelStyle != null)
            {
                return;
            }

            _panelStyle = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(16, 16, 16, 16),
                alignment = TextAnchor.UpperLeft
            };

            _labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 16,
                normal = { textColor = Color.white }
            };

            _titleStyle = new GUIStyle(_labelStyle)
            {
                fontSize = 22,
                fontStyle = FontStyle.Bold
            };

            _enemyBarBackgroundTexture ??= CreateSolidTexture(new Color(0.08f, 0.08f, 0.08f, 0.9f));
            _enemyBarFillTexture ??= CreateSolidTexture(new Color(0.2f, 0.9f, 0.35f, 1f));
            _enemyBarBorderTexture ??= CreateSolidTexture(new Color(0f, 0f, 0f, 1f));
        }

        private void DrawEnemyHealthBars()
        {
            Camera cameraToUse = _worldCamera != null ? _worldCamera : Camera.main;
            if (cameraToUse == null)
            {
                return;
            }

            var enemies = EnemyRegistry.Enemies;
            const float barWidth = 56f;
            const float barHeight = 8f;
            const float border = 1f;
            const float verticalOffset = 18f;

            for (int i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy == null || !enemy.IsAlive)
                {
                    continue;
                }

                Vector3 screenPoint = cameraToUse.WorldToScreenPoint(enemy.AimPoint);
                if (screenPoint.z <= 0f)
                {
                    continue;
                }

                float x = screenPoint.x - (barWidth * 0.5f);
                float y = Screen.height - screenPoint.y - verticalOffset;
                Rect borderRect = new(x, y, barWidth, barHeight);
                Rect backgroundRect = new(x + border, y + border, barWidth - (border * 2f), barHeight - (border * 2f));
                Rect fillRect = new(
                    backgroundRect.x,
                    backgroundRect.y,
                    backgroundRect.width * Mathf.Clamp01(enemy.HealthNormalized),
                    backgroundRect.height);

                GUI.DrawTexture(borderRect, _enemyBarBorderTexture);
                GUI.DrawTexture(backgroundRect, _enemyBarBackgroundTexture);

                if (fillRect.width > 0f)
                {
                    GUI.DrawTexture(fillRect, _enemyBarFillTexture);
                }
            }
        }

        private static Texture2D CreateSolidTexture(Color color)
        {
            Texture2D texture = new(1, 1, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave
            };

            texture.SetPixel(0, 0, color);
            texture.Apply(false, true);
            return texture;
        }
    }
}
