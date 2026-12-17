using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;

    //timer
    //private float interval = 1f / 30f;
    private float timer = 0f;
    bool jumpQueued = false;
    float localVelY = 0f;

    //public Collider collider;
    public Rigidbody rb;

    public Vector3 aimDir = Vector3.forward;

    // Lab 9: Client-side prediction & reconciliation
    int m_nextInput = 0;
    readonly List<NetInput> m_pending = new List<NetInput>();
    public int PendingInputs => m_pending.Count;

    private void Start()
    {
        //collider = GetComponent<Collider>();
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        //only send player info on timer to avoid sending too many packages

        if (Input.GetButtonDown("Jump"))
        {
            jumpQueued = true;

            //SendPlayerInput(true);
        }

        timer += Time.deltaTime;
        if (timer >= GameMovement.tick)
        {
            SendPlayerInput(false);
            timer -= GameMovement.tick;
        }
    }



    void SendPlayerInput(bool sendJump)
    {
        //get input axis
        float horizontal = Input.GetAxisRaw("Horizontal"); // A (-1) | D (+1)
        float vertical = Input.GetAxisRaw("Vertical"); // S (-1) | W (+1)

        //get camera yaw (to know what "forward" is)
        float yawRotation;
        if (cameraTransform != null) yawRotation = cameraTransform.eulerAngles.y;
        else yawRotation = transform.eulerAngles.y; //if no camera -> get transform to avoid errors
        Vector2 mousePos = Pointer.current.position.value;
        Ray ray = cameraTransform.gameObject.GetComponent<Camera>().ScreenPointToRay(mousePos);


        NetInput input = new NetInput
        {
            number = m_nextInput++,
            horizontal = horizontal,
            vertical = vertical,
            yawRot = yawRotation,
            jump = jumpQueued,
            //mousePos = mousePos,
            aimDir = ray.direction
        };
        jumpQueued = false;

        // if client
        if (ClientNetworkManager.Instance != null)
        {
            m_pending.Add(input);

            //predict
            transform.position = GameMovement.Move(transform.position, ref localVelY, input);
            transform.rotation = Quaternion.Euler(0f, yawRotation, 0f);

            byte[] payload = ClientNetworkManager.Instance.serializer.SerializeInputPayload(
            ClientNetworkManager.Instance.userId, input.number, input.horizontal, input.vertical, input.yawRot, input.jump, input.aimDir
            );
            ClientNetworkManager.Instance.UDPconnection.inputChannel.Send(payload);

        }
        else if (ConnectionManager.Instance != null) // if server
        {
            var server = ConnectionManager.Instance;
            if (server.playerInfoDic.TryGetValue(server.hostPlayerId, out PlayerInfo hostPlayer))
            {
                //hostPlayer.SetInput(horizontal, vertical, yawRotation, sendJump);
                hostPlayer.EnqueueInput(input);

            }
        }

        // sendJump = false;

    }

    public void Reconcile(Vector3 serverPosition, float serverVelY, int lastProcessedInput)
    {
        m_pending.RemoveAll(i => i.number <= lastProcessedInput);

        Vector3 pos = serverPosition;
        float vy = serverVelY;
        foreach (NetInput input in m_pending)
        {
            pos = GameMovement.Move(pos, ref vy, input);
        }

        transform.position = pos;
        localVelY = vy;
    }
}