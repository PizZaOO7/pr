using UnityEngine;

namespace SimulationCourse
{
    /// <summary>
    /// Честный подсчёт: выстрел засчитывается один раз при выстреле, попадание — один раз
    /// на мишень (одна мишень не может дать два очка за несколько кадров контакта).
    /// </summary>
    public sealed class HitCounter : MonoBehaviour
    {
        public static HitCounter Instance { get; private set; }

        private int _shots;
        private int _hits;

        public int Shots => _shots;
        public int Hits => _hits;

        public void RegisterShot() => _shots++;

        public void RegisterHit() => _hits++;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        private void OnGUI()
        {
            const float width = 240f;
            GUI.Box(new Rect(10f, 10f, width, 62f), string.Empty);
            GUI.Label(new Rect(22f, 16f, width - 24f, 22f), $"Выстрелы: {_shots}");
            GUI.Label(new Rect(22f, 40f, width - 24f, 22f), $"Попадания: {_hits}");
        }
    }
}
