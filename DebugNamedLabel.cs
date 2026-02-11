using UnityEngine;

namespace BAStudio.DebugOverlay
{
    public class DebugNamedLabel : MonoBehaviour
    {
        public TMPro.TextMeshProUGUI nameLabel, infoLabel;
        int lastUpdatedFrame;

        void Update ()
        {
            infoLabel.color = Time.frameCount == lastUpdatedFrame? new Color(1f, 0.5f, 0.5f) : Color.white;
        }

        public virtual void Setup (string name, string text)
        {
            if (nameLabel.text != name) nameLabel.text = name;
            if (infoLabel.text == text) return;
            infoLabel.text = text;
            lastUpdatedFrame = Time.frameCount;
        }

        public virtual void SetValue (string text)
        {
            if (infoLabel.text == text) return;
            infoLabel.text = text;
            lastUpdatedFrame = Time.frameCount;
        }
    }
}