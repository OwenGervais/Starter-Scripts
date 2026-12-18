using UnityEngine;

namespace Patterns.Optimization.ObjectPool
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private float _speed = 10f;
        [SerializeField] private float _lifeTime = 2f;

        private ObjectPool _pool;
        private float _timer;

        public void Init(ObjectPool objectPool)
        {
            _pool = objectPool;
            _timer = _lifeTime;
        }

        private void Update()
        {
            transform.Translate(Vector3.forward * _speed * Time.deltaTime);

            _timer -= Time.deltaTime;

            if (_timer <= 0f)
            {
                _pool.Return(gameObject);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            _pool.Return(gameObject);
        }
    }
}