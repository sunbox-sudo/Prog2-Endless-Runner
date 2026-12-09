using System.Threading;
using UnityEngine;
using UnityEngine.Rendering;

public class SpawnObstecle : MonoBehaviour
{
    [SerializeField] private float maxTimer = 0f;
    [SerializeField] private float tickSpeed = 0f;
    [SerializeField] private float activeTimer = 0f;
    private void Update()
    {
        activeTimer -= tickSpeed * Time.deltaTime;

        if (activeTimer <= 0) {
            Debug.Log("TICK");
            activeTimer = maxTimer;
        }
    }
}
