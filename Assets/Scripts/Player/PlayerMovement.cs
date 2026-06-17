
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{

    [SerializeField] private Animator animator;
    [SerializeField] private PlayerSounds playerSounds;

    [Header("Звук движения слизня")]
    [SerializeField] private float slimeSoundInterval = 0.35f;
    [SerializeField] private float minimumMoveSpeed = 0.2f;

    private float _slimeSoundTimer;
    private bool _isActuallyGrounded;
    private bool _wasActuallyGrounded;
    private float _hitSoundCooldownTimer;
    private bool _isDead;

    public PlayerData Data;

    #region Переменные

    public Rigidbody2D RB { get; private set; }

    
    public bool IsFacingRight { get; private set; }
    public bool IsJumping { get; private set; } 
    public bool IsWallJumping { get; private set; }
    public bool IsSliding { get; private set; } 

    
    public float LastOnGroundTime { get; private set; }
    public float LastOnWallTime { get; private set; } 
    public float LastOnWallRightTime { get; private set; } 
    public float LastOnWallLeftTime { get; private set; }

    // Прыжок
    private bool _isJumpCut;
    private bool _isJumpFalling;

    // Прыжок от стены
    private float _wallJumpStartTime;
    private int _lastWallJumpDir;

    private Vector2 _moveInput; 
    public float LastPressedJumpTime { get; private set; }

    // Настройки в инспекторе
    [Header("Проверки")] [SerializeField] private Transform _groundCheckPoint;
    [SerializeField] private Vector2 _groundCheckSize = new Vector2(0.49f, 0.03f); 
    [Space(5)] [SerializeField] private Transform _frontWallCheckPoint; 
    [SerializeField] private Transform _backWallCheckPoint; 
    [SerializeField] private Vector2 _wallCheckSize = new Vector2(0.5f, 1f);

    [Header("Слои и теги")] [SerializeField]
    private LayerMask _groundLayer;

    #endregion

    private void Awake()
    {
        RB = GetComponent<Rigidbody2D>();

        if (playerSounds == null)
        {
            playerSounds = GetComponent<PlayerSounds>();
        }
    }

    private void Start()
    {
        SetGravityScale(Data.gravityScale);
        IsFacingRight = true;
    }

    private void Update()
    {
        #region ЗВУКИ
        if (_hitSoundCooldownTimer > 0f)
        {
            _hitSoundCooldownTimer -= Time.deltaTime;
        }
        #endregion

        #region ТАЙМЕРЫ

        LastOnGroundTime -= Time.deltaTime;
        LastOnWallTime -= Time.deltaTime;
        LastOnWallRightTime -= Time.deltaTime;
        LastOnWallLeftTime -= Time.deltaTime;

        LastPressedJumpTime -= Time.deltaTime;

        #endregion

        #region ОБРАБОТКА ВХОДА

        _moveInput.x = Input.GetAxisRaw("Horizontal");
        _moveInput.y = Input.GetAxisRaw("Vertical");

        UpdateSlimeMovementSound();

        animator.SetBool("isRunning", _moveInput.x != 0);
        animator.SetBool("isJumping", !IsSliding && LastOnGroundTime <= 0);
        animator.SetBool("isGrounded", LastOnGroundTime > 0);
        animator.SetBool("isSliding", IsSliding);

        if (_moveInput.x != 0)
            CheckDirectionToFace(_moveInput.x > 0);

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.J))
        {
            OnJumpInput();
        }

        if (Input.GetKeyUp(KeyCode.Space) || Input.GetKeyUp(KeyCode.C) || Input.GetKeyUp(KeyCode.J))
        {
            OnJumpUpInput();
        }

        #endregion

        #region ПРОВЕРКА СТОЛКНОВЕНИЯ

        if (!IsJumping)
        {
            // Проверка земли
            _isActuallyGrounded = Physics2D.OverlapBox(
                _groundCheckPoint.position,
                _groundCheckSize,
                0,
                _groundLayer
            );

            if (_isActuallyGrounded && !IsJumping)
            {
                LastOnGroundTime = Data.coyoteTime;
            }

            // Игрок только что коснулся земли
            if (_isActuallyGrounded && !_wasActuallyGrounded && RB.linearVelocity.y <= 0.1f)
            {
                playerSounds?.PlayLand();
            }

            _wasActuallyGrounded = _isActuallyGrounded;

            // Проверка правой стены
            if (((Physics2D.OverlapBox(_frontWallCheckPoint.position, _wallCheckSize, 0, _groundLayer) && IsFacingRight)
                 || (Physics2D.OverlapBox(_backWallCheckPoint.position, _wallCheckSize, 0, _groundLayer) &&
                     !IsFacingRight)) && !IsWallJumping)
                LastOnWallRightTime = Data.coyoteTime;

            // Проверка левой стены
            if (((Physics2D.OverlapBox(_frontWallCheckPoint.position, _wallCheckSize, 0, _groundLayer) &&
                  !IsFacingRight)
                 || (Physics2D.OverlapBox(_backWallCheckPoint.position, _wallCheckSize, 0, _groundLayer) &&
                     IsFacingRight)) && !IsWallJumping)
                LastOnWallLeftTime = Data.coyoteTime;

            // Две проверки необходимы для обеих стен, так как при каждом повороте точки проверки стены меняются местами
            LastOnWallTime = Mathf.Max(LastOnWallLeftTime, LastOnWallRightTime);
        }

        #endregion

        #region ПРОВЕРКА ПРЫЖКА

        if (IsJumping && RB.linearVelocity.y < 0)
        {
            IsJumping = false;

            if (!IsWallJumping)
                _isJumpFalling = true;
        }

        if (IsWallJumping && Time.time - _wallJumpStartTime > Data.wallJumpTime)
        {
            IsWallJumping = false;
        }

        if (LastOnGroundTime > 0 && !IsJumping && !IsWallJumping)
        {
            _isJumpCut = false;

            if (!IsJumping)
                _isJumpFalling = false;
        }

        // Прыжок
        if (CanJump() && LastPressedJumpTime > 0)
        {
            IsJumping = true;
            IsWallJumping = false;
            _isJumpCut = false;
            _isJumpFalling = false;
            Jump();
        }
        // Прыжок от стены
        else if (CanWallJump() && LastPressedJumpTime > 0)
        {
            IsWallJumping = true;
            IsJumping = false;
            _isJumpCut = false;
            _isJumpFalling = false;
            _wallJumpStartTime = Time.time;
            _lastWallJumpDir = (LastOnWallRightTime > 0) ? -1 : 1;

            WallJump(_lastWallJumpDir);
        }

        #endregion

        #region ПРОВЕРКА СКОЛЬЖЕНИЯ

        if (CanSlide() &&
            ((LastOnWallLeftTime > 0 && _moveInput.x < 0) || (LastOnWallRightTime > 0 && _moveInput.x > 0)))
            IsSliding = true;
        else
            IsSliding = false;

        #endregion

        #region ГРАВИТАЦИЯ

        // Большая гравитация
        if (IsSliding)
        {
            SetGravityScale(0);
        }
        else if (RB.linearVelocity.y < 0 && _moveInput.y < 0)
        {
            // Гораздо большая гравитация при удержании вниз
            SetGravityScale(Data.gravityScale * Data.fastFallGravityMult);
            // Ограничение максимальной скорости падения
            RB.linearVelocity = new Vector2(RB.linearVelocity.x, Mathf.Max(RB.linearVelocity.y, -Data.maxFastFallSpeed));
        }
        else if (_isJumpCut)
        {
            // Большая гравитация, если отпущена кнопка прыжка
            SetGravityScale(Data.gravityScale * Data.jumpCutGravityMult);
            RB.linearVelocity = new Vector2(RB.linearVelocity.x, Mathf.Max(RB.linearVelocity.y, -Data.maxFallSpeed));
        }
        else if ((IsJumping || IsWallJumping || _isJumpFalling) &&
                 Mathf.Abs(RB.linearVelocity.y) < Data.jumpHangTimeThreshold)
        {
            // Меньшая гравитация при приближении к вершине прыжка
            SetGravityScale(Data.gravityScale * Data.jumpHangGravityMult);
        }
        else if (RB.linearVelocity.y < 0)
        {
            // Большая гравитация, если выполняется падение
            SetGravityScale(Data.gravityScale * Data.fallGravityMult);
            // Ограничивает максимальную скорость падения, чтобы при падении на большие расстояния не набирать чрезмерно высокую скорость
            RB.linearVelocity = new Vector2(RB.linearVelocity.x, Mathf.Max(RB.linearVelocity.y, -Data.maxFallSpeed));
        }
        else
        {
            // Обычная гравитация, если игрок стоит на платформе или движется вверх
            SetGravityScale(Data.gravityScale);
        }

        UpdateAnimation();

        #endregion
    }

    private void UpdateSlimeMovementSound()
    {
        bool isMoving =
            Mathf.Abs(_moveInput.x) > 0.01f &&
            Mathf.Abs(RB.linearVelocity.x) > minimumMoveSpeed;

        bool isGrounded = LastOnGroundTime > 0;

        if (isMoving && isGrounded)
        {
            _slimeSoundTimer -= Time.deltaTime;

            if (_slimeSoundTimer <= 0f)
            {
                playerSounds?.PlaySlimeMove();
                _slimeSoundTimer = slimeSoundInterval;
            }
        }
        else
        {
            _slimeSoundTimer = 0f;
        }
    }

    private void UpdateAnimation()
    {
        animator.SetFloat("Speed", Mathf.Abs(_moveInput.x));
        animator.SetFloat("YVelocity", RB.linearVelocity.y);

        animator.SetBool("IsGrounded", LastOnGroundTime > 0);
        animator.SetBool("IsJumping", IsJumping);
        animator.SetBool("IsFalling", RB.linearVelocity.y < -0.1f && LastOnGroundTime <= 0);
        animator.SetBool("IsSliding", IsSliding);
    }


    private void FixedUpdate()
    {
        // Обработка бега
        if (IsWallJumping)
            Run(Data.wallJumpRunLerp);
        else
            Run(1);

        // Обработка скольжения
        if (IsSliding)
            Slide();
    }

    #region INPUT CALLBACKS

    public void OnJumpInput()
    {
        LastPressedJumpTime = Data.jumpInputBufferTime;
    }

    public void OnJumpUpInput()
    {
        if (CanJumpCut() || CanWallJumpCut())
            _isJumpCut = true;
    }

    #endregion

    #region GENERAL METHODS

    public void SetGravityScale(float scale)
    {
        RB.gravityScale = scale;
    }

    #endregion

