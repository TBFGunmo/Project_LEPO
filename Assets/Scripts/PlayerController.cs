using Unity.Netcode;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(InputReader))]

public class Player : NetworkBehaviour
{
    public static Player LocalInstance { get; private set; }
    public InputReader input { get; private set; }
    private Rigidbody rb;

    [Header("Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private AudioListener audioListener;

    private void Awake()
    {
        input = GetComponent<InputReader>();
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true; 
    }

    public override void OnNetworkSpawn()
    {
        if (IsOwner)
        {
            LocalInstance = this;
            input.enabled = true;
            if (audioListener != null) audioListener.enabled = true;
        }
        else
        {
            input.enabled = false;
            if (audioListener != null) audioListener.enabled = false;
        }
    }

    private void Update()
    {
        if (!IsOwner) return;

        Vector3 dir = new Vector3(input.MoveValue.x, 0f, input.MoveValue.y).normalized;
        rb.linearVelocity = new Vector3(dir.x * moveSpeed, rb.linearVelocity.y, dir.z * moveSpeed);

        if (input.MoveValue.x > 0.01f)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
        }    
           
        else if (input.MoveValue.x < -0.01f)
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
        }
           
    }
}
