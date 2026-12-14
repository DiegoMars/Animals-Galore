using UnityEngine.AI;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class Building : MonoBehaviour
{
    
    [Header("General")]
    [SerializeField] public BuildingSO buidlingSO;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform destinationPoint;
    [SerializeField] public Animator collectionAnimator;
    [Header("BuildingStats")]
    public int health;
    public FactionManager.Factions Faction;
    public ResourceManager.ResourceTypes CollectionType;
    private UnitSO[] UnitOSList;

    public bool EndsGameWhenDestroyed;

    public bool showMenu;
    public Transform SpawnPoint => spawnPoint;
    public Transform DestinationPoint => destinationPoint;
    private HealthBar healthBar;
    
    // Training Stuff
    private readonly Queue<UnitSO> trainingQueue = new();
    private bool isTraining;
    private TrainingBar trainingBar;
    private UnitSO currentUnit;
    private float timeLeft;

    public void OnDestroy()
    {
        BuildManager.Instance.RemoveBuildingFromList(Faction, gameObject);
    }

    // For initial buildings to be added
    public void Initialize()
    {
        BuildManager.Instance.AddBuildingToList(Faction, gameObject);
        SetStats();
    }
    // For all buildings after the start of the game
    public void Initialize(FactionManager.Factions faction)
    {
        this.Faction = faction;
        BuildManager.Instance.AddBuildingToList(faction, gameObject);
        SetStats();
    }

    private void SetStats()
    {
        UnitOSList = buidlingSO.UnitSOList;
        health = buidlingSO.MaxHealth;
        trainingBar = GetComponentInChildren<TrainingBar>();

        healthBar = this.GetComponentInChildren<HealthBar>();
        if (healthBar != null)
        {
            healthBar.Initialize(health, buidlingSO.MaxHealth);
        }
    }    

    public void SetBuildingUI() {
        if (!showMenu)
        {
            Debug.Log("[Building] Show menu set false");
            return;
        }
        if (UnitOSList.Length == 0)
        {
            Debug.Log("[Building] Empty UnitOSList");
            return;
        }
        ButtonManager.Instance.SetUnitButtonsUi(this);
        Debug.Log("[Building] Setting UI");
    }

    internal void StartUnitProduction(UnitSO unit)
    {
        if (unit.prefab == null)
        {
            Debug.LogWarning($"No unit prefab assigned to {gameObject.name}");
            return;
        }

        if (spawnPoint == null)
        {
            Debug.LogWarning($"No spawn point assigned to {gameObject.name}");
            return;
        }

        ResourceManager.Instance.SubtractResource(Faction, unit.costType, unit.cost);
        trainingQueue.Enqueue(unit);
        if (!isTraining)
            StartCoroutine(TrainUnits());
    }

    private IEnumerator TrainUnits()
    {
        isTraining = true;
        while (trainingQueue.Count > 0)
        {
            UnitSO unit = trainingQueue.Dequeue();
            currentUnit = unit;

            float timer = 0f;
            while (timer < unit.TrainingTime)
            {
                timer += Time.deltaTime;
                timeLeft = unit.TrainingTime - timer;
                if (trainingBar != null)
                    trainingBar.Show(timer/unit.TrainingTime);
                yield return null;
            }

            GameObject newUnit = Instantiate(
                unit.prefab,
                spawnPoint.position,
                spawnPoint.rotation
            );
            SoundManager.Instance.Play(SoundManager.Instance.UnitCreated, transform.position, 0.5f);
            newUnit.GetComponent<NavMeshAgent>().SetDestination(destinationPoint.position);
            Debug.Log($"Created {newUnit.name} at {gameObject.name}");
        }
        isTraining = false;
        if (trainingBar != null)
            trainingBar.Hide();
    }

    public string GetQueueText()
    {
        if (!isTraining)
            return "";
        string text = $"Training: {currentUnit.UnitName} ({Mathf.CeilToInt(timeLeft)}s)";
        foreach (UnitSO unit in trainingQueue)
            text += $"\n{unit.UnitName}";
        return text;
    }

    internal void MoveDestination(Vector3 point)
    {
        destinationPoint.position = point;
    }

    internal void CollectResource(ResourceManager.ResourceTypes resource)
    {
        Debug.Log($"[Building] Collected {resource}");
        SoundManager.Instance.Play(SoundManager.Instance.Deposit, transform.position, 0.5f);
        ResourceManager.Instance.AddResource(Faction, resource, 10);
        TriggerCollection();
    }

    internal void TriggerCollection()
    {
        collectionAnimator.SetTrigger("Collecting");
    }

    public void TakeDamage(int damage)
    {
        health -= damage;
        if (healthBar != null)
        {
            healthBar.UpdateHealth(health, buidlingSO.MaxHealth);
        }
        if (health <= 0)
        {
            if (EndsGameWhenDestroyed)
                GameFlow.Instance.Win();
            Destroy(gameObject);
        }
    }
}
