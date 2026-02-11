using System;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;

namespace BAStudio.DebugOverlay
{
    public class DebugButton : MonoBehaviour
    {
        public TMPro.TextMeshProUGUI label;
        public Button button;
        public void Setup (string label, Action callback)
        {
            this.label.text = label;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(new (callback));
        }
    }
}