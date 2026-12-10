using UnityEngine;
using System.Runtime.InteropServices;
using System;
using UnityEngine.UI;

public class IOSHaptics : MonoBehaviour
{
    [DllImport("__Internal")]
    private static extern void _HapticImpact(int style);

    public bool hapticsEnabled = true;


    [SerializeField] Button toggleHapticsButton;
    [SerializeField] Sprite tickSprite;
    [SerializeField] Sprite crossSprite;

    public void Light()
    {
        #if UNITY_IOS && !UNITY_EDITOR

        if (hapticsEnabled) {
            _HapticImpact(0);
        }

        #endif
    }

    public void Medium()
    {
        #if UNITY_IOS && !UNITY_EDITOR

        if (hapticsEnabled) {
            _HapticImpact(1);
        }

        #endif
    }

    public void Heavy()
    {
        #if UNITY_IOS && !UNITY_EDITOR
                
        if (hapticsEnabled) {
            _HapticImpact(2);
        }

        #endif
    }

    public void ToggleHaptics()
    {
        hapticsEnabled = !hapticsEnabled;

        if (hapticsEnabled)
        {
            toggleHapticsButton.image.sprite = tickSprite;

        } else
        {
            toggleHapticsButton.image.sprite = crossSprite;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
