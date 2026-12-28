using TMPro;
using UnityEngine;

public class PlayerHUD : MonoBehaviour
{
    [SerializeField] private Player player;
    [SerializeField] private TextMeshProUGUI instructionText;

    void Update()
    {
        instructionText.text = player.GetInstructionText();
    }
}
