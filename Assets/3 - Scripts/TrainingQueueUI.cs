using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TrainingQueueUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI queueText;
    [SerializeField] private Image background;

    private void Update()
    {
        Building building = SelectionManager.Instance.selectedBuilding;
        queueText.text = building != null ? building.GetQueueText() : "";
        background.enabled = queueText.text != "";
    }
}