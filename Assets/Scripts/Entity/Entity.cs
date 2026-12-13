using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Entity : MonoBehaviour
{

    #region Components
    public Animator anim { get; private set; }
    public Rigidbody2D rb { get; private set; }
    public EntityFX fx { get; private set; }
    public SpriteRenderer sr { get; private set; }
    public CharacterStats stats { get; private set; }
    public CapsuleCollider2D cd { get; private set; }

    #endregion

    [Header("Knockback info")]
    [SerializeField] protected Vector2 knockbackDirection;
    [SerializeField] protected float knockbackDuration;
    protected bool isKnocked;

    [Header("Collision info")]
    public Transform attackCheck;
    public float attackCheckRadius;
    [SerializeField] protected Transform groundedCheck;
    [SerializeField] protected float groundedCheckDistance;
    [SerializeField] protected Transform wallCheck;
    [SerializeField] protected float wallCheckDistance;
    [SerializeField] protected LayerMask whatIsGround;

    public int facingDir { get; private set; } = 1;
    private bool facingRight = true;


    public System.Action onFlipped;


    protected virtual void Awake()
    {
        
    }

    protected virtual void Start()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        anim = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody2D>();
        fx = GetComponent<EntityFX>();
        stats = GetComponent<CharacterStats>();
        cd = GetComponent<CapsuleCollider2D>();
    }

    protected virtual void Update()
    {
        
    }

    public virtual void DamageEffect()//ÊÜÉË
    {
        fx.StartCoroutine("FlashFX");

        StartCoroutine("HitKnockback");
    }

    protected virtual IEnumerator HitKnockback()//ÊÜ»÷
    {
        isKnocked = true;

        rb.velocity = new Vector2(knockbackDirection.x * -facingDir, knockbackDirection.y);

        yield return new WaitForSeconds(knockbackDuration);

        rb.velocity = Vector2.zero;

        isKnocked = false;
    }

    #region Collision
    public virtual bool IsGroundedDetected() => Physics2D.Raycast(groundedCheck.transform.position, Vector2.down, groundedCheckDistance, whatIsGround);
    public virtual MovingPlatform GetMovingPlatform()
    {
        RaycastHit2D hit = Physics2D.Raycast(groundedCheck.transform.position, Vector2.down, groundedCheckDistance, whatIsGround);

        if (hit.collider != null && hit.collider.CompareTag("MovingPlatform"))
            return hit.collider.gameObject.GetComponent<MovingPlatform>();

        return null;
    }
    public virtual bool IsWallDetected() => Physics2D.Raycast(wallCheck.transform.position, Vector2.right * facingDir, wallCheckDistance, whatIsGround);


    protected virtual void OnDrawGizmos()
    {
        Gizmos.DrawLine(groundedCheck.transform.position, new Vector3(groundedCheck.position.x, groundedCheck.position.y - groundedCheckDistance));
        Gizmos.DrawLine(wallCheck.transform.position, new Vector3(wallCheck.position.x + wallCheckDistance, wallCheck.position.y));
        Gizmos.DrawWireSphere(attackCheck.transform.position, attackCheckRadius);
    }
    #endregion

    #region Flip
    public virtual void Flip()
    {
        facingDir = facingDir * -1;
        facingRight = !facingRight;
        gameObject.transform.Rotate(0, 180, 0);

        onFlipped?.Invoke();
    }

    public virtual void FlipController(float _x)
    {
        if ((_x > 0 && !facingRight) || (_x < 0 && facingRight))
            Flip();
    }
    #endregion

    #region Velocity 
    public void SetZeroVelocity()
    {
        if (isKnocked)
            return;

        rb.velocity = new Vector2(0, rb.velocity.y);
    } 

    public void SetVelocity(float _xVelocity, float _yVelocity)
    {
        if (isKnocked)
            return;

        rb.velocity = new Vector2(_xVelocity, _yVelocity);
        FlipController(_xVelocity);
    }
    #endregion

    public void MakeTransprent(bool _transprent)
    {
        if (_transprent)
            sr.color = Color.clear;
        else
            sr.color = Color.white;
    }

    public virtual void Die()
    {
        
    }

}
