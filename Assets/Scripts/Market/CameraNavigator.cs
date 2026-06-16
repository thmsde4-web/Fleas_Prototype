using UnityEngine;
using System.Collections;
using TMPro;

public class CameraNavigator : MonoBehaviour
{
    [Header("Stands")]
    public Transform[] stallPositions;  // les Transform des stands
    public float travelDuration = 0.4f;

    [Header("UI")]
    public TextMeshProUGUI stallNameText;

    private int currentIndex = 0;
    private bool isMoving = false;
    private Camera cam;

    void Start()
    {
        cam = Camera.main;
        SnapToStall(0);
    }

    public void GoLeft()
    {
        if (isMoving || currentIndex <= 0) return;
        currentIndex--;
        StartCoroutine(MoveCamera());
        UpdateUI();
    }

    public void GoRight()
    {
        if (isMoving || currentIndex >= stallPositions.Length - 1) return;
        currentIndex++;
        StartCoroutine(MoveCamera());
        UpdateUI();
    }

    IEnumerator MoveCamera()
    {
        isMoving = true;

        Vector3 startPos = cam.transform.position;
        Vector3 targetPos = new Vector3(
            stallPositions[currentIndex].position.x,
            cam.transform.position.y,
            cam.transform.position.z);

        float elapsed = 0f;
        while (elapsed < travelDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / travelDuration);
            cam.transform.position = Vector3.Lerp(startPos, targetPos, t);
            yield return null;
        }

        cam.transform.position = targetPos;
        isMoving = false;
    }

    void SnapToStall(int index)
    {
        if (cam == null) cam = Camera.main;
        cam.transform.position = new Vector3(
            stallPositions[index].position.x,
            cam.transform.position.y,
            cam.transform.position.z);
        UpdateUI();
    }

    void UpdateUI()
    {
        if (stallNameText != null)
            stallNameText.text = $"Stand {currentIndex + 1} / {stallPositions.Length}";
    }
}