
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ARPlacementManager : MonoBehaviour
{
    [Header("AR References")]
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private GameObject objectPrefab;

    [Header("UI References")]
    [SerializeField] private ARLearningUI arLearningUI;

    private readonly List<ARRaycastHit> hits =
        new List<ARRaycastHit>();

    private GameObject placedObject;

    void Update()
    {
        if (raycastManager == null)
        {
            Debug.LogError("AR: Raycast Manager belum diisi!");
            return;
        }

        if (objectPrefab == null)
        {
            Debug.LogError("AR: Object Prefab belum diisi!");
            return;
        }

        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);

        if (touch.phase != TouchPhase.Began)
            return;

        Debug.Log("AR: Sentuhan terdeteksi!");

        if (UnityEngine.EventSystems.EventSystem.current != null &&
            UnityEngine.EventSystems.EventSystem.current
                .IsPointerOverGameObject(touch.fingerId))
        {
            Debug.Log("AR: Sentuhan mengenai UI!");
            return;
        }

        bool hit = raycastManager.Raycast(
            touch.position,
            hits,
            TrackableType.PlaneWithinPolygon
        );

        Debug.Log("AR: Raycast berhasil = " + hit);

        if (!hit)
            return;

        Pose pose = hits[0].pose;

        placedObject = Instantiate(
            objectPrefab,
            pose.position,
            pose.rotation
        );

        Debug.Log("AR: CUBE BERHASIL DIBUAT!");

        if (arLearningUI != null)
            arLearningUI.OnLetterBPlaced();
    }
}
