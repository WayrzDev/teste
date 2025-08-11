using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    public CharacterController CharacterController;
    public Transform Orientation;

    [Header("Movement Settings")]
    public float AirControlMultiplier = 0.5f;
    public float CurrentMoveSpeed { get; private set; }
    public float hitGroundCooldown = 0.2f;
    private float hitGroundCooldownTimer;

    [Header("Speed Control")]
    public float walkSpeed;
    public float walkAcceleration;
    public float walkDecceleration;
    public float runSpeed;
    public float runAcceleration;
    public float runDecceleration;
    public float crouchSpeed;
    public float crouchAcceleration;
    public float crouchDecceleration;

    [Header("Real Speed")]
    public float moveSpeed; // velocidade real usada para movimento
    public float desiredMoveSpeed; // velocidade alvo
    public float maxSpeed;
    public float moveAcceleration;
    public float moveDecceleration;
    private Vector3 currentHorizontalVelocity = Vector3.zero;

    [Header("Jump Settings")]
    public float JumpForce = 5f;
    public float JumpCooldown = 0.2f;
    public float Gravity = -9.81f;

    [Header("Slope Settings")]
    [Tooltip("Ângulo máximo de subida em graus")]
    public float maxSlopeAngle = 45f;
    [Tooltip("Força extra para evitar que o jogador escorregue em rampas")]
    public float slopeForce = 5f;
    [Tooltip("Distância extra para detecção de slopes")]
    public float slopeRayExtraDistance = 0.5f;

    private RaycastHit _slopeHit;
    private bool _isOnSlope;

    public bool IsOnSlope => _isOnSlope;
    public float CurrentSlopeAngle { get; private set; }

    [Header("Ground Check")]
    public float GroundCheckRadius = 0.25f;
    public LayerMask GroundMask;

    // States
    public WalkState WalkState { get; private set; }
    public RunState RunState { get; private set; }
    public JumpState JumpState { get; private set; }
    public InAirState InAirState { get; private set; }
    public CrouchState CrouchState { get; private set; }
    public IdleState IdleState { get; private set; }

    public PlayerStateMachine StateMachine { get; private set; }
    public Vector3 Velocity { get; internal set; }
    public bool IsGrounded { get; private set; }
    public PlayerInputData InputData { get; private set; }

    private float _lastJumpTime;

    private void Awake()
    {
        CharacterController = GetComponent<CharacterController>();
        StateMachine = new PlayerStateMachine(this);
        InputData = new PlayerInputData();

        InitializeStates();
    }

    private void InitializeStates()
    {
        WalkState = new WalkState(StateMachine, this);
        RunState = new RunState(StateMachine, this);
        JumpState = new JumpState(StateMachine, this);
        InAirState = new InAirState(StateMachine, this);
        CrouchState = new CrouchState(StateMachine, this);
        IdleState = new IdleState(StateMachine, this);
    }

    private void Start()
    {
        StateMachine.Initialize(IdleState);
        CurrentMoveSpeed = moveSpeed;
    }

    private void Update()
{
    ReadInput();

    UpdateGroundCheck();
    UpdateSlopeDetection();
    // controla manutenção de velocidade no chão
    if (IsGrounded)
    {
        if (hitGroundCooldownTimer > 0)
            hitGroundCooldownTimer -= Time.deltaTime;
    }
    else
    {
        hitGroundCooldownTimer = hitGroundCooldown; // reseta quando sai do chão
    }


    StateMachine.CurrentState.HandleInput();
    StateMachine.CurrentState.LogicUpdate();

    ApplyGravity();
    StateMachine.CurrentState.PhysicsUpdate();

}

