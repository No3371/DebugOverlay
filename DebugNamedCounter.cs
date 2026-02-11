using UnityEngine;

namespace BAStudio.DebugOverlay
{
    public class DebugNamedCounter : MonoBehaviour
    {
        public TMPro.TextMeshProUGUI nameLabel, infoLabel;
        int count;
        public virtual void Setup (string name, int count)
        {
            this.count = count;
            this.nameLabel.text = name;
            this.infoLabel.text = count.ToString();
        }

        public virtual void Increment ()
        {
            count++;
            infoLabel.text = count.ToString();
        }

        public virtual void Decrement ()
        {
            count--;
            infoLabel.text = count.ToString();
        }
    }
}

