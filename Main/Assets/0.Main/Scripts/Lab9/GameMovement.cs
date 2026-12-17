using System;
using System.Collections.Generic;
using UnityEngine;

// Lab 9: Shared input struct with sequence number
public struct NetInput
{
    public int number;
    public float horizontal;
    public float vertical;
    public float yawRot;
    public bool jump;

    public Vector2 mousePos;
    public Vector3 aimDir;
}
public class GameMovement
{
    public const float speed = 5f;     // units per second
    public const float tick = 0.05f;    // 20 ticks per second
    public const float jumpSpeed = 7.5f;
    public const float gravity = -20f;
    public static Vector3 Move(Vector3 position, ref float velY, NetInput input)
    {
        Quaternion yaw = Quaternion.Euler(0f, input.yawRot, 0f);
        Vector3 dir = (yaw * Vector3.forward * input.vertical) + (yaw * Vector3.right * input.horizontal);
        if (dir.sqrMagnitude > 1f) dir.Normalize();

        Vector3 moveDelta = dir * (speed * tick);
        float moveDist = moveDelta.magnitude;

        // Horizontal collision check (prevents walking through walls while keeping client & server identical)
        if (moveDist > 0.0001f)
        {
            float radius = 0.35f;
            Vector3 castOrigin = position + Vector3.up * 0.6f;
            if (Physics.SphereCast(castOrigin, radius, dir.normalized, out RaycastHit wallHit, moveDist + 0.05f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                // Slide along the wall surface
                Vector3 slideDir = Vector3.ProjectOnPlane(dir, wallHit.normal);
                moveDelta = slideDir * (speed * tick);
                float slideDist = moveDelta.magnitude;

                if (slideDist > 0.0001f && Physics.SphereCast(castOrigin, radius, slideDir.normalized, out _, slideDist + 0.05f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                {
                    moveDelta = Vector3.zero;
                }
            }
        }

        Vector3 nextPos = position + moveDelta;

        // Check ground using a short raycast down from slightly above feet
        bool grounded = Physics.Raycast(position + Vector3.up * 0.1f, Vector3.down, 0.25f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        if (grounded && velY <= 0f)
        {
            velY = 0f;
            if (input.jump)
                velY = jumpSpeed;
        }
        else
        {
            velY += gravity * tick;
        }

        nextPos.y += velY * tick;

        // Snap to floor if falling through it
        if (velY < 0f && Physics.Raycast(nextPos + Vector3.up * 0.2f, Vector3.down, out RaycastHit hit, 0.25f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            nextPos.y = hit.point.y;
            velY = 0f;
        }

        return nextPos;
    }
}

public class RenderClock
{
    public float renderTick;
    public int newestTick;
    public void Update(float deltaTime)
    { renderTick += deltaTime / GameMovement.tick; }
    public void OnPacket(int tick)
    {
        newestTick = tick;
        float target = tick - 2f;
        if (Math.Abs(renderTick - target) > 2f)
            renderTick = target;
    }
    public float ShownTick => Math.Min(renderTick, newestTick);
}

//Snapshot buffer for remote entities
public class EntityInterpolation
{
    readonly List<(int tick, Vector3 position, float yaw)> m_states = new List<(int, Vector3, float)>();

    public int Count => m_states.Count;

    public void Add(int tick, Vector3 position, float yaw)
    {
        m_states.Add((tick, position, yaw));
        if (m_states.Count > 20) m_states.RemoveAt(0); // Keep last 1 second
    }

    public (Vector3 pos, float yaw) At(float tick)
    {
        if (m_states.Count == 0) return (Vector3.zero, 0f);
        if (tick <= m_states[0].tick) return (m_states[0].position, m_states[0].yaw);

        for (int i = 1; i < m_states.Count; i++)
        {
            if (m_states[i].tick < tick) continue;
            var (aTick, aPos, aYaw) = m_states[i - 1];
            var (bTick, bPos, bYaw) = m_states[i];
            float t = (tick - aTick) / (float)(bTick - aTick);
            return (Vector3.Lerp(aPos, bPos, t), Mathf.LerpAngle(aYaw, bYaw, t));
        }

        var last = m_states[m_states.Count - 1];
        return (last.position, last.yaw);
    }
}