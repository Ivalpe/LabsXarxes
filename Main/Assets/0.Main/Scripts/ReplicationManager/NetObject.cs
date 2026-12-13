using UnityEngine;
using System.IO;

public class NetObject : MonoBehaviour
{

    public int id;
    public byte type;

    public EntityInterpolation interpolation = new EntityInterpolation();
    public bool useInterpolation = true;
    // Server writes object position and rotation
    public virtual void Write(BinaryWriter w)
    {
        w.Write(transform.position.x);
        w.Write(transform.position.y);
        w.Write(transform.position.z);
        w.Write(transform.eulerAngles.y);
    }

    // Client reads position and rotation from packet and moves object
    public virtual void Read(BinaryReader r)
    {
        Vector3 pos = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
        float yaw = r.ReadSingle();

        if (ClientNetworkManager.Instance != null && useInterpolation)
        {
            int tick = ClientNetworkManager.Instance.currentPacketTick;
            // Snap immediately on first snapshot so objects don't start at (0,0,0)
            if (interpolation.Count == 0)
            {
                transform.position = pos;
                transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            }
            interpolation.Add(tick, pos, yaw);
        }
        else {
            transform.position = pos;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }
    }
}