private void ReadInput()
{
    InputData.Move = new Vector2(
        Input.GetAxisRaw("Horizontal"),
        Input.GetAxisRaw("Vertical")
    );

    InputData.Jump = Input.GetButton("Jump");
    InputData.Crouch = Input.GetButton("Crouch");
    InputData.Run = Input.GetKey(KeyCode.LeftShift);
}

  public void Move(Vector2 input)
{
    Vector3 moveDirection = Orientation.forward * input.y + Orientation.right * input.x;
    
    if (moveDirection.sqrMagnitude > 0.01f)
        moveDirection.Normalize();

    if (_isOnSlope)
    {
        moveDirection = GetSlopeMoveDirection(moveDirection);
    }

    // Ajusta moveSpeed com Lerp (como você já tem)
    if (input.sqrMagnitude > 0.01f)
    {
        moveSpeed = Mathf.Lerp(moveSpeed, desiredMoveSpeed, moveAcceleration * Time.deltaTime);
    }
    else
    {
        moveSpeed = Mathf.Lerp(moveSpeed, 0f, moveDecceleration * Time.deltaTime);
    }

    // Calcula velocidade alvo
    Vector3 targetVelocity = moveDirection * moveSpeed;

    // Interpola suavemente a velocidade horizontal atual para a alvo
    currentHorizontalVelocity = Vector3.Lerp(currentHorizontalVelocity, targetVelocity, 10f * Time.deltaTime);

    // Aplica a velocidade horizontal suavizada junto com a vertical atual (gravidade/pulo)
    Velocity = new Vector3(currentHorizontalVelocity.x, Velocity.y, currentHorizontalVelocity.z);

    CharacterController.Move(Velocity * Time.deltaTime);
    ApplySlopeForce();
}

   public void Jump()
{
    if (CanJump())
    {
        Vector3 jumpDirection = Vector3.up;

        // Se estiver na rampa, ajustar o vetor do pulo para a normal da rampa
        if (_isOnSlope)
        {
            // Combina normal da rampa com vertical para não perder altura
            jumpDirection = (Vector3.up + _slopeHit.normal).normalized;
        }
        else
        {
            jumpDirection = Vector3.up;
        }


        // Aplica o impulso do pulo na direção ajustada
        Velocity = new Vector3(Velocity.x, 0, Velocity.z) + jumpDirection * Mathf.Sqrt(JumpForce * -2f * Gravity);

        _lastJumpTime = Time.time;
    }
}


    public bool CanJump()
    {
        return IsGrounded && Time.time - _lastJumpTime > JumpCooldown;
    }

  private void ApplyGravity()
{
    if (IsGrounded && Velocity.y < 0 && Time.time - _lastJumpTime > 0.1f)
    {
        Vector3 vel = Velocity;
        vel.y = -2f;

        if (_isOnSlope && Velocity.y <= 0f)
        {
            vel.y -= slopeForce * Mathf.Sin(CurrentSlopeAngle * Mathf.Deg2Rad);
        }

        Velocity = vel;
    }
    else
    {
        Velocity += Vector3.up * Gravity * Time.deltaTime;
    }
}



    private void UpdateGroundCheck()
{
    Vector3 groundCheckPos = transform.position 
                             + CharacterController.center 
                             - Vector3.up * (CharacterController.height / 2f - CharacterController.skinWidth + 0.05f);
    IsGrounded = Physics.CheckSphere(groundCheckPos, GroundCheckRadius, GroundMask);
}


    private void UpdateSlopeDetection()
{
    Vector3 origin = transform.position + Vector3.up * 0.1f;
    float rayDistance = CharacterController.height / 2 * 1.5f + slopeRayExtraDistance;
    
    if (Physics.Raycast(origin, Vector3.down, out _slopeHit, rayDistance, GroundMask))
    {
        CurrentSlopeAngle = Vector3.Angle(_slopeHit.normal, Vector3.up);
        _isOnSlope = CurrentSlopeAngle > 0f && CurrentSlopeAngle <= maxSlopeAngle;
    }
    else
    {
        _isOnSlope = false;
        CurrentSlopeAngle = 0f;
    }
}

private Vector3 GetSlopeMoveDirection(Vector3 moveDirection)
{
    return Vector3.ProjectOnPlane(moveDirection, _slopeHit.normal).normalized;
}

private void ApplySlopeForce()
{
    if (_isOnSlope && IsGrounded && Velocity.y <= 0f)
    {
        float horizontalSpeed = new Vector3(Velocity.x, 0, Velocity.z).magnitude;
        CharacterController.Move(Vector3.down *
            CharacterController.height / 2 *
            slopeForce *
            Mathf.Sin(CurrentSlopeAngle * Mathf.Deg2Rad) *
            horizontalSpeed *
            Time.deltaTime);
    }
    // não aplicar se estiver pulando para não reduzir o impulso
}



}