using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;

public partial class CsvVisualizer
{
    private Transform simulationVisuals;
    private bool tabletopMode;
    private bool tabletopPlaced;
    private Vector3 tabletopPosition;
    private Bounds tabletopBounds;
    private Vector3 vrOriginPosition;
    private float tabletopSize = 0.5f;
    private float displayScale = 1f;
    private Vector3 displayOffset;
    private QuestTabletopPlacement tabletopPlacement;
    private GameObject tabletopControls;
    private Button placeButton;
    private TMP_Text placeButtonText;
    private Text tabletopSizeLabel;
    private Text tabletopStatus;
    private readonly List<LocomotionProvider> tabletopPausedProviders = new List<LocomotionProvider>();
    private VRExtraControls tabletopExtraControls;
    private bool followWasInteractable;

    private Vector3 DisplayPosition(Vector3 position) => position * displayScale + displayOffset;
    private float DisplayLabelOffsetScale => tabletopMode ? Mathf.Min(displayScale, 0.15f) : 1f;

    private float DisplayLineWidth(float width)
    {
        return tabletopMode ? Mathf.Clamp(width * displayScale, 0.00075f, 0.004f) : width;
    }

    private void EnterTabletopMode()
    {
        ResolveXrOriginTransform();
        if (tabletopMode || xrOriginTransform == null || playButton == null
            || opacitySlider == null || opacityLabel == null) return;

        tabletopMode = true;
        if (isFollowMode) ExitFollowMode(false);
        if (followBhDropdown != null) followBhDropdown.gameObject.SetActive(false);
        if (followModeButton != null)
        {
            followWasInteractable = followModeButton.interactable;
            followModeButton.interactable = false;
        }

        foreach (LocomotionProvider provider in xrOriginTransform.GetComponentsInChildren<LocomotionProvider>(true))
        {
            if (!provider.enabled) continue;
            tabletopPausedProviders.Add(provider);
            provider.enabled = false;
        }
        tabletopExtraControls = xrOriginTransform.GetComponent<VRExtraControls>();
        if (tabletopExtraControls != null) tabletopExtraControls.SuspendVerticalMovement = true;
        vrOriginPosition = xrOriginTransform.position;
        MoveTabletopOrigin(Vector3.zero);

        SetupTabletopControls();
        tabletopControls.SetActive(true);
        placeButton.interactable = sortedTimeKeys.Count > 0 && timeSlider != null;
        if (timeSlider != null) UpdateVisuals((int)timeSlider.value);
        placeButtonText.text = "Place on Table";
        tabletopStatus.text = "Choose a spot for the simulation.";
        simulationVisuals.gameObject.SetActive(false);
        if (scaleBarRoot != null) scaleBarRoot.SetActive(false);
    }

    private void ExitTabletopMode(bool refreshVisuals = true)
    {
        if (!tabletopMode) return;
        tabletopMode = false;
        tabletopPlaced = false;
        displayScale = 1f;
        displayOffset = Vector3.zero;
        if (tabletopPlacement != null) tabletopPlacement.Cancel();
        if (tabletopControls != null) tabletopControls.SetActive(false);
        if (followModeButton != null) followModeButton.interactable = followWasInteractable;
        foreach (LocomotionProvider provider in tabletopPausedProviders)
        {
            if (provider != null) provider.enabled = true;
        }
        tabletopPausedProviders.Clear();
        if (tabletopExtraControls != null) tabletopExtraControls.SuspendVerticalMovement = false;

        if (!refreshVisuals) return;
        MoveTabletopOrigin(vrOriginPosition);
        simulationVisuals.gameObject.SetActive(true);
        if (scaleBarRoot != null) scaleBarRoot.SetActive(true);
        if (timeSlider != null) UpdateVisuals((int)timeSlider.value);
        if (scaleBarRoot == null) CreateScaleBar();
    }

