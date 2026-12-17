using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;

[Serializable]
public class PlayerInfo
{
    public int id;
    public Vector3 position;
    public Vector3 rotation;
    public Vector3 scale;
    public float velY = 0f;
    //public float yVelocity;


    public string playerName;
    public byte colorIndex;
    public UnityEngine.Color color;

    
    //to handle input
    public PlayerMoveInput input;

    // Lab 9: Ordered queue of inputs + last processed sequence number
    public int lastProcessedInput = -1;
    public readonly Queue<NetInput> pendingInputs = new Queue<NetInput>();

    public PlayerInfo()
    {
        id = 0;
        position = SpawnManager.Instance != null ? SpawnManager.Instance.GetSpawnPosition(id) : Vector3.zero;
        rotation = SpawnManager.Instance != null ? SpawnManager.Instance.GetSpawnRotation(id) : Vector3.zero;
        scale = Vector3.one;
        
        playerName = "Unknown";
        color = UnityEngine.Color.white;
        input = new PlayerMoveInput();
    }

    public PlayerInfo(int i, string name, Vector3 pos, Vector3 rot, Vector3 sc, byte index, UnityEngine.Color m_color)
    {
        id = i; 
        playerName = name;
        position = pos;
        rotation = rot;
        scale = sc;
        //yVelocity = yVel;
        colorIndex = index;
        color = m_color;
        input = new PlayerMoveInput();
    }

    public PlayerInfo(PlayerInfo p) //copy constructor
    {
        id = p.id;
        playerName = p.playerName;
        position = p.position;
        rotation = p.rotation;
        scale = p.scale;
        velY = p.velY;
        //yVelocity = p.yVelocity;
        colorIndex = p.colorIndex;
        color = p.color;
        input = new PlayerMoveInput();
    }

    //for client start game player spawning
    public PlayerInfo(int i, string name, Vector3 pos, Vector3 rot,/* float yVel, */byte index)
    {
        id = i;
        playerName = name;
        position = pos;
        rotation = rot;
        //yVelocity = yVel;
        colorIndex = index;
        input = new PlayerMoveInput();
    }

    public void SetInput(float hor, float vet, float yaw, bool jump, Vector3 dir)
    {
        input.horizontal = hor;
        input.vertical = vet;
        input.yawRot = yaw;
        input.jump = jump;
        input.aimDir = dir;
        //input.grounded = grounded;
    }

    public void EnqueueInput(NetInput netInput)
    {
        pendingInputs.Enqueue(netInput);
    }
}

public class PlayerMoveInput
{
    public float horizontal;
    public float vertical;
    public float yawRot;

    public bool jump;

    public Vector3 aimDir;
    

    public PlayerMoveInput()
    {
        horizontal = 0;
        vertical = 0;
        yawRot = 0;
        jump = false;
        aimDir = Vector3.forward.normalized;
        //grounded = false;
    }
    
}
