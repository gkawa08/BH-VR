using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

internal sealed class QuestTabletopPlacement : MonoBehaviour
{
    private const float MaximumDistance = 4f;
    private const int MarkerSegments = 24;
    private readonly List<TableSurface> surfaces = new List<TableSurface>();
    private Transform trackingSpace;
    private XRRayInteractor[] rightHandRays;
    private LineRenderer beam;
    private LineRenderer marker;
    private Material lineMaterial;
    private Action<Vector3> commitPlacement;
    private Action<string> updateStatus;
    private float manualDistance = 0.8f;
    private bool triggerHeld;
    private bool requestedScenePermission;
    private bool loadingTables;
    private bool loadedTables;
    private string lastStatus;

    internal bool IsAiming => commitPlacement != null;

    internal void Begin(Transform trackingSpace, XRRayInteractor[] rightHandRays,
        Action<Vector3> onPlaced, Action<string> onStatus)
    {
        this.trackingSpace = trackingSpace;
        this.rightHandRays = rightHandRays;
        commitPlacement = onPlaced;
        updateStatus = onStatus;
        triggerHeld = true;

        if (beam == null)
        {
            lineMaterial = new Material(Shader.Find("Sprites/Default"));
            beam = CreateLine("Placement Beam", 2, false);
            marker = CreateLine("Placement Ring", MarkerSegments, true);
        }
        if (OVRPermissionsRequester.IsPermissionGranted(OVRPermissionsRequester.Permission.Scene))
        {
            LoadTables();
        }
        else if (!requestedScenePermission)
        {
            requestedScenePermission = true;
            OVRPermissionsRequester.PermissionGranted += OnScenePermissionGranted;
            OVRPermissionsRequester.Request(new[] { OVRPermissionsRequester.Permission.Scene });
        }
    }

    private LineRenderer CreateLine(string lineName, int count, bool loop)
    {
        GameObject lineObject = new GameObject(lineName);
        lineObject.transform.SetParent(transform, false);
        LineRenderer line = lineObject.AddComponent<LineRenderer>();
        line.sharedMaterial = lineMaterial;
        line.positionCount = count;
        line.loop = loop;
        line.startWidth = line.endWidth = 0.003f;
        line.enabled = false;
        return line;
    }

    internal void Cancel()
    {
        commitPlacement = null;
        updateStatus = null;
        lastStatus = null;
        if (beam != null) beam.enabled = false;
        if (marker != null) marker.enabled = false;
    }

