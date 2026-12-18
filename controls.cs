using UnityEngine;
using System.Collections;
public class BirdMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float jumpForce = 5f;
    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 2f;
    public float maximumVelocity = 10f;

    [Header("Rotation Settings")]
    public float rotationSpeed = 5f;
    public float maximumUpRotation = 25f;
    public float maximumDownRotation = -90f;

    [Header("Game Settings")]
    public bool canMove = true;
    public bool gameStarted = false;
    public bool isDead = false;

    [Header("Input Settings")]
    public KeyCode jumpKey = KeyCode.Space;
    public bool allowMouseInput = true;

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip jumpSound;
    public AudioClip deathSound;

    [Header("Animation Settings")]
    public Animator birdAnimator;
    public string flapAnimation = "Flap";
    private Rigidbody2D rb;
    private Collider2D birdCollider;
    private Transform birdTransform;
    private float currentVelocity;
    private float targetRotation;
    private bool jumpRequested;
    private bool initialized;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        birdCollider = GetComponent<Collider2D>();
        birdTransform = transform;

        InitializeBird();
    }
    void Start()
    {
        SetupPhysics();
        ResetBirdState();

        Debug.Log("Bird Movement System Initialized");
    }
    void InitializeBird()
    {
        if (rb == null)
        {
            Debug.LogError("Rigidbody2D is missing!");
            enabled = false;
            return;
        }
        initialized = true;
    }
    void SetupPhysics()
    {
        rb.gravityScale = 1.5f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }
    void ResetBirdState()
    {
        isDead = false;
        gameStarted = false;
        canMove = true;
        jumpRequested = false;
        targetRotation = 0f;
    }
    void Update()
    {
        if (!initialized || isDead)
            return;

        HandlePlayerInput();
        UpdateBirdRotation();
        UpdateAnimation();
    }
    void HandlePlayerInput()
    {
        if (!canMove)
            return;

        bool keyboardInput =
            Input.GetKeyDown(jumpKey);

        bool mouseInput =
            allowMouseInput &&
            Input.GetMouseButtonDown(0);

    if (keyboardInput || mouseInput)
    {
    jumpRequested = true;
   }
    }
    void FixedUpdate()
    {
        if (!initialized || isDead)
            return;
        HandleJumpPhysics();
        ApplyGravityControl();
        LimitVelocity();
    }
    void HandleJumpPhysics()
    {
        if (!jumpRequested)
            return;

        jumpRequested = false;

        PerformJump();
    }
    void PerformJump()
    {
        gameStarted = true;

        rb.velocity = Vector2.up * jumpForce;

        targetRotation = maximumUpRotation;

        PlayJumpSound();

        TriggerFlapAnimation();
    }
    void ApplyGravityControl()
    {
        if (rb.velocity.y < 0)
        {
            rb.gravityScale = fallMultiplier;
        }
        else if (rb.velocity.y > 0)
        {
            rb.gravityScale = lowJumpMultiplier;
        }
    }
    void LimitVelocity()
    {
        currentVelocity = rb.velocity.y;

        if (currentVelocity > maximumVelocity)
        {
            rb.velocity = new Vector2(
                rb.velocity.x,
                maximumVelocity    );
   }
    }
    void UpdateBirdRotation()
    {
    if (rb.velocity.y > 0)
   {
    targetRotation = maximumUpRotation;
    }
    else
   {
    targetRotation = maximumDownRotation;
    }
        float smoothRotation = Mathf.LerpAngle(
            birdTransform.eulerAngles.z,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );

    birdTransform.rotation =
    Quaternion.Euler(0f, 0f, smoothRotation);
    }
    void UpdateAnimation()
    {
        if (birdAnimator == null)
            return;

        birdAnimator.SetFloat(
            "VerticalSpeed",
            rb.velocity.y
        );
    }
        void TriggerFlapAnimation()
    {
        if (birdAnimator != null)
        {
      birdAnimator.SetTrigger(flapAnimation);
      }
    }
    void PlayJumpSound()
    {
    if (audioSource == null)
    return;
    if (jumpSound == null)
    return;
    audioSource.PlayOneShot(jumpSound);
    }
    void PlayDeathSound()
    {
      if (audioSource == null)
      return;

      if (deathSound == null)
            return;

        audioSource.PlayOneShot(deathSound);
    }    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead)
            return;
        if (collision.gameObject.CompareTag("Pipe") ||
            collision.gameObject.CompareTag("Ground"))
        {HandleBirdDeath();}
    }
   void HandleBirdDeath()
    {
        isDead = true;
        canMove = false;
        jumpRequested = false;
        PlayDeathSound();
        Debug.Log("Bird has collided with an obstacle!");
      if (birdCollider != null)
        {
            birdCollider.enabled = true;
        }
    }
    public void EnableMovement()
    {
        if (isDead)
            return;
        canMove = true;
    }

    public void DisableMovement()
    {
        canMove = false;
    }

    public void RestartBird()
    {
        rb.velocity = Vector2.zero;
        ResetBirdState(); birdTransform.rotation = Quaternion.identity;
    } 
    public bool IsBirdDead()
    {
        return isDead;
    }
    public bool HasGameStarted()
    {
        return gameStarted;
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;

        Gizmos.DrawRay(
        transform.position,Vector3.up * 1.5f
        );
    }
    void OnValidate()
    {
        jumpForce = Mathf.Max(0f, jumpForce);
        maximumVelocity = Mathf.Max(0f, maximumVelocity);
        rotationSpeed = Mathf.Max(0f, rotationSpeed);
   }
}                          

     