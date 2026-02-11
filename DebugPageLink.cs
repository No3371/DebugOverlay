using UnityEngine;
using UnityEngine.UI;

namespace BAStudio.DebugOverlay
{
    public class DebugPageLink : MonoBehaviour
    {
        public DebugOverlay Container { get; internal set; }
        string Target { get; set; }
        public Button button;
        public TMPro.TextMeshProUGUI label;
        void Start ()
        {
            button.onClick.AddListener(this.OnLinkClicked);
        }
        public void Setup (string label, string target)
        {
            this.Target = Target;
            this.label.text = label;
        }

        public void OnLinkClicked ()
        {
            Container.OpenPage(Target);
        }
    }
}