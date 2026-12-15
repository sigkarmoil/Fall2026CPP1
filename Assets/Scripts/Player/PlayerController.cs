using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

//Add require component to enforce having certain component
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(CapsuleCollider2D))]
[RequireComponent (typeof(Animator), (typeof(GroundCheck)))]

public class PlayerController : MonoBehaviour
{


    #region Tunable Parameters
    public float movesSpeed = 5f; // public allows it to be edited on UI

    public float jumpForce = 5f;

    public bool canShoot = false;
    public bool canTwirl = true;
    [SerializeField] int damageTaken = 5;
    public Rigidbody2D rb;

    private SpriteRenderer sr;
    private CapsuleCollider2D bc;
    private Animator anim;
    private GroundCheck gndChk;

    public Vector2 teleportLocation;

    public SFX sfx;

    public bool canControl; // allow the input to be recognized. Turn off during cinematics

    private float defaultGravityScale;

    [SerializeField] private Collider2D attackCollider;

    [SerializeField, Range(0.01f, 1f)] private float boostEndSpeedFactor = 0.1f; // speed at the very end, as a fraction of peak speed

    public float attackForceMultiplier = 0.5f;

    public float freezeTimer = 0.2f;

    [SerializeField] public int currentHealth = 100;
    [SerializeField] private int maxHealth = 100;

    //private Vector2 CalculateGroundCheckPos()
    //{
    //    Bounds bounds = bc.bounds; // what is bounds in Unity?
    //    return new Vector2(bounds.center.x, bounds.min.y);
    //}
    private respawnPlayer respawner;

    #endregion

    #region Boost
    [SerializeField] private float boostHeight = 4f;
    [SerializeField] private float boostTime = 0.3f;

    [SerializeField] private LayerMask groundLayer;

    #region power management
    public int currentPower = 0;
    [SerializeField] private int maxPower = 5;
    #endregion

    private float boostVelocity;
    public float boostTargetY;
    private bool isBoosting;
    #endregion

    #region freezeTime
    private bool isFrozen;
    public float hitStopTime = 0.2f;
    #endregion
    #region Ground Check Parameters

    //public Transform groundCheck;
    //public LayerMask groundLayer;
    //public float groundCheckRadius = 0.2f;
    //public bool isGrounded;


    #endregion

    #region
    public bool isAttack = false;
    #endregion



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Function to call transition
      

        respawner = GetComponent<respawnPlayer>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        bc = GetComponent<CapsuleCollider2D>();
        anim = GetComponent<Animator>();
        sfx = GetComponent<SFX>();

        gndChk = GetComponent<GroundCheck>();
        gndChk.Init(bc, rb);


        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
        teleportLocation = rb.position;          // default checkpoint = where the level starts
        defaultGravityScale = rb.gravityScale;
        startTransition();
    }
    void startTransition()
{
        TransitionSystem.transition_finished += enableControl;
        TransitionSystem.img_transition?.Invoke(false); // false = dark
    }

