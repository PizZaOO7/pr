using UnityEngine;
using UnityEngine.InputSystem;

namespace SimulationCourse
{
    /// <summary>
    /// Пушка (задание №1): W/A/S/D — движение по земле (оси X и Z), Q/E — поворот вокруг Y,
    /// Space — выстрел. Масса и радиус «следующего» снаряда выбираются один раз после каждого
    /// выстрела и одинаково используются и для линии траектории, и для настоящего ядра.
    /// </summary>
    public sealed class CannonController : MonoBehaviour
    {
        [Header("Ссылки")]
        [SerializeField] private Transform _muzzle;
        [SerializeField] private TrajectoryRenderer _trajectory;
        [SerializeField] private GameObject _projectileTemplate;

        [Header("Выстрел")]
        [SerializeField, Min(0f)] private float _muzzleSpeed = 35f;
        [SerializeField] private float _massMin = 2f;    // кг
        [SerializeField] private float _massMax = 6f;    // кг
        [SerializeField] private float _radiusMin = 0.1f;  // м
        [SerializeField] private float _radiusMax = 0.2f;  // м

        [Header("Движение")]
        [SerializeField, Min(0f)] private float _moveSpeed = 10f;      // м/с
        [SerializeField, Min(0f)] private float _rotationSpeed = 90f;  // град/с

        // Параметры текущего выстрела: лежат в полях, их получают и линия, и ядро.
        private float _mass;
        private float _radius;

        public float Mass => _mass;
        public float Radius => _radius;

        private void Start()
        {
            RollNextProjectile();
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            HandleMovement(keyboard);
            HandleFire(keyboard);

            // Линия всегда считается от дула с параметрами СЛЕДУЮЩЕГО выстрела,
            // поэтому после Fire() она сразу перестраивается под новую пару.
            Vector3 velocity = _muzzle.forward * _muzzleSpeed;
            _trajectory.Draw(_muzzle.position, velocity, _mass, _radius);
        }

        private void HandleMovement(Keyboard keyboard)
        {
            Vector3 direction = Vector3.zero;
            if (keyboard.wKey.isPressed) direction += Vector3.forward;
            if (keyboard.sKey.isPressed) direction += Vector3.back;
            if (keyboard.aKey.isPressed) direction += Vector3.left;
            if (keyboard.dKey.isPressed) direction += Vector3.right;

            if (direction.sqrMagnitude > 0f)
            {
                Vector3 next = transform.position + direction.normalized * (_moveSpeed * Time.deltaTime);
                // Движение только по земле: ось Y удерживаем постоянной
                transform.position = new Vector3(next.x, 0f, next.z);
            }

            float yaw = 0f;
            if (keyboard.qKey.isPressed) yaw -= 1f;
            if (keyboard.eKey.isPressed) yaw += 1f;

            if (yaw != 0f)
            {
                transform.Rotate(0f, yaw * _rotationSpeed * Time.deltaTime, 0f, Space.World);
            }
        }

        private void HandleFire(Keyboard keyboard)
        {
            // Выстрел — разовое событие, поэтому wasPressedThisFrame здесь на месте
            if (keyboard.spaceKey.wasPressedThisFrame) Fire();
        }

        private void Fire()
        {
            if (_projectileTemplate == null || _muzzle == null) return;

            GameObject core = Instantiate(_projectileTemplate, _muzzle.position, Quaternion.identity);
            core.SetActive(true);

            var drag = core.GetComponent<QuadraticDrag>();
            if (drag != null)
            {
                // Те же _mass и _radius, что у превью; параметры воздуха общие — их даёт рендерер
                drag.SetPhysicalParams(_mass, _radius, _trajectory.DragCoefficient, _trajectory.AirDensity,
                    _trajectory.Wind, _muzzle.forward * _muzzleSpeed);
            }

            if (HitCounter.Instance != null) HitCounter.Instance.RegisterShot();

            // Новая пара для следующего ядра — линия перестроится под них прямо в этом кадре
            RollNextProjectile();
        }

        private void RollNextProjectile()
        {
            _mass = Random.Range(Mathf.Min(_massMin, _massMax), Mathf.Max(_massMin, _massMax));
            _radius = Random.Range(Mathf.Min(_radiusMin, _radiusMax), Mathf.Max(_radiusMin, _radiusMax));
        }
    }
}
