using Random = UnityEngine.Random;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine.Assertions.Must;
using UnityEngine.SceneManagement;
using UnityEngine;

public class SpawnObstecle : MonoBehaviour
{
    [Header("Timeing")]
    [SerializeField] private float maxTimer = 0f;
    [SerializeField] private float tickSpeed = 0f;
    [SerializeField] private float activeTimer = 0f;
    [SerializeField] private Vector3 spawnPos = new Vector3(0f, 0f, 0f);

    [Header("Obstecles")]
    [SerializeField, Min(0f)] private float speed = 1f;
    [SerializeField, Range(0f ,10f)] private float easyChans = 0f;
    [SerializeField] private List<GameObject> easyObstecles;

    [SerializeField, Range(0f, 10f)] private float mediumChans = 0f;
    [SerializeField] private List<GameObject> mediumObstecles;

    [SerializeField, Range(0f, 10f)] private float hardChans = 0f;
    [SerializeField] private List<GameObject> hardObstecles;

    #region Vlaidate 
    public float EasyChans
    {
        get => HasObstacles(easyObstecles) ? easyChans : 0f;
        set => easyChans = HasObstacles(easyObstecles) ? Mathf.Clamp01((float)value) : 0f;
    }
    public float MediumChans
    {
        get => HasObstacles(mediumObstecles) ? mediumChans : 0f;
        set => easyChans = HasObstacles(mediumObstecles) ? Mathf.Clamp01((float)value) : 0f;
    }
    public float HardChans
    {
        get => HasObstacles(hardObstecles) ? hardChans : 0f;
        set => easyChans = HasObstacles(hardObstecles) ? Mathf.Clamp01((float)value) : 0f;
    }

    public float Speed
    {
        get => speed;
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
        ValidateList(mediumObstecles, nameof(mediumObstecles));
        ValidateList(hardObstecles, nameof(hardObstecles));

        float total = easyChans + mediumChans + hardChans;
        if (total > 0)
            Debug.Log($"Easy {easyChans / total:P0} | Medium {mediumChans / total:P0} | Hard {hardChans / total:P0}");
    }

    #endregion

    #region Spwan
    private List<GameObject> pickList()
    {
        float total = EasyChans + MediumChans + hardChans;
        if (total <= 0f) return null;

        float rndVal = Random.Range(0f, total);

        if (rndVal < easyChans) return easyObstecles;
        if (rndVal < easyChans + mediumChans) return mediumObstecles;
        return hardObstecles;
    }
    private void spawnObsticle(List<GameObject> choosenList)
    {
        if (choosenList == null)
        {
            Debug.LogError("chosenList is null", this);
            return;
        }

        GameObject prefab = choosenList[Random.Range(0, choosenList.Count)];
        GameObject newObsicle = Instantiate(prefab, spawnPos, Quaternion.identity);

        newObsicle.SetActive(true);
    }
    #endregion

    #region unity 
    private void Update()
    {
        activeTimer -= tickSpeed * Time.deltaTime;

        if (activeTimer <= 0) {
            Debug.Log("TICK");
            spawnObsticle(pickList());
            activeTimer = maxTimer;
        }
    }

    public void PlayerHit()
    {
        Debug.Log("GAME OVER");
        SceneManager.LoadScene(0);
    }
    #endregion
}
