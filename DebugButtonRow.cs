using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BAStudio.DebugOverlay
{
    public class DebugButtonRow : MonoBehaviour
    {
        public Button buttonPrefab;
        Dictionary<string, Button> buttons;
        public void SetButton (string label, Action callback)
        {
            if (buttons.TryGetValue(label, out Button button))
            {
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(new (callback));
                return;
            }

            var b = GameObject.Instantiate<Button>(buttonPrefab, this.transform);
            b.onClick.AddListener (new (callback));
            buttons[label] = b;
        }

        public void Remove (string label)
        {
            if (!buttons.TryGetValue (label, out Button button))
                return;

            buttons.Remove(label);
            button.onClick.RemoveAllListeners();
            GameObject.Destroy(button);
        }
    }
}