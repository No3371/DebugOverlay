using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


namespace BAStudio.DebugOverlay
{
    public class DebugMultiButtons : MonoBehaviour
    {
        public Button buttonPrefab;
        Dictionary<string, Button> buttons;
        Dictionary<string, Button> Buttons
        {
            get
            {
                if (buttons == null) buttons = new Dictionary<string, Button>();
                return buttons;
            }
        }

        public void Clear ()
        {
            for (int i = this.transform.childCount - 1; i >= 0; i--)
                GameObject.Destroy(this.transform.GetChild(i));
        }

        public void Add (string label, Action callback)
        {
            var btn = GameObject.Instantiate<Button>(buttonPrefab, this.transform);
            btn.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = label;
            btn.onClick.AddListener(new UnityEngine.Events.UnityAction(callback));
            Buttons.Add(label, btn);
        }

        public void Remove (string label)
        {
            if (buttons.ContainsKey(label))
                GameObject.Destroy(buttons[label]);
        }
    }
}