using UnityEngine;

namespace Patterns.Behavioral.State
{
    public class IdleState : IState
    {
        private readonly Enemy enemy;

        public IdleState(Enemy enemy) { this.enemy = enemy; }

        public void Enter()
        {
            enemy.Animator.Play("Idle");
        }

        public void Tick()
        {
            if (enemy.CanSeePlayer())
                enemy.StateMachine.ChangeState(new ChaseState(enemy));
        }

        public void Exit() { }
    }

    public class ChaseState : IState
    {
        private readonly Enemy enemy;

        public ChaseState(Enemy enemy) { this.enemy = enemy; }

        public void Enter()
        {
            enemy.Animator.Play("Run");
            enemy.Agent.speed = 5f;
        }

        public void Tick()
        {
            enemy.Agent.SetDestination(enemy.Player.position);

            if (enemy.DistanceToPlayer() < 2f)
                enemy.StateMachine.ChangeState(new AttackState(enemy));
            else if (!enemy.CanSeePlayer())
                enemy.StateMachine.ChangeState(new IdleState(enemy));
        }

        public void Exit()
        {
            enemy.Agent.ResetPath();
        }
    }

    public class AttackState : IState
    {
        private readonly Enemy enemy;
        private float attackTimer;

        public AttackState(Enemy enemy) { this.enemy = enemy; }

        public void Enter()
        {
            enemy.Animator.Play("Attack");
            attackTimer = 0f;
        }

        public void Tick()
        {
            attackTimer += Time.deltaTime;
            if (attackTimer >= 1f)
            {
                enemy.DealDamage();
                attackTimer = 0f;
            }

            if (enemy.DistanceToPlayer() > 2.5f)
                enemy.StateMachine.ChangeState(new ChaseState(enemy));
        }

        public void Exit() { }
    }
}