void enableControl() => canControl = true;
void OnDestroy() => TransitionSystem.transition_finished -= enableControl;

    // Update is called once per frame
    void Update()
    {
        #region Groundcheck

        gndChk.checkGround();

        #region Regular Attack Reset
        if (gndChk.checkGround() == true)
        {
            isAttack = true;
            currentPower=1;
        }
        #endregion
        #endregion

        bool upPressed = canControl && Input.GetAxisRaw("Vertical") > 0f;
        float moveX = canControl ? Input.GetAxisRaw("Horizontal") : 0f;
        bool jumpPressed = canControl && Input.GetButtonDown("Jump");
        bool attackPressed = canControl && Input.GetButtonDown("Fire1");
        bool shootPressed = canControl && Input.GetButtonDown("Fire2");


        #region movement
        rb.linearVelocityX = moveX * movesSpeed; // move left and right
        #endregion

        #region attack
        if (attackPressed && !upPressed && isAttack)
        {
            isAttack = false;
            anim.SetTrigger("regularAttack");
            sfx.sfx_attack.Play();
            //rb.AddForce(Vector2.up * jumpForce * attackForceMultiplier, ForceMode2D.Impulse);
        }
        #endregion

        #region jump

        if (jumpPressed && gndChk.isGrounded)
        {
            
            gndChk.setGroundAfterJump();
            rb.linearVelocityY = 0f;
            sfx.sfx_jump.Play();
            rb.AddForce(Vector2.up * jumpForce , ForceMode2D.Impulse);
        }

        #endregion

        #region twirlingAttack
        if (canTwirl && upPressed && attackPressed && currentPower >=1)
        {
            isBoosting = false; //To do
            anim.SetTrigger("twirlingAttack");
            sfx.sfx_twirl.Play();
            currentPower = 0;
        }
        #endregion

        #region flip
        if (moveX != 0f)
        {
            SpriteFlip(moveX);
        }
        #endregion

        #region Animator Variable
        //Connect Animator with 
        anim.SetBool("isGrounded", gndChk.isGrounded);
        anim.SetFloat("moveX", Mathf.Abs(moveX));
        //anim.SetBool("isAttack", isAttack);
        #endregion


        if (shootPressed && canShoot == true)
        {
            sfx.sfx_shoot.Play();
            anim.SetTrigger("shoot");
            canShoot = false;
        }
    }
    void SpriteFlip(float moveX) => sr.flipX = (moveX < 0f);

    #region Fixed Updates
    void FixedUpdate()
    {
        if (!isBoosting) return;

        boostUp();



    }
    #endregion

    #region Boost Ceiling Stop
    void OnCollisionEnter2D(Collision2D col)
    {
        CheckBoostCeiling(col);
        recordHardPlaque(col);
    }
    void OnCollisionStay2D(Collision2D col) => CheckBoostCeiling(col);

    void CheckBoostCeiling(Collision2D col)
    {
        if (!isBoosting) return;
        if ((groundLayer.value & (1 << col.gameObject.layer)) == 0) return;

        for (int i = 0; i < col.contactCount; i++)
        {
            if (col.GetContact(i).normal.y < -0.5f)
            {
                boostTargetY = rb.position.y; // target = where we are now
                return;
            }
        }
    }
    #endregion

    #region Attack Animation

    public void isAttackOn()
    {
        //isAttack = true;
        attackCollider.enabled = true;
    }

    public void isAttackOff(){
        //isAttack = false;
        attackCollider.enabled = false;
    }

    #endregion

    void gravityOff()
    {

        //rb.bodyType = RigidbodyType2D.Kinematic;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0.0f;

    }

    void gravityOn()
    {
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0.3f;
        //rb.bodyType = RigidbodyType2D.Dynamic;
    }

    public async Task twirlForce()
    {
        rb.AddForce(Vector2.up * jumpForce * attackForceMultiplier, ForceMode2D.Impulse);
    }
    public void freezeTimePellet()
    {
        FreezeTime(hitStopTime);
    }

    //public void hitStop()
    //{
    //    //sr.color = Color.white;
    //    FreezeTime(hitStopTime);
    //    //sr.color = Color;

    //}
    public void FreezeTime(float duration)
    {
        if (!isFrozen)
            StartCoroutine(FreezeRoutine(duration));
    }

    private System.Collections.IEnumerator FreezeRoutine(float duration)
    {
        isFrozen = true;
        float previousScale = Time.timeScale;

        Time.timeScale = 0f;
        yield return new WaitForSecondsRealtime(duration);

        Time.timeScale = previousScale;
        isFrozen = false;
    }
    #region Boosting Up Attacks

    //Use StartBoost to call the boost function. This also replace the gravity off.
    //The intention is to separate between signal and calculation, to prevent stacking calculation flying to the roof
    public void startBoost() //-- version 1
    {
        // Restart: kill any existing motion
        Debug.Log("startBoost is happening");
        rb.linearVelocity = Vector2.zero;
        sfx.sfx_parry.Play();
        sfx.sfx_twirl.Stop();

        if (respawner != null && respawner.isRespawning) return;   // ignore late animation events

        // Lock the target only on a fresh boost, so repeat calls can't stack 4 into 8
        if (!isBoosting)
        {
            isBoosting = true;

            boostTargetY = rb.position.y + boostHeight;
            anim.SetTrigger("sommersault");
        }
        else
        {
            boostTargetY = rb.position.y + boostHeight;   //To DO
        }
    }

    //public void startBoost() //-- Version 2
    //{
    //    if (respawner != null && respawner.isRespawning) return;   // ignore late animation events
    //    if (isBoosting) return;                                    // already boosting: same height every time

    //    rb.linearVelocity = Vector2.zero;                          // kill existing motion on a fresh boost only

    //    boostTargetY = rb.position.y + boostHeight;
    //    isBoosting = true;
    //    anim.SetTrigger("sommersault");
    //}

    //Triggered when Boost is true
    void boostUp()
    {
        // Peak speed. At 2x the average, a linear taper to zero still covers
        // boostHeight in about boostTime.
        currentPower = 1;

        boostVelocity = 2f * boostHeight / boostTime;

        // 1 at the start of the boost, 0 at the target
        float remaining = Mathf.Clamp01((boostTargetY - rb.position.y) / boostHeight);

        // Linear taper from full speed down to the end factor
        float speedScale = Mathf.Lerp(boostEndSpeedFactor, 1f, remaining);

        float dt = Time.fixedDeltaTime;
        float newY = Mathf.MoveTowards(rb.position.y, boostTargetY, boostVelocity * speedScale * dt);

        rb.linearVelocityY = (newY - rb.position.y) / dt;

        if (Mathf.Approximately(newY, boostTargetY))
        {
            rb.linearVelocityY = 0f;
            isBoosting = false;
        }

    }

    #endregion



    #region respawn functionality
    void recordHardPlaque(Collision2D col)
    {
        if ((gndChk.hardMask.value & (1 << col.gameObject.layer)) == 0) return;

        for (int i = 0; i < col.contactCount; i++)
        {
            if (col.GetContact(i).normal.y > 0.5f)   // landed on top, not a side or underside bump
            {
                teleportLocation = rb.position;
                return;
            }
        }
    }

    public void cancelActions()
    {
        isBoosting = false;
        isAttackOff();
        boostTargetY = rb.position.y;   // nothing stale left for MoveTowards to chase
        rb.gravityScale = defaultGravityScale;   // undo gravityOff/gravityOn if interrupted mid-twirl
        anim.ResetTrigger("regularAttack");
        anim.ResetTrigger("twirlingAttack");
        anim.ResetTrigger("shoot");
        anim.ResetTrigger("sommersault");
    }
    #endregion

    public void playHurt() => anim.SetTrigger("hurting");

    //deactivate ability to shoot
    


}
