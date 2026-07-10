using UnityEngine;

// Controlador en primera persona hecho desde cero (Fase 0).
// Movimiento con CharacterController, mouse look, sprint con estamina,
// salto con "coyote time" y headbob procedural en la cámara.
[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("Movimiento")]
    public float walkSpeed = 4f;
    public float sprintSpeed = 6.5f;
    public float acceleration = 14f;    // qué tan rápido alcanza la velocidad objetivo
    public float gravity = -22f;        // más fuerte que -9.81 = salto menos flotante
    public float jumpHeight = 1.1f;
    public float coyoteTime = 0.15f;    // margen para saltar justo después de pisar un borde

    [Header("Cámara")]
    public Transform cameraHolder;      // hijo que contiene la Camera
    public float mouseSensitivity = 2f;
    public float pitchLimit = 85f;

    [Header("Headbob")]
    public float bobFrequency = 8f;
    public float bobAmplitude = 0.045f;
    public float bobSprintMultiplier = 1.35f;

    CharacterController cc;
    PlayerStamina stamina;
    Vector3 verticalVelocity;
    Vector3 currentPlanar;      // velocidad horizontal suavizada
    float pitch;
    float lastGroundedTime;
    float bobTimer;
    float landingDip;           // hundimiento de cámara al aterrizar
    bool wasGrounded;
    Vector3 camBasePos;

    public bool IsSprinting { get; private set; }

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        stamina = GetComponent<PlayerStamina>();
        if (cameraHolder == null && transform.childCount > 0)
            cameraHolder = transform.GetChild(0);
        camBasePos = cameraHolder.localPosition;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.PlayerDead) return;
        Look();
        Move();
        HeadBob();
    }

    void Look()
    {
        float mx = Input.GetAxis("Mouse X") * mouseSensitivity;
        float my = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(0f, mx, 0f);                      // yaw en el cuerpo
        pitch = Mathf.Clamp(pitch - my, -pitchLimit, pitchLimit);
        cameraHolder.localRotation = Quaternion.Euler(pitch, 0f, 0f); // pitch en la cámara
    }

    void Move()
    {
        bool grounded = cc.isGrounded;
        if (grounded) lastGroundedTime = Time.time;

        // Pequeño golpe de cámara al aterrizar de una caída
        if (grounded && !wasGrounded && verticalVelocity.y < -6f) landingDip = 0.12f;
        wasGrounded = grounded;

        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        Vector3 wishDir = (transform.right * input.x + transform.forward * input.y).normalized;

        IsSprinting = Input.GetKey(KeyCode.LeftShift) && input.y > 0.1f
                      && stamina != null && stamina.CanSprint;
        if (IsSprinting) stamina.ConsumeSprint(Time.deltaTime);

        float targetSpeed = IsSprinting ? sprintSpeed : walkSpeed;
        currentPlanar = Vector3.Lerp(currentPlanar, wishDir * targetSpeed, acceleration * Time.deltaTime);

        if (grounded && verticalVelocity.y < 0f) verticalVelocity.y = -2f; // pegado al suelo

        if (Input.GetKeyDown(KeyCode.Space) && Time.time - lastGroundedTime <= coyoteTime)
        {
            verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            lastGroundedTime = -999f; // evita doble salto dentro de la ventana coyote
        }

        verticalVelocity.y += gravity * Time.deltaTime;
        cc.Move((currentPlanar + verticalVelocity) * Time.deltaTime);
    }

    void HeadBob()
    {
        float speedFactor = currentPlanar.magnitude / walkSpeed;
        bool moving = cc.isGrounded && speedFactor > 0.15f;

        if (moving)
        {
            float freq = bobFrequency * (IsSprinting ? bobSprintMultiplier : 1f);
            bobTimer += Time.deltaTime * freq;
        }

        float amp = bobAmplitude * Mathf.Clamp01(speedFactor);
        Vector3 bob = moving
            ? new Vector3(Mathf.Cos(bobTimer * 0.5f) * amp * 0.6f, Mathf.Sin(bobTimer) * amp, 0f)
            : Vector3.zero;

        landingDip = Mathf.Lerp(landingDip, 0f, 8f * Time.deltaTime);
        Vector3 target = camBasePos + bob + Vector3.down * landingDip;
        cameraHolder.localPosition = Vector3.Lerp(cameraHolder.localPosition, target, 12f * Time.deltaTime);
    }

    // Retroceso de cámara al conectar un golpe (lo llama PlayerCombat).
    public void AddKick(float degrees)
    {
        pitch = Mathf.Clamp(pitch - degrees, -pitchLimit, pitchLimit);
    }
}
