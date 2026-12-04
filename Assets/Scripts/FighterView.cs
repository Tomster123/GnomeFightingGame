using UnityEngine;

public class FighterView : MonoBehaviour
{
    [SerializeField] private Transform visualsRoot;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;

    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int HurtHash = Animator.StringToHash("Hurt");
    private static readonly int FaintHash = Animator.StringToHash("Faint");

    public void Bind(BattleCreature creature, bool faceLeft)
    {
        CreatureData data = creature.Data;

        spriteRenderer.sprite = data.battleSprite;
        visualsRoot.localPosition = data.spriteOffset;
        visualsRoot.localScale = data.spriteScale;

        // Flip horizontally depending on whether the fighter is on the left or right side
        spriteRenderer.flipX = faceLeft ? !data.flipXByDefault : data.flipXByDefault;

        if (animator != null && data.animatorController != null)
        {
            animator.runtimeAnimatorController = data.animatorController;
        }
    }

    public void PlayAttack() => animator?.SetTrigger(AttackHash);
    public void PlayHurt() => animator?.SetTrigger(HurtHash);
    public void PlayFaint() => animator?.SetTrigger(FaintHash);
}