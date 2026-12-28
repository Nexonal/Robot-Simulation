using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    [SerializeField] private EnemyMarker Marker;

    Coroutine currentMarker;

    public void Reveal(float duration)
    {
        if (currentMarker != null)
            StopCoroutine(currentMarker);

        currentMarker = StartCoroutine(Marker.show(duration));
    }
}
