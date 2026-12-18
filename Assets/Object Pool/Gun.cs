using UnityEngine;

namespace Patterns.Optimization.ObjectPool
{
    public class Gun : MonoBehaviour
    {
        [SerializeField] private ObjectPool _bulletPool;
        [SerializeField] private Transform _firePoint;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                GameObject bullet = _bulletPool.Get();

                bullet.transform.position = _firePoint.position;
                bullet.transform.rotation = _firePoint.rotation;

                bullet.GetComponent<Bullet>().Init(_bulletPool);
            }
        }
    }
}