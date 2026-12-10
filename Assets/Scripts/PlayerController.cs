using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed;
    public float jumpForce;
    public Transform groundCheck;
    public float groundRadius;
    public LayerMask groundLayer;
    public AudioClip jumpSound;

    Rigidbody2D rb;
    SpriteRenderer sr;
    Animator anim;
    Health health;
    float keyboardMove, touchMove;
    bool keyboardDirectionHeld;
    bool touchActive;
    bool isGrounded, wasGrounded;
    public Vector3 SafePosition { get; private set; }
    float airTime, lowestAirVelocity;
    bool CanAct => isActiveAndEnabled && Time.timeScale > 0f && (ReleaseAds.Instance == null || !ReleaseAds.Instance.Fullscreen) &&
                   (health == null || health.CurrentHp > 0);
    float Move
    {
        get
        {
            // A keyboard key also overrides a joystick stuck at its centre.
            if(keyboardDirectionHeld) return keyboardMove;
            if(touchActive) return touchMove;
            Gamepad pad=Gamepad.current;
            if(pad==null) return 0;
            float stick=pad.leftStick.ReadValue().x;
            return Mathf.Clamp(stick!=0?stick:pad.dpad.ReadValue().x,-1,1);
        }
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        PlayerStats stats=GameCatalog.Current.player;
        moveSpeed=stats.moveSpeed; jumpForce=stats.jumpVelocity; groundRadius=stats.groundRadius;
        rb.gravityScale=stats.gravityScale;
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();
        health = GetComponent<Health>();
        SafePosition = transform.position;
    }
    void Update()
    {
        PollPhysicalInput();
        CheckGround();
        if (isGrounded) SafePosition = transform.position;
        TrackLanding();
        float move = CanAct ? Move : 0f;
        if (sr != null && Mathf.Abs(move) > 0.1f) sr.flipX = move < 0f;
        if (anim != null && anim.runtimeAnimatorController != null)
        {
            anim.SetFloat("Speed", Mathf.Abs(move));
            anim.SetBool("Grounded", isGrounded);
        }
    }
    void CheckGround()
    {
        // Passing upward through a one-way platform must not count as landing.
        isGrounded = rb != null && rb.linearVelocity.y <= GameCatalog.Current.player.groundedVelocityLimit && groundCheck != null &&
            Physics2D.OverlapCircle(groundCheck.position, groundRadius, groundLayer) != null;
    }
    void TrackLanding()
    {
        if(!CanAct || rb==null) return;
        if(!isGrounded)
        {
            airTime+=Time.deltaTime;
            lowestAirVelocity=Mathf.Min(lowestAirVelocity,rb.linearVelocity.y);
        }
        else
        {
            JuiceTuning fx=JuiceSystem.Tuning;
            if(!wasGrounded && fx!=null && airTime>=fx.landingMinAirTime && lowestAirVelocity<=-fx.landingMinFallSpeed)
                JuiceSystem.Emit(JuiceEvent.Landing,groundCheck!=null?groundCheck.position:transform.position);
            airTime=0;lowestAirVelocity=0;
        }
        wasGrounded=isGrounded;
    }
    void FixedUpdate()
    {
        if (rb != null)
            rb.linearVelocity = new Vector2((CanAct ? Move : 0f) * moveSpeed, rb.linearVelocity.y);
    }
    void PollPhysicalInput()
    {
        keyboardMove=0; keyboardDirectionHeld=false;
        if(!CanAct) return;
        Keyboard keyboard=Keyboard.current;
        if(keyboard!=null)
        {
            bool left=keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed;
            bool right=keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed;
            keyboardDirectionHeld=left || right;
            keyboardMove=(right?1f:0f)-(left?1f:0f);
            if(keyboard.spaceKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame ||
               keyboard.upArrowKey.wasPressedThisFrame) TryJump();
        }
        Gamepad pad=Gamepad.current;
        if(pad!=null && pad.buttonSouth.wasPressedThisFrame) TryJump();
    }
    // Retain serialized SendMessage targets, but poll physical devices once.
    // This avoids dependence on PlayerInput pairing and duplicate jump callbacks.
    public void OnMove(InputValue value) { }
    public void OnJump(InputValue value) { }
    public void SetTouchMove(float value, bool active)
    {
        // A 50 ms hit stop must not discard a held thumb's input.
        bool accept=isActiveAndEnabled && (health==null || health.CurrentHp>0) &&
                    (JuiceClock.Instance==null || !JuiceClock.Instance.Blocked);
        touchMove = accept ? Mathf.Clamp(value, -1f, 1f) : 0f;
        touchActive = active && accept;
    }
    public void TryJump()
    {
        if (!CanAct || rb == null) return;
        CheckGround();
        if (!isGrounded) return;
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        Sfx.Play(SoundEvent.Jump);
        JuiceSystem.Emit(JuiceEvent.Jump,groundCheck!=null?groundCheck.position:transform.position);
    }
    public void ResetInput()
    {
        keyboardMove = touchMove = 0f;
        touchActive = false;
        keyboardDirectionHeld=false;
        if (rb != null) rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
    }
    void OnDisable() { ResetInput(); }
    void OnApplicationFocus(bool focused) { if (!focused) ResetInput(); }
    void OnApplicationPause(bool paused) { if (paused) ResetInput(); }
}
