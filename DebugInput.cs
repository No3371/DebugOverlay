using System;
using UnityEngine;

namespace BAStudio.DebugOverlay
{
    public class DebugInput : MonoBehaviour
    {
        public TMPro.TextMeshProUGUI nameLabel;
        public TMPro.TMP_InputField input;
        Action<string> Callback { get; set; }

        public void Setup (string name, Action<string> callback)
        {
            this.nameLabel.text = name;
            this.Callback = callback;
        }

        public void OnSubmit ()
        {
            if (this.Callback == null) Debug.Log("Unassigned debug input");
            Callback?.Invoke(input.text);
        }
    }
}