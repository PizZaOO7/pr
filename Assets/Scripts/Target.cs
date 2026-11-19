using UnityEngine;

namespace SimulationCourse
{
    /// <summary>
    /// Летающая мишень: гравитация не действует, летит с начальной горизонтальной скоростью.
    /// Пойманной считается мишень, в которую первым столкнулось ядро (объект с QuadraticDrag);
    /// одно попадание засчитывается ровно один раз.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class Target : MonoBehaviour
    {
        private Rigidbody _rb;
        private TargetSpawner _spawner;
        private bool _caught;
        private float _dieAt;

        /// <summary>Настраивает мишень после появления: масса, радиус, скорость, время жизни.</summary>
        public void Init(TargetSpawner spawner, float mass, float radius, Vector3 velocity, float lifeTime)
        {
            _spawner = spawner;
            _rb = GetComponent<Rigidbody>();

            // Диаметр сферы-примитива равен 1, поэтому масштаб 2r даёт коллайдеру радиус r
            transform.localScale = Vector3.one * (2f * radius);

            _rb.mass = mass;
            _rb.useGravity = false;   // мишень «летит»
            _rb.linearDamping = 0f;
            _rb.linearVelocity = velocity;

            _dieAt = Time.time + lifeTime;
        }

        private void Update()
        {
            if (Time.time >= _dieAt) Destroy(gameObject);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (_caught) return;

            // Столкнулось именно ядро? У земли и у соседней мишени компонента нет.
            if (collision.gameObject.GetComponent<QuadraticDrag>() == null) return;

            _caught = true;
            if (HitCounter.Instance != null) HitCounter.Instance.RegisterHit();

            Renderer targetRenderer = GetComponent<Renderer>();
            if (targetRenderer != null) targetRenderer.material.color = Color.red;

            if (_rb != null) _rb.linearVelocity = Vector3.zero;
            _dieAt = Time.time + 1.5f;   // пойманная задерживается, чтобы попадание было видно
        }

        private void OnDestroy()
        {
            if (_spawner != null) _spawner.NotifyTargetDestroyed(this);
        }
    }
}
