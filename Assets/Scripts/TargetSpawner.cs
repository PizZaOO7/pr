using System.Collections.Generic;
using UnityEngine;

namespace SimulationCourse
{
    /// <summary>Спавнит летающие мишени в зоне перед пушкой: не больше нескольких одновременно.</summary>
    public sealed class TargetSpawner : MonoBehaviour
    {
        [Header("Шаблоны и ссылки")]
        [SerializeField] private GameObject _targetTemplate;
        [SerializeField] private Transform _cannon;

        [Header("Зона появления")]
        [SerializeField, Min(0f)] private float _distance = 40f;       // м перед пушкой
        [SerializeField, Min(0f)] private float _height = 8f;          // м над землёй
        [SerializeField, Min(0f)] private float _lateralSpread = 10f;  // м по бокам

        [Header("Тайминги")]
        [SerializeField, Min(0.1f)] private float _interval = 2f;
        [SerializeField, Min(1)] private int _maxAlive = 4;
        [SerializeField, Min(1f)] private float _lifeTime = 10f;       // с, если не поймана

        [Header("Случайные параметры мишени")]
        [SerializeField] private float _massMin = 1f;   // кг
        [SerializeField] private float _massMax = 5f;   // кг
        [SerializeField] private float _radiusMin = 0.4f;  // м
        [SerializeField] private float _radiusMax = 1f;    // м
        [SerializeField] private float _speedMin = 2f;     // м/с
        [SerializeField] private float _speedMax = 5f;     // м/с

        private readonly List<Target> _alive = new List<Target>();
        private float _nextSpawnTime;

        private void Start()
        {
            _nextSpawnTime = Time.time + _interval;
        }

        private void Update()
        {
            _alive.RemoveAll(t => t == null);

            if (Time.time < _nextSpawnTime) return;
            _nextSpawnTime = Time.time + _interval;

            if (_alive.Count >= _maxAlive) return;
            Spawn();
        }

        /// <summary>Вызывается мишенью при уничтожении, чтобы удерживать счётчик живых.</summary>
        public void NotifyTargetDestroyed(Target target) => _alive.Remove(target);

        private void Spawn()
        {
            if (_targetTemplate == null || _cannon == null) return;

            Vector3 forward = _cannon.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 1e-4f) forward = Vector3.forward;
            forward.Normalize();
            Vector3 right = Vector3.Cross(Vector3.up, forward);

            Vector3 position = _cannon.position
                               + forward * _distance
                               + Vector3.up * _height
                               + right * Random.Range(-_lateralSpread, _lateralSpread);

            GameObject instance = Instantiate(_targetTemplate, position, Quaternion.identity);
            instance.SetActive(true);

            Target target = instance.GetComponent<Target>();
            if (target == null)
            {
                Destroy(instance);
                return;
            }

            float mass = Random.Range(Mathf.Min(_massMin, _massMax), Mathf.Max(_massMin, _massMax));
            float radius = Random.Range(Mathf.Min(_radiusMin, _radiusMax), Mathf.Max(_radiusMin, _radiusMax));
            float speed = Random.Range(Mathf.Min(_speedMin, _speedMax), Mathf.Max(_speedMin, _speedMax));

            // Начальная горизонтальная скорость: случайное направление в плоскости XZ
            Vector3 velocity = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * speed;

            target.Init(this, mass, radius, velocity, _lifeTime);
            _alive.Add(target);
        }
    }
}