    private void Update()
    {
        if (!IsAiming) return;

        InputDevice hand = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        if (!hand.isValid || (hand.TryGetFeatureValue(CommonUsages.isTracked, out bool tracked) && !tracked)
            || !hand.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 handPosition)
            || !hand.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion handRotation))
        {
            beam.enabled = marker.enabled = false;
            triggerHeld = true;
            ShowStatus("Wake the right controller to aim.");
            return;
        }

        if (hand.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 stick) && Mathf.Abs(stick.y) > 0.15f)
        {
            manualDistance = Mathf.Clamp(manualDistance + stick.y * Time.unscaledDeltaTime, 0.12f, MaximumDistance);
        }

        Ray ray = new Ray(handPosition, handRotation * Vector3.forward);
        float nearestDistance = MaximumDistance;
        bool hitTable = false;
        foreach (TableSurface surface in surfaces)
        {
            if (surface.TryHit(ray, out float distance) && distance < nearestDistance)
            {
                nearestDistance = distance;
                hitTable = true;
            }
        }

        Vector3 point = trackingSpace.TransformPoint(ray.GetPoint(hitTable ? nearestDistance : manualDistance));
        Color color = hitTable ? new Color(0.3f, 1f, 0.5f) : new Color(0.2f, 0.8f, 1f);
        beam.enabled = marker.enabled = true;
        beam.startColor = beam.endColor = marker.startColor = marker.endColor = color;
        beam.SetPosition(0, trackingSpace.TransformPoint(ray.origin));
        beam.SetPosition(1, point);
        for (int i = 0; i < MarkerSegments; i++)
        {
            float angle = i * 2f * Mathf.PI / MarkerSegments;
            marker.SetPosition(i, point + new Vector3(Mathf.Cos(angle) * 0.025f, 0.003f, Mathf.Sin(angle) * 0.025f));
        }
        ShowStatus(hitTable ? "Table detected.\nRight trigger: place." :
            "Aim at the table.\nRight stick: adjust distance. Right trigger: place.");

        bool isPressed = hand.TryGetFeatureValue(CommonUsages.triggerButton, out bool pressed) ? pressed
            : hand.TryGetFeatureValue(CommonUsages.trigger, out float trigger) && trigger > 0.6f;
        bool confirm = isPressed && !triggerHeld;
        triggerHeld = isPressed;
        if (!confirm) return;
        foreach (XRRayInteractor uiRay in rightHandRays)
        {
            if (uiRay != null && uiRay.isActiveAndEnabled && uiRay.TryGetCurrentUIRaycastResult(out _)) return;
        }

        Action<Vector3> onPlaced = commitPlacement;
        Cancel();
        onPlaced(point);
    }

    private void ShowStatus(string status)
    {
        if (status == lastStatus) return;
        lastStatus = status;
        updateStatus?.Invoke(status);
    }

    private void OnScenePermissionGranted(string permission)
    {
        if (permission != OVRPermissionsRequester.ScenePermission) return;
        OVRPermissionsRequester.PermissionGranted -= OnScenePermissionGranted;
        if (IsAiming) LoadTables();
    }

    private async void LoadTables()
    {
        if (loadingTables || loadedTables) return;
        loadingTables = true;
        List<OVRAnchor> anchors = new List<OVRAnchor>();
        try
        {
            var result = await OVRAnchor.FetchAnchorsAsync(anchors,
                new OVRAnchor.FetchOptions { SingleComponentType = typeof(OVRBounded3D) });
            if (!result.Success || this == null) return;

            List<OVRSemanticLabels.Classification> classifications = new List<OVRSemanticLabels.Classification>();
            foreach (OVRAnchor anchor in anchors)
            {
                if (!anchor.TryGetComponent(out OVRSemanticLabels labels)
                    || !anchor.TryGetComponent(out OVRBounded3D volume)
                    || !anchor.TryGetComponent(out OVRLocatable locatable)) continue;

                labels.GetClassifications(classifications);
                if (!classifications.Contains(OVRSemanticLabels.Classification.Table)) continue;
                if (!locatable.IsEnabled && !await locatable.SetEnabledAsync(true, 2.0)) continue;
                if (this == null) return;

                if (locatable.TryGetSceneAnchorPose(out var pose) && pose.Position.HasValue && pose.Rotation.HasValue)
                {
                    surfaces.Add(new TableSurface(pose.Position.Value, pose.Rotation.Value, volume.BoundingBox));
                }
            }
            loadedTables = surfaces.Count > 0;
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"Room tables unavailable: {exception.Message}");
        }
        finally
        {
            foreach (OVRAnchor anchor in anchors) anchor.Dispose();
            loadingTables = false;
        }
    }

    private void OnDestroy()
    {
        OVRPermissionsRequester.PermissionGranted -= OnScenePermissionGranted;
        if (lineMaterial != null) Destroy(lineMaterial);
    }

    internal readonly struct TableSurface
    {
        private readonly Vector3 position;
        private readonly Quaternion rotation;
        private readonly Bounds bounds;

        internal TableSurface(Vector3 position, Quaternion rotation, Bounds bounds)
        {
            this.position = position;
            this.rotation = rotation;
            this.bounds = bounds;
        }

        internal bool TryHit(Ray ray, out float distance)
        {
            Quaternion inverse = Quaternion.Inverse(rotation);
            Vector3 localUp = inverse * Vector3.up;
            Vector3 upAbs = new Vector3(Mathf.Abs(localUp.x), Mathf.Abs(localUp.y), Mathf.Abs(localUp.z));
            int axis = upAbs.x > upAbs.y ? 0 : 1;
            if (upAbs.z > upAbs[axis]) axis = 2;
            distance = 0f;
            if (upAbs[axis] < 0.9f) return false;

            Vector3 normal = Vector3.zero;
            normal[axis] = Mathf.Sign(localUp[axis]);
            Ray localRay = new Ray(inverse * (ray.origin - position), inverse * ray.direction);
            if (Vector3.Dot(localRay.direction, normal) >= -0.01f) return false;

            Plane top = new Plane(normal, bounds.center + Vector3.Scale(bounds.extents, normal));
            Bounds tolerance = bounds;
            tolerance.Expand(0.01f);
            return top.Raycast(localRay, out distance) && tolerance.Contains(localRay.GetPoint(distance));
        }
    }
}
