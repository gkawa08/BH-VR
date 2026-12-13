using System;
using System.Collections;
using UnityEngine;

internal sealed class QuestPassthroughBackground : MonoBehaviour
{
    private OVRManager manager;
    private OVRPassthroughLayer layer;
    private Camera viewCamera;
    private Coroutine waitingForLayer;
    private CameraClearFlags previousClearFlags;
    private Color previousBackgroundColor;
    private bool previousPassthroughEnabled;
    private bool layerReady;
    private bool backgroundIsTransparent;

    internal static bool IsSupported(Camera camera)
    {
        return Application.platform == RuntimePlatform.Android
            && camera != null && OVRManager.IsInsightPassthroughSupported();
    }

    internal void Show(Camera camera, Action onReady, Action onUnavailable)
    {
        if (waitingForLayer != null || backgroundIsTransparent) return;
        if (!IsSupported(camera))
        {
            onUnavailable();
            return;
        }

        viewCamera = camera;
        manager = OVRManager.instance;
        if (manager == null)
        {
            var trackingOrigin = (OVRManager.TrackingOrigin)OVRPlugin.GetTrackingOriginType();
            manager = gameObject.AddComponent<OVRManager>();
            manager.trackingOriginType = trackingOrigin;
        }

        previousPassthroughEnabled = manager.isInsightPassthroughEnabled;
        manager.isInsightPassthroughEnabled = true;
        layerReady = false;
        if (layer == null)
        {
            layer = gameObject.AddComponent<OVRPassthroughLayer>();
            layer.passthroughLayerResumed.AddListener(OnLayerResumed);
        }
        layer.enabled = true;
        waitingForLayer = StartCoroutine(WaitForLayer(onReady, onUnavailable));
    }

    private void OnLayerResumed(OVRPassthroughLayer resumedLayer)
    {
        layerReady = resumedLayer == layer;
    }

    private IEnumerator WaitForLayer(Action onReady, Action onUnavailable)
    {
        float deadline = Time.realtimeSinceStartup + 8f;
        yield return new WaitUntil(() => viewCamera == null || OVRManager.IsInsightPassthroughInitialized()
            || OVRManager.HasInsightPassthroughInitFailed() || Time.realtimeSinceStartup >= deadline);
        if (viewCamera != null && OVRManager.IsInsightPassthroughInitialized())
        {
            previousClearFlags = viewCamera.clearFlags;
            previousBackgroundColor = viewCamera.backgroundColor;
            viewCamera.clearFlags = CameraClearFlags.SolidColor;
            viewCamera.backgroundColor = Color.clear;
            backgroundIsTransparent = true;
            yield return new WaitUntil(() => viewCamera == null || layerReady
                || Time.realtimeSinceStartup >= deadline);
        }

        waitingForLayer = null;
        if (layerReady && backgroundIsTransparent && viewCamera != null)
        {
            onReady();
            yield break;
        }

        Hide();
        Debug.LogWarning("Quest passthrough did not start. Restoring the selected skybox.");
        onUnavailable();
    }

    internal void Hide()
    {
        if (waitingForLayer != null)
        {
            StopCoroutine(waitingForLayer);
            waitingForLayer = null;
        }
        if (backgroundIsTransparent && viewCamera != null)
        {
            viewCamera.clearFlags = previousClearFlags;
            viewCamera.backgroundColor = previousBackgroundColor;
        }
        backgroundIsTransparent = false;
        viewCamera = null;
        if (layer != null)
        {
            layer.enabled = false;
        }
        if (manager != null)
        {
            manager.isInsightPassthroughEnabled = previousPassthroughEnabled;
            manager = null;
        }
    }

    private void OnDisable()
    {
        Hide();
    }
}
