using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FormIndicator : MonoBehaviour
{
    [Header("Icons")]
    public Image smallIcon;
    public Image mediumIcon;
    public Image largeIcon;

    [Header("Labels")]
    public TMP_Text smallLabel;
    public TMP_Text mediumLabel;
    public TMP_Text largeLabel;

    [Header("Colors")]
    public Color activeColor =
        new Color32(114, 181, 235, 255);

    public Color inactiveColor =
        new Color32(73, 87, 107, 255);

    public Color inactiveLabelColor =
        new Color32(130, 148, 172, 255);

    private PlayerTransformation player;
    private int lastForm = -1;

    void Start()
    {
        player = FindObjectOfType<PlayerTransformation>();
    }

    void Update()
    {
        if (player == null)
            return;

        int currentForm = player.CurrentForm;

        if (currentForm == lastForm)
            return;

        UpdateIndicator(currentForm);
        lastForm = currentForm;
    }

    void UpdateIndicator(int currentForm)
    {
        smallIcon.color = currentForm == 1
            ? activeColor : inactiveColor;

        mediumIcon.color = currentForm == 2
            ? activeColor : inactiveColor;

        largeIcon.color = currentForm == 3
            ? activeColor : inactiveColor;

        smallLabel.color = currentForm == 1
            ? activeColor : inactiveLabelColor;

        mediumLabel.color = currentForm == 2
            ? activeColor : inactiveLabelColor;

        largeLabel.color = currentForm == 3
            ? activeColor : inactiveLabelColor;
    }
}