// МЕТОДЫ ДВИЖЕНИЯ

    #region RUN METHODS

    private void Run(float lerpAmount)
    {
     
        float targetSpeed = _moveInput.x * Data.runMaxSpeed;
        
        targetSpeed = Mathf.Lerp(RB.linearVelocity.x, targetSpeed, lerpAmount);

        #region Вычисление AccelRate

        float accelRate;

        if (LastOnGroundTime > 0)
            accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? Data.runAccelAmount : Data.runDeccelAmount;
        else
            accelRate = (Mathf.Abs(targetSpeed) > 0.01f)
                ? Data.runAccelAmount * Data.accelInAir
                : Data.runDeccelAmount * Data.deccelInAir;

        #endregion

        #region Добавление бонусного ускорения в вершине прыжка

        if ((IsJumping || IsWallJumping || _isJumpFalling) && Mathf.Abs(RB.linearVelocity.y) < Data.jumpHangTimeThreshold)
        {
            accelRate *= Data.jumpHangAccelerationMult;
            targetSpeed *= Data.jumpHangMaxSpeedMult;
        }

        #endregion

        #region Сохранение импульса

      
        if (Data.doConserveMomentum && Mathf.Abs(RB.linearVelocity.x) > Mathf.Abs(targetSpeed) &&
            Mathf.Sign(RB.linearVelocity.x) == Mathf.Sign(targetSpeed) && Mathf.Abs(targetSpeed) > 0.01f &&
            LastOnGroundTime < 0)
        {
            accelRate = 0;
        }
        

            #endregion


            float speedDif = targetSpeed - RB.linearVelocity.x;


        float movement = speedDif * accelRate;

        RB.AddForce(movement * Vector2.right, ForceMode2D.Force);

    }

    private void Turn()
    {
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;

        IsFacingRight = !IsFacingRight;
    }

    #endregion

    #region JUMP METHODS

    private void Jump()
    { 
        LastPressedJumpTime = 0;
        LastOnGroundTime = 0;

        playerSounds?.PlayJump();

        #region Выполнение прыжка

        float force = Data.jumpForce;
        if (RB.linearVelocity.y < 0)
            force -= RB.linearVelocity.y;

        RB.AddForce(Vector2.up * force, ForceMode2D.Impulse);

        #endregion
    }

    private void WallJump(int dir)
    {
        LastPressedJumpTime = 0;
        LastOnGroundTime = 0;
        LastOnWallRightTime = 0;
        LastOnWallLeftTime = 0;

        playerSounds?.PlayWallJump();

        #region Выполнение Wall Jump

        Vector2 force = new Vector2(Data.wallJumpForce.x, Data.wallJumpForce.y);
        force.x *= dir; // прикладываем силу в противоположном направлении от стены

        if (Mathf.Sign(RB.linearVelocity.x) != Mathf.Sign(force.x))
            force.x -= RB.linearVelocity.x;

        if (RB.linearVelocity.y <
            0) // проверяем, падает ли игрок, если да, вычитаем velocity.y (противодействие силе гравитации). Это гарантирует, что игрок всегда достигает нашей желаемой силы прыжка или больше
            force.y -= RB.linearVelocity.y;

        // В отличие от бега, мы хотим использовать режим Impulse.
        // Режим по умолчанию применит силу мгновенно, игнорируя массу.
        RB.AddForce(force, ForceMode2D.Impulse);

        #endregion
    }

    #endregion

    #region OTHER MOVEMENT METHODS

    private void Slide()
    {
        float speedDif = Data.slideSpeed - RB.linearVelocity.y;
        float movement = speedDif * Data.slideAccel;
     
        movement = Mathf.Clamp(movement, -Mathf.Abs(speedDif) * (1 / Time.fixedDeltaTime),
            Mathf.Abs(speedDif) * (1 / Time.fixedDeltaTime));

        RB.AddForce(movement * Vector2.up);
    }

    #endregion


    #region CHECK METHODS

    public void CheckDirectionToFace(bool isMovingRight)
    {
        if (isMovingRight != IsFacingRight)
            Turn();
    }

    private bool CanJump()
    {
        return LastOnGroundTime > 0 && !IsJumping;
    }

    private bool CanWallJump()
    {
        return LastPressedJumpTime > 0 && LastOnWallTime > 0 && LastOnGroundTime <= 0 && (!IsWallJumping ||
            (LastOnWallRightTime > 0 && _lastWallJumpDir == 1) || (LastOnWallLeftTime > 0 && _lastWallJumpDir == -1));
    }

    private bool CanJumpCut()
    {
        return IsJumping && RB.linearVelocity.y > 0;
    }

    private bool CanWallJumpCut()
    {
        return IsWallJumping && RB.linearVelocity.y > 0;
    }

    public bool CanSlide()
    {
        if (LastOnWallTime > 0 && !IsJumping && !IsWallJumping && LastOnGroundTime <= 0)
            return true;
        else
            return false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            playerSounds?.PlayDeath();
            DeathFade.Instance.StartDeath();
        }
    }


    #endregion


    #region EDITOR METHODS

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(_groundCheckPoint.position, _groundCheckSize);
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(_frontWallCheckPoint.position, _wallCheckSize);
        Gizmos.DrawWireCube(_backWallCheckPoint.position, _wallCheckSize);
    }

    #endregion
}