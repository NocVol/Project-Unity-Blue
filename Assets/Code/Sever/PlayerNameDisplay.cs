using UnityEngine;
using TMPro;

public class PlayerNameDisplay : MonoBehaviour
{
    public string playerName;
    public TextMeshProUGUI nameText;

    void Start()
    {
        nameText.text = playerName;
    }

    void Update()
    {
        nameText.transform.position = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 2f);
    }
}
