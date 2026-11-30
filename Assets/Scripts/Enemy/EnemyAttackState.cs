using UnityEngine;

public class EnemyAttackState : EnemyBaseState
{
    #region Fields & Properties
    private const string AttackAnimation = "Attack";
    private const int AnimationLayer = 0;
    private const float AnimationCompleteThreshold = 1.0f;
    private const float CrossFadeDuration = 0.1f;

    private bool _hasAnimationStarted;
    private bool _isHitboxActive;
    #endregion

    #region Public Methods
    public EnemyAttackState(EnemyStateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void Enter()
    {
        _hasAnimationStarted = false;
        _isHitboxActive = false;
        stateMachine?.Enemy?.DisableAttackHitbox();
        stateMachine?.Animator?.CrossFadeInFixedTime(AttackAnimation, CrossFadeDuration);
    }

    public override void Exit()
    {
        _isHitboxActive = false;
        stateMachine?.Enemy?.DisableAttackHitbox();
    }

    public override void Tick(float deltaTIme)
    {
        if (stateMachine?.Animator == null) return;

        AnimatorStateInfo stateInfo = stateMachine.Animator.GetCurrentAnimatorStateInfo(AnimationLayer);

        if (!_hasAnimationStarted)
        {
            _hasAnimationStarted = stateInfo.IsName(AttackAnimation);
            return;
        }

        UpdateHitboxWindow(stateInfo);

        if (IsAnimationComplete(stateInfo))
        {
            stateMachine.SwitchState(new EnemyChasingState(stateMachine));
        }
    }
    #endregion

    #region Private Methods
    private void UpdateHitboxWindow(AnimatorStateInfo stateInfo)
    {
        Enemy enemy = stateMachine?.Enemy;
        if (enemy == null)
        {
            return;
        }

        bool shouldBeActive = stateInfo.normalizedTime >= enemy.AttackHitboxStartNormalized
            && stateInfo.normalizedTime <= enemy.AttackHitboxEndNormalized;

        if (shouldBeActive == _isHitboxActive)
        {
            return;
        }

        _isHitboxActive = shouldBeActive;
        if (_isHitboxActive)
        {
            enemy.EnableAttackHitbox();
        }
        else
        {
            enemy.DisableAttackHitbox();
        }
    }

    private bool IsAnimationComplete(AnimatorStateInfo stateInfo)
    {
        return stateInfo.normalizedTime >= AnimationCompleteThreshold
            && !stateMachine.Animator.IsInTransition(AnimationLayer);
    }
    #endregion
}
