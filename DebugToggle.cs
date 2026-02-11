using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BAStudio.DebugOverlay
{
    public class DebugToggle : MonoBehaviour
    {
        public TMPro.TextMeshProUGUI label;
        public Image toggleImage;
        private bool state;

        public bool State
        {
            get => state;
            set
            {
                state = value;
                Callback?.Invoke(state);
            }
        }
        Action<bool> Callback { get; set; }

        public void Setup (string label, bool value, Action<bool> callback)
        {
            this.label.text = label;
            this.Callback = null;
            this.state = value;
            this.Callback = callback;
        }

        public void Toggle ()
        {
            State = !State;
            this.toggleImage.color = this.State? new Color(0.3f, 1f, 0.37f) : new Color(0.7f, 0.1f, 0.1f);
        }
    }
}