using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;
using Unity.Cinemachine;
using PurrNet;

public enum PlayerColor
{
    Red,
    Blue,
    None
}

[System.Serializable] public class IntChangedEvent : UnityEvent<int> { }

public class Player : NetworkIdentity
{
    public LayerMask unit;
    public LayerMask ground;
    public LayerMask building;

    [SerializeField] private CinemachineCamera virtualCamera;
    [SerializeField] GameObject selectionManager;
    [SerializeField] GameObject resourceHUD;
    [SerializeField] GameObject towerExpansion;
    [SerializeField] public SyncVar<PlayerColor> playerColor = new(PlayerColor.Red, ownerAuth: true);
    public PlayerColor PlayerColor
    {
        get { return playerColor.value; }
        set
        {
            // Validate that the value is a defined enum member
            if (System.Enum.IsDefined(typeof(PlayerColor), value))
            {
                playerColor.value = value;
            }
            else
            {
                Debug.LogWarning($"Invalid PlayerColor value: {value}. Keeping previous value: {playerColor.value}");
            }
        }
    }

    protected override void OnSpawned()
    {
        if (isOwner)
        {
            PlayerID? localPlayerID = networkManager.playerModule.localPlayerId;
            Debug.Log("Player Spawned: " + localPlayerID.GetHashCode());


            if (localPlayerID.GetHashCode() == 0)
            {
                PlayerColor = PlayerColor.Red;
            }
            if (localPlayerID.GetHashCode() == 1 || localPlayerID.GetHashCode() == 2)
            {
                PlayerColor = PlayerColor.Blue;
            }

            UnitSelectionManager.Instance.playerReference = this.gameObject;

            foreach (GameObject tower in BuildingsManager.Instance.startingTowerPlots)
            {
                if (tower.GetComponent<Building>().Team == PlayerColor)
                {
                    tower.GetComponent<ExpansionPlot>().NoCostMakeExpansion();
                }
            }
        }
    }

    private void SpawnStartingTower()
    {
        GameObject tExpo = Instantiate(towerExpansion, new Vector3(1.5f, towerExpansion.transform.position.y, 1.5f), Quaternion.identity);
        tExpo.GetComponent<NetworkIdentity>().GiveOwnership(localPlayer);
        tExpo.GetComponent<Building>().team.value = PlayerColor;
        tExpo.GetComponent<ExpansionTower>().CreateBuildingNodes(6);
    }
}