    private void MoveTabletopOrigin(Vector3 position)
    {
        if (xrOriginTransform == null) return;
        Vector3 translation = position - xrOriginTransform.position;
        xrOriginTransform.position = position;
        if (mainCanvas != null && !mainCanvas.transform.IsChildOf(xrOriginTransform))
        {
            mainCanvas.transform.position += translation;
        }
    }

    private void SetupTabletopControls()
    {
        if (tabletopControls != null) return;
        tabletopControls = new GameObject("Tabletop Controls", typeof(RectTransform));
        var controls = (RectTransform)tabletopControls.transform;
        controls.SetParent(playButton.transform.parent, false);
        controls.anchorMin = controls.anchorMax = new Vector2(0.5f, 0f);
        controls.pivot = new Vector2(0.5f, 1f);
        controls.sizeDelta = new Vector2(600f, 116f);
        controls.anchoredPosition = new Vector2(0f, -70f);

        placeButton = Instantiate(playButton, controls, false);
        placeButton.name = "Place on Table";
        var buttonRect = (RectTransform)placeButton.transform;
        buttonRect.anchoredPosition = new Vector2(-135f, 32f);
        buttonRect.sizeDelta = new Vector2(195f, 44f);
        placeButtonText = placeButton.GetComponentInChildren<TMP_Text>(true);
        placeButtonText.enableAutoSizing = true;
        placeButtonText.fontSizeMin = 16f;
        placeButtonText.fontSizeMax = 20f;
        placeButtonText.margin = new Vector4(8f, 3f, 8f, 3f);
        placeButtonText.textWrappingMode = TextWrappingModes.NoWrap;
        placeButtonText.overflowMode = TextOverflowModes.Ellipsis;
        placeButtonText.color = new Color(0.12f, 0.12f, 0.12f, 1f);
        placeButtonText.raycastTarget = false;
        placeButton.onClick = new Button.ButtonClickedEvent();
        placeButton.onClick.AddListener(ToggleTabletopPlacement);

        Slider size = Instantiate(opacitySlider, controls, false);
        size.name = "AR Size";
        var sizeRect = (RectTransform)size.transform;
        sizeRect.anchoredPosition = new Vector2(105f, 32f);
        sizeRect.sizeDelta = new Vector2(230f, 44f);
        tabletopSizeLabel = size.GetComponentInChildren<Text>(true);
        RectTransform sizeLabelRect = tabletopSizeLabel.rectTransform;
        sizeLabelRect.anchorMin = Vector2.zero;
        sizeLabelRect.anchorMax = Vector2.one;
        sizeLabelRect.offsetMin = new Vector2(12f, 3f);
        sizeLabelRect.offsetMax = new Vector2(-12f, -3f);
        tabletopSizeLabel.resizeTextForBestFit = true;
        tabletopSizeLabel.resizeTextMinSize = 14;
        tabletopSizeLabel.resizeTextMaxSize = 18;
        size.onValueChanged = new Slider.SliderEvent();
        size.wholeNumbers = true;
        size.minValue = 20f;
        size.maxValue = 100f;
        size.SetValueWithoutNotify(tabletopSize * 100f);
        size.onValueChanged.AddListener(SetTabletopSize);
        SetTabletopSize(size.value);

        GameObject statusBackground = new GameObject("Placement Status", typeof(RectTransform), typeof(Image));
        var statusRect = (RectTransform)statusBackground.transform;
        statusRect.SetParent(controls, false);
        statusRect.anchoredPosition = new Vector2(0f, -29f);
        statusRect.sizeDelta = new Vector2(590f, 54f);
        Image background = statusBackground.GetComponent<Image>();
        background.color = new Color(0.04f, 0.04f, 0.04f, 0.8f);
        background.raycastTarget = false;

        tabletopStatus = Instantiate(opacityLabel, statusRect, false);
        tabletopStatus.raycastTarget = false;
        tabletopStatus.alignment = TextAnchor.MiddleCenter;
        tabletopStatus.resizeTextForBestFit = true;
        tabletopStatus.resizeTextMinSize = 14;
        tabletopStatus.resizeTextMaxSize = 18;
        tabletopStatus.horizontalOverflow = HorizontalWrapMode.Wrap;
        tabletopStatus.verticalOverflow = VerticalWrapMode.Truncate;
        tabletopStatus.color = Color.white;
        RectTransform statusLabelRect = tabletopStatus.rectTransform;
        statusLabelRect.anchorMin = Vector2.zero;
        statusLabelRect.anchorMax = Vector2.one;
        statusLabelRect.offsetMin = new Vector2(12f, 5f);
        statusLabelRect.offsetMax = new Vector2(-12f, -5f);
    }

