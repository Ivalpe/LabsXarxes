using System;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance;

    [SerializeField] private Transform[] SpawnPoints;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        Instance = this;
    }
    // Update is called once per frame
    public Vector3 GetSpawnPosition(int playerId)
    {
        if (SpawnPoints == null || SpawnPoints.Length == 0)
            return Vector3.zero;
        return SpawnPoints[playerId % SpawnPoints.Length].position;
    }

    public Vector3 GetSpawnRotation(int playerId)
    {
        if (SpawnPoints == null || SpawnPoints.Length == 0)
            return Vector3.zero;
        return SpawnPoints[playerId % SpawnPoints.Length].rotation.eulerAngles;
    }
}
