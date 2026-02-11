using UnityEngine;
using UnityEngine.UI;

namespace BAStudio.DebugOverlay
{
    public class DebugTexture : MonoBehaviour
    {
        public TMPro.TextMeshProUGUI nameLabel;
        public UnityEngine.UI.RawImage image;
        public LayoutElement layoutElement;
        public virtual void Setup (string name, Texture2D texture)
        {
            if (nameLabel.text != name) nameLabel.text = name;
            Setup(texture);
        }
        public virtual void Setup (Texture2D texture)
        {
            image.texture = texture;
            layoutElement.preferredHeight = texture.height * (this.transform as RectTransform).rect.width / texture.width;
        }
        public void TryDispose ()
        {
            if (image.texture != null)
            {
                Destroy(image.texture);
            }
        }
    }
}