    private void ToggleTabletopPlacement()
    {
        if (!tabletopMode || mainCamera == null || mainCamera.transform.parent == null) return;
        if (tabletopPlacement == null)
        {
            tabletopPlacement = gameObject.AddComponent<QuestTabletopPlacement>();
        }
        if (tabletopPlacement.IsAiming)
        {
            tabletopPlacement.Cancel();
            placeButtonText.text = "Place on Table";
            tabletopStatus.text = tabletopPlaced ? "Tabletop placed." : "Choose a spot for the simulation.";
            return;
        }

        Transform rightController = FindChildRecursive(xrOriginTransform, "Right Controller");
        XRRayInteractor[] uiRays = rightController != null
            ? rightController.GetComponentsInChildren<XRRayInteractor>(true) : new XRRayInteractor[0];
        tabletopPlacement.Begin(mainCamera.transform.parent, uiRays, PlaceTabletop,
            status => tabletopStatus.text = status);
        placeButtonText.text = "Cancel";
    }

    private void PlaceTabletop(Vector3 position)
    {
        tabletopPosition = position;
        tabletopPlaced = true;
        simulationVisuals.gameObject.SetActive(true);
        FitTabletopToFrame((int)timeSlider.value);
        placeButtonText.text = "Place on Table";
        tabletopStatus.text = "Tabletop placed.";
    }

    private void SetTabletopSize(float widthCm)
    {
        tabletopSize = widthCm * 0.01f;
        tabletopSizeLabel.text = $"AR Size {widthCm:0} cm";
        if (tabletopPlaced) ApplyTabletopTransform();
    }

    private void ApplyTabletopTransform()
    {
        Vector3 span = tabletopBounds.size;
        float largestSpan = Mathf.Max(0.00001f, Mathf.Max(span.x, Mathf.Max(span.y, span.z)));
        displayScale = tabletopSize / largestSpan;
        Vector3 support = tabletopBounds.center;
        support.y = tabletopBounds.min.y;
        displayOffset = tabletopPosition + Vector3.up * 0.015f - support * displayScale;
        orbitGeometryDirty = true;
    }

    private void FitTabletopToFrame(int index)
    {
        if (!tabletopPlaced || index < 0 || index >= sortedTimeKeys.Count) return;

        int[] eventIds = currentSelectedEvent?.AllIds;
        int start = eventIds == null ? index : Mathf.Max(0, index - orbitPastFrames);
        int end = eventIds == null ? index : Mathf.Min(sortedTimeKeys.Count - 1,
            Mathf.Max(index, currentEventIndex) + orbitFutureFrames);
        Bounds bounds = default;
        bool hasBounds = false;
        for (int i = start; i <= end; i++)
        {
            MotionFrame frame = GetMotionFrame(i);
            foreach (BodyData body in frame.DisplayBodies.Values)
            {
                if (eventIds != null && ArrayUtility.IndexOf(eventIds, body.id) < 0) continue;
                Vector3 position = body.position - frame.Reference;
                if (!IsFinite(position.sqrMagnitude) || !IsFinite(body.mass)) continue;

                float diameter = Mathf.Max(0f, body.mass * scaleMultiplier);
                Bounds bodyBounds = new Bounds(position, Vector3.one * diameter);
                if (hasBounds) bounds.Encapsulate(bodyBounds);
                else bounds = bodyBounds;
                hasBounds = true;
            }
        }
        if (!hasBounds) return;

        tabletopBounds = bounds;
        ApplyTabletopTransform();
    }
}
