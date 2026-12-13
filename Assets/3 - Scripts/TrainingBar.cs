using UnityEngine;
using UnityEngine.UI;

public class TrainingBar : MonoBehaviour
{
    [SerializeField] private GameObject barVisual;
    [SerializeField] private Slider slider;
    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
        barVisual.SetActive(false);
    }

    public void Show(float progress)
    {
        barVisual.SetActive(true);
        slider.value = progress;
    }
    public void Hide()
    {
        barVisual.SetActive(false);
    }

    public void LateUpdate()
    {
        if (mainCamera != null)
            transform.rotation = mainCamera.transform.rotation;
    }
}