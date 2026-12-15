using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SpawnObstecle : MonoBehaviour
{
    [Header("Timeing")]
    [SerializeField] private float maxTimer = 0f;
    [SerializeField] private float tickSpeed = 0f;
    [SerializeField] private float activeTimer = 0f;

    [Header("Obstecles")]
    [SerializeField] private float easyChans = 0f;
    [SerializeField] private List<GameObject> easyObstecles;
    
    [SerializeField] private float mediumChans = 0f;
    [SerializeField] private List<GameObject> mediumObstecles;
    
    [SerializeField] private float hardChans = 0f;
    [SerializeField] private List<GameObject> hardObstecles;

    #region Vlaidate 
    public float EasyChans
    {
        get => HasObstacles(easyObstecles) ? easyChans : 0f;
        set => easyChans = HasObstacles(easyObstecles) ? Mathf.Clamp01((float)value) : 0f;
    }
    public float MediumChans
    {
        get => HasObstacles(easyObstecles) ? easyChans : 0f;
        set => easyChans = HasObstacles(easyObstecles) ? Mathf.Clamp01((float)value) : 0f;
    }
    public float HardChans
    {
        get => HasObstacles(easyObstecles) ? easyChans : 0f;
        set => easyChans = HasObstacles(easyObstecles) ? Mathf.Clamp01((float)value) : 0f;
    }
    // NOTE: LLM helped with this syntax
    private static bool HasObstacles(List<GameObject> list)
    {
        return list != null && list.Any(o => o != null);
    }
    private void ValidateList(List<GameObject> list, string listName)
    {
        if (list == null || list.Count == 0)
        {
            Debug.LogWarning($"{listName} is empty.", this);
            return;
        }

        int emptySlots = list.Count(o => o == null);
        if (emptySlots > 0)
        {
            Debug.LogError($"{listName} has {emptySlots} empty slot(s) of {list.Count}.", this);
        }

        return;
    }

    private void OnValidate()
    {
        if (!HasObstacles(easyObstecles)) easyChans = 0f;
        if (!HasObstacles(mediumObstecles)) mediumChans = 0f;
        if (!HasObstacles(hardObstecles)) hardChans = 0f;

        ValidateList(easyObstecles, nameof(easyObstecles));
        ValidateList(mediumObstecles, nameof(easyObstecles));
        ValidateList(hardObstecles, nameof(hardObstecles));


        float total = easyChans + mediumChans + hardChans;
        if (total > 0)
            Debug.Log($"Easy {easyChans / total:P0} | Medium {mediumChans / total:P0} | Hard {hardChans / total:P0}");
    }

    #endregion
    private void Update()
    {
        activeTimer -= tickSpeed * Time.deltaTime;

        if (activeTimer <= 0) {
            Debug.Log("TICK");
            activeTimer = maxTimer;
        }
    }
    
    private void spawnObsticle()
    {

    }
}
