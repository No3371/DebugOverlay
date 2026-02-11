using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BAStudio.DebugOverlay
{
    public class DebugSlider : MonoBehaviour
    {
        public TMPro.TextMeshProUGUI nameLabel, valueLabel;
        public Slider slider;
        Action<float> Callback { get; set; }
        void Start ()
        {
            slider.onValueChanged.AddListener(this.OnValueChanged);
        }
        public void Setup (string name, float value, Action<float> callback)
        {
            this.nameLabel.text = name;
            slider.value = value;
            valueLabel.text = value.ToString();
            this.Callback = callback;
        }
        public void OnValueChanged (float value)
        {
            valueLabel.text = value.ToString();
            if (this.Callback == null) Debug.Log("Unassigned debug slider");
            Callback?.Invoke(value);
        }
    }
}