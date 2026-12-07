using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectMover : MonoBehaviour
{
    private class MoveEntry
    {
        public Transform Target;
        public Vector3 Destination;
        public float Speed;
        public Action OnComplete;
    }

    private readonly List<MoveEntry> m_ActiveMoves = new List<MoveEntry>();

    public bool IsMoving => m_ActiveMoves.Count > 0;

    public void MoveObject(Transform target, Vector3 destination, float speed, Action onComplete = null)
    {
        if (target == null)
        {
            return;
        }

        // jeœli ten obiekt jest ju¿ w trakcie ruchu, aktualizujemy jego cel
        for (int i = m_ActiveMoves.Count - 1; i >= 0; --i)
        {
            if (m_ActiveMoves[i].Target == target)
            {
                m_ActiveMoves[i].Destination = destination;
                m_ActiveMoves[i].Speed = speed;
                m_ActiveMoves[i].OnComplete = onComplete;
                return;
            }
        }

        m_ActiveMoves.Add(new MoveEntry
        {
            Target = target,
            Destination = destination,
            Speed = speed,
            OnComplete = onComplete
        });
    }

    public void CancelAllMoves()
    {
        m_ActiveMoves.Clear();
    }

    private void Update()
    {
        for (int i = m_ActiveMoves.Count - 1; i >= 0; --i)
        {
            MoveEntry entry = m_ActiveMoves[i];

            if (entry.Target == null)
            {
                m_ActiveMoves.RemoveAt(i);
                continue;
            }

            entry.Target.position = Vector3.MoveTowards(
                entry.Target.position,
                entry.Destination,
                entry.Speed * Time.deltaTime
            );

            if (entry.Target.position == entry.Destination)
            {
                Action callback = entry.OnComplete;
                m_ActiveMoves.RemoveAt(i);
                callback?.Invoke();
            }
        }
    }
}