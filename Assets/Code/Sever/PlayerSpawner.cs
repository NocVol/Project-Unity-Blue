using System.Collections.Generic;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public GameObject playerPrefab;
    public Transform[] spawnPoints;

    private List<GameObject> spawnedPlayers = new List<GameObject>();

    public void SpawnPlayer(string playerName, int playerIndex)
    {
        if (playerIndex >= spawnPoints.Length)
        {
            Debug.LogError("Invalid spawn point index.");
            return;
        }

        GameObject newPlayer = Instantiate(playerPrefab, spawnPoints[playerIndex].position, Quaternion.identity);

        PlayerNameDisplay nameDisplay = newPlayer.GetComponent<PlayerNameDisplay>();
        if (nameDisplay != null)
        {
            nameDisplay.playerName = playerName;
        }

        spawnedPlayers.Add(newPlayer);
    }
}