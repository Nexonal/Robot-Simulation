using System.Collections;
using UnityEngine;  

public class EnemyMarker : MonoBehaviour
{
    public IEnumerator show(float duration)
    {
        gameObject.SetActive(true);
        yield return new WaitForSeconds(duration);
        gameObject.SetActive(false);
    }

}
