using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class HandPresence : MonoBehaviour
{
    public bool showController = false;
    public InputDeviceCharacteristics controllerChars;
    public List<GameObject> controllerPrefabs;
    public GameObject handModelPrefab;

    private InputDevice targetDevice;
    private GameObject spawnedController;
    private GameObject spawnedHandModel;
    private Animator handAnimator;
    // Start is called before the first frame update
    private readonly List<InputDevice> devices = new List<InputDevice>();
    private GameObject controllerPrefab;

    private void OnEnable()
    {
        InputDevices.deviceConnected += OnDeviceChanged;
        InputDevices.deviceDisconnected += OnDeviceChanged;
        RefreshDevice();
    }

    private void OnDisable()
    {
        InputDevices.deviceConnected -= OnDeviceChanged;
        InputDevices.deviceDisconnected -= OnDeviceChanged;
        SetVisible(spawnedController, false);
        SetVisible(spawnedHandModel, false);
    }

    private void OnDeviceChanged(InputDevice device) => RefreshDevice();

    private void RefreshDevice()
    {
        InputDevices.GetDevicesWithCharacteristics(controllerChars, devices);
        targetDevice = devices.Count > 0 ? devices[0] : default;
        if (!targetDevice.isValid)
            return;

        GameObject prefab = null;
        if (controllerPrefabs != null)
        {
            foreach (GameObject candidate in controllerPrefabs)
            {
                if (candidate == null)
                    continue;
                if (prefab == null)
                    prefab = candidate;
                if (candidate.name == targetDevice.name)
                {
                    prefab = candidate;
                    break;
                }
            }
        }

        if (controllerPrefab != prefab)
        {
            if (spawnedController != null)
                Destroy(spawnedController);
            controllerPrefab = prefab;
            spawnedController = prefab != null ? Instantiate(prefab, transform) : null;
        }

        if (spawnedHandModel == null && handModelPrefab != null)
        {
            spawnedHandModel = Instantiate(handModelPrefab, transform);
            handAnimator = spawnedHandModel.GetComponent<Animator>();
        }
    }

    private static void SetVisible(GameObject model, bool visible)
    {
        if (model != null && model.activeSelf != visible)
            model.SetActive(visible);
    }

    private void Update()
    {
        bool useController = spawnedController != null && (showController || spawnedHandModel == null);
        SetVisible(spawnedController, targetDevice.isValid && useController);
        SetVisible(spawnedHandModel, targetDevice.isValid && !useController);
        if (!targetDevice.isValid || useController || handAnimator == null)
            return;

        handAnimator.SetFloat("Trigger", targetDevice.TryGetFeatureValue(CommonUsages.trigger, out float trigger) ? trigger : 0f);
        handAnimator.SetFloat("Grip", targetDevice.TryGetFeatureValue(CommonUsages.grip, out float grip) ? grip : 0f);
    }
}