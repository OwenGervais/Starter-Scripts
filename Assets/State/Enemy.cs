using UnityEngine;
using UnityEngine.AI;

namespace Patterns.Behavioral.State
{
    public class Enemy : MonoBehaviour
    {
        public Animator Animator;
        public NavMeshAgent Agent;
        public Transform Player;
        public StateMachine StateMachine { get; private set; }

        private void Awake()
        {
            StateMachine = new StateMachine();
            StateMachine.ChangeState(new IdleState(this));
        }

        private void Update()
        {
            StateMachine.Tick();
        }

        public bool CanSeePlayer() => DistanceToPlayer() < 10f;
        public float DistanceToPlayer() => Vector3.Distance(transform.position, Player.position);
        public void DealDamage() { /* damage logic */ }
    }
}