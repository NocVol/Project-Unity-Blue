using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public Camera[] playerCameras;
    public Transform[] players;

    void Start()
    {
        for (int i = 0; i < players.Length; i++)
        {
            if (i < playerCameras.Length && players[i] != null)
            {
                playerCameras[i].GetComponent<CameraFollow>().target = players[i];
            }
        }
    }
}
