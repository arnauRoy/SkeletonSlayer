using UnityEngine;

public class Movement : MonoBehaviour
{
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundRadius = 0.25f;
    [SerializeField] private LayerMask groundMask;

    [Header("Speeds")]
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float sprintSpeed = 7f;
    [SerializeField] private float jumpSpeed = 5f;

    [Header("Acceleration & Friction")]
    [SerializeField] private float groundAcceleration = 60f;//qué tan rápido arrancas desde parado o cambias de dirección en el suelo.
    [SerializeField] private float groundDeceleration = 50f;//s la fuerza con la que el personaje frena cuando sueltas las teclas de movimiento.
    [SerializeField] private float airAcceleration = 15f;//cuánto puedes corregir tu trayectoria en el aire (ej. esquivar un proyectil mientras saltas). Al ser bajo, no puedes dar giros bruscos en pleno vuelo.
    [SerializeField] private float airDeceleration = 5f;//Conserva el impulso de fuerza al saltar

    private bool onGround;

    public Vector3 Velocity => rb != null ? rb.linearVelocity : Vector3.zero;

    public void MoveEntity(float horizontal, float vertical, bool isSprinting, bool jumpRequested)
    {
        onGround = Physics.CheckSphere(groundCheck.position, groundRadius, groundMask);

        Vector3 direction = (transform.right * horizontal + transform.forward * vertical).normalized;
        float targetSpeed = isSprinting ? sprintSpeed : movementSpeed;
        Vector3 targetHorizontalVelocity = direction * targetSpeed;

        // 1. Aislamos la velocidad horizontal actual
        Vector3 currentHorizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        // 2. Elegimos el ritmo de cambio según si estamos en suelo o aire, y si aceleramos o frenamos
        bool hasInput = direction.sqrMagnitude > 0.01f;
        float rate;

        if (onGround)//aplicacmos acceleracion y desaceleracion segun si esta en el suelo o en el aire
        {
            rate = hasInput ? groundAcceleration : groundDeceleration;
        }
        else
        {
            rate = hasInput ? airAcceleration : airDeceleration;
        }

        // 3. Movemos gradualmente la velocidad actual hacia la deseada
        Vector3 newHorizontalVelocity = Vector3.MoveTowards(
            currentHorizontalVelocity,
            targetHorizontalVelocity,
            rate * Time.fixedDeltaTime
        );

        // 4. Salto y gravedad intactos en el eje Y
        float yVelocity = rb.linearVelocity.y;
        if (jumpRequested && onGround && yVelocity <= 0.1f)//comprobamos el salto y evitamos el doble input de salto
        {
            yVelocity = jumpSpeed;
        }

        rb.linearVelocity = new Vector3(
            newHorizontalVelocity.x,
            yVelocity,
            newHorizontalVelocity.z
        );
    }
}