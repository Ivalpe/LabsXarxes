using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UIElements;
using static MainSerializer;

public class ReplicationManagerClient : MonoBehaviour
{
    // List of prefabs (must be in the same order as the server)
    [SerializeField] 
    List<GameObject> m_prefabs = new List<GameObject>();

    // List of object IDs on the client
    LinkingContext m_linking = new LinkingContext();

    // Last packet number received
    int m_lastSequence = -1;

    // Set the linking context and prefabs
    public void Init(LinkingContext linking, List<GameObject> prefabs = null)
    {
        m_linking = linking;
        if (prefabs != null) 
            m_prefabs = prefabs;
    }

    public void ReadPacket(BinaryReader reader)
    {
        // Read packet number and ignore old packets
        int sequence = reader.ReadInt32();
        if (sequence <= m_lastSequence) return;

        if (ClientNetworkManager.Instance != null)
        {
            ClientNetworkManager.Instance.currentPacketTick = sequence;
            ClientNetworkManager.Instance.renderClock.OnPacket(sequence);
        }
        // Read how many objects are in the packet
        int count = reader.ReadInt32();

        for (int i = 0; i < count; i++)
        {
            int id = reader.ReadInt32();
            ReplicationAction action = (ReplicationAction)reader.ReadByte();

            // Find the object on the client
            GameObject go = m_linking.Find(id);

            // If Destroy, delete object and remove ID
            if (action == ReplicationAction.Destroy)
            {
                if (go != null)
                {
                    Destroy(go);
                    m_linking.Unregister(id);
                }
                continue;
            }

            // Read prefab type
            byte type = reader.ReadByte();

            // If object is not on client yet, create it
            if (go == null)
            {
                if (type == 1)
                {
                    DoorController sceneDoor = FindAnyObjectByType<DoorController>();
                    if (sceneDoor == null) return;
                    go = sceneDoor.gameObject;
                    sceneDoor.id = id;
                    m_linking.Register(go, id);
                }
                else if (type == 4)
                {
                    EndGameUI sceneUI = FindAnyObjectByType<EndGameUI>();
                    if (sceneUI == null) return;
                    go = sceneUI.gameObject;
                    sceneUI.id = id;
                    m_linking.Register(go, id);
                }
                else if (type == 5)
                {
                    SpeechBubble[] allBubbles = FindObjectsByType<SpeechBubble>(FindObjectsSortMode.None);
                    foreach(var b in allBubbles)
                    {
                        if(b.id == 0) //id hasn't been assigned yet
                        {
                            b.id = id;
                            go = b.gameObject;
                            m_linking.Register(go, id);
                            break;
                        }
                    }
                   
                }
                //else if (type == 6)
                //{
                //    Microchip[] allChips = FindObjectsByType<Microchip>(FindObjectsSortMode.None);
                //    foreach(Microchip mc in allChips)
                //    {
                //        if(mc.id == 0)
                //        {
                //            mc.id = id;
                //            go = mc.gameObject;
                //            m_linking.Register(go, id);
                //            //Microchip chip = go.GetComponent<Microchip>();
                //            //chip.spawnDir = tileGO.transform.forward;
                //            //chip.throwStr = boardScript.dropStrength;
                //            break;

                //        }
                //    }
                //}
                else
                {
                    go = Instantiate(m_prefabs[type]);
                    go.GetComponent<NetObject>().id = id;
                    m_linking.Register(go, id);
                }

            }


            // Read object position and data
            go.GetComponent<NetObject>().Read(reader);
        }

        m_lastSequence = sequence;

    }
}
