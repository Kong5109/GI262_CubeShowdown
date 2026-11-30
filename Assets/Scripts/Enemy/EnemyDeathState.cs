using UnityEngine;

public class EnemyDeathState : EnemyBaseState
{
    #region Fields & Properties
    private const string DyingAnimation = "Dying";
    private const int AnimationLayer = 0;
    private const float CrossFadeDuration = 0.1f;
    private const float AnimationCompleteThreshold = 1.0f;
    private const float FallbackDestroyDelay = 5.0f;
    private const float InitialElapsedTime = 0f;

    private bool _hasAnimationStarted;
    private bool _isDestroyed;
    private float _elapsedTime;
    #endregion

    #region Public Methods
    public EnemyDeathState(EnemyStateMachine stateMachine) : base(stateMachine)
    {
    }

    public override void Enter()
    {
        _hasAnimationStarted = false;
        _isDestroyed = false;
        _elapsedTime = InitialElapsedTime;

        if (stateMachine?.Controller != null)
        {
            stateMachine.Controller.enabled = false;
        }

        if (stateMachine != null && stateMachine.TryGetComponent(out CharacterPhysics physics))
        {
            physics.enabled = false;
        }

        stateMachine?.Animator?.CrossFadeInFixedTime(DyingAnimation, CrossFadeDuration);
    }

    public override void Tick(float deltaTime)
    {
        if (_isDestroyed || stateMachine == null)
        {
            return;
        }

        _elapsedTime += deltaTime;
        if (_elapsedTime >= FallbackDestroyDelay)
        {
            DestroyEnemy();
            return;
        }

        Animator animator = stateMachine.Animator;
        if (animator == null)
        {
            DestroyEnemy();
            return;
        }

        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(AnimationLayer);
        if (!_hasAnimationStarted)
        {
            _hasAnimationStarted = stateInfo.IsName(DyingAnimation);
            return;
        }

        if (IsAnimationComplete(animator, stateInfo))
        {
            DestroyEnemy();
        }
    }

    public override void Exit()
    {
    }
    #endregion

    #region Private Methods
    private static bool IsAnimationComplete(Animator animator, AnimatorStateInfo stateInfo)
    {
        return stateInfo.IsName(DyingAnimation)
            && !animator.IsInTransition(AnimationLayer)
            && stateInfo.normalizedTime >= AnimationCompleteThreshold;
    }

    private void DestroyEnemy()
    {
        if (_isDestroyed || stateMachine == null)
        {
            return;
        }

        _isDestroyed = true;
        GameObject targetRoot = stateMachine.Enemy != null
            ? stateMachine.Enemy.gameObject
            : stateMachine.gameObject;
        Object.Destroy(targetRoot);
    }
    #endregion
}
