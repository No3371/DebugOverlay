using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BAStudio.DebugOverlay
{
    public class DebugLabel : MonoBehaviour
    {
        public TMPro.TextMeshProUGUI infoLabel;
        int lastUpdatedFrame;
        void Update ()
        {
            infoLabel.color = Time.frameCount == lastUpdatedFrame? new Color(1f, 0.5f, 0.5f) : Color.white;
        }

        public virtual void Setup (string text)
        {
            if (infoLabel.text == text) return;

            infoLabel.text = text;
            lastUpdatedFrame = Time.frameCount;
        }
    }
}