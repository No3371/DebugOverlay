
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BAStudio.DebugOverlay
{
    public interface IDebugOverlayItem {}
    public interface IFilteredDebugOverlayItem
    {
        bool Included (string filter);
    }

    public class DebugOverlay : MonoBehaviour
    {
        public static DebugOverlay Instance { get; private set;}
        private bool shown;
        public bool Shown
        {
            get => shown;
            set
            {
                shown = value;
            }
        }

        public bool SkipUpdate { get; set; }
        string ActiveFilter { get; set; }
        public MonoBehaviour[] defaultItemTypes;

        void Awake ()
        {
            Instance = this;
            Prefabs = new ();
            // Prefabs[typeof(DebugLabel)] = prefabLabel.gameObject;
            // Prefabs[typeof(DebugNamedLabel)] = prefabNamedLabel.gameObject;
            // Prefabs[typeof(DebugInput)] = prefabInput.gameObject;
            // Prefabs[typeof(DebugSlider)] = prefabSlider.gameObject;
            // Prefabs[typeof(DebugToggle)] = prefabToggle.gameObject;
            // Prefabs[typeof(DebugButton)] = prefabButton.gameObject;
            // Prefabs[typeof(DebugMultiButtons)] = prefabMultiButtons.gameObject;
            // Prefabs[typeof(DebugPageLink)] = prefabPageLink.gameObject;
            // Prefabs[typeof(DebugButtonRow)] = prefabButtonRow.gameObject;
            foreach (var item in defaultItemTypes)
                Prefabs[item.GetType()] = item.gameObject;
            Pages = new ();
            PageStack = new();
            GetOrAddPage("");
            OpenPage("");

        }

        public void RegisterItemType<T> (GameObject prefab) where T : MonoBehaviour
        {
            Prefabs[typeof(T)] = prefab;
        }

        [ContextMenu("Test Items")]
        void SetupTestItems ()
        {
            var slider = GetOrAddItem<DebugSlider>("dbg_slider");
            slider.Setup("Test Slider", 0.5f, value => Debug.Log($"Slider: {value}"));

            var input = GetOrAddItem<DebugInput>("dbg_input");
            input.Setup("Input", (v) => Debug.Log(v));

            var toggle = GetOrAddItem<DebugToggle>("dbg_toggle");
            toggle.Setup("Toggle", false, (v) => Debug.Log(v));
        }

        public GameObject navBar;
        public TMPro.TextMeshProUGUI navPathLabel;
        public Button buttonNavRoot, buttonNavPrev;
        internal static Dictionary<Type, GameObject> Prefabs { get; set; }
        public DebugOverlayPage pagePrefab;
        public DebugLabel prefabLabel;  
        public DebugNamedLabel prefabNamedLabel;
        public DebugInput prefabInput;
        public DebugSlider prefabSlider;
        public DebugToggle prefabToggle;
        public DebugButton prefabButton;
        public DebugButtonRow prefabButtonRow;
        public DebugMultiButtons prefabMultiButtons;
        public DebugPageLink prefabPageLink;
        public DebugOverlayPage ActivePage { get; set; }
        Dictionary<string, DebugOverlayPage> Pages { get; set; }
        Stack<string> PageStack;

        public DebugOverlayPage GetOrAddPage (string id)
        {
            if (Pages.TryGetValue(id, out var page))
                return page;
            
            page = GameObject.Instantiate<DebugOverlayPage>(pagePrefab, this.transform);
            page.PageId = id;
            Pages[id] = page;
            return page;
        }

        public void OpenPage (string pageId)
        {
            ActivePage?.gameObject?.SetActive(false);
            if (ActivePage != null) PageStack.Push(ActivePage.PageId);
            ActivePage = GetOrAddPage(pageId);
            ActivePage?.gameObject?.SetActive(true);
            navBar.SetActive(ActivePage.PageId != "");

            if (string.IsNullOrWhiteSpace(ActiveFilter) == false)
                Filter(ActiveFilter);
        }
        public void NavPrev ()
        {
            var last = PageStack.Pop();
            OpenPage(last);
        }
        public void NavRoot ()
        {
            OpenPage("");
            PageStack.Clear();
        }

        public static T GetOrAddDefaultPageItem<T> (string id) where T : MonoBehaviour
        {
            return Instance.Pages[""].GetOrAddItem<T>(id);
        }

        public static void RemoveDefaultPageItem (string id)
        {
            Instance.Pages[""].RemoveItem(id);
        }
        
        public T GetOrAddItem<T> (string id) where T : MonoBehaviour
        {
            return Pages[""].GetOrAddItem<T>(id);
        }

        public T GetOrAddItem<T> (string id, Action<T> setup) where T : MonoBehaviour
        {
            return Pages[""].GetOrAddItem<T>(id, setup);
        }

        public void RemoveItem (string id)
        {
            Pages[""].RemoveItem(id);
        }

        public void Filter (string filter)
        {
            ActiveFilter = filter;
            foreach (var it in ActivePage.Items)
            {
                if (string.IsNullOrWhiteSpace(filter))
                    it.Value.gameObject.SetActive(true);

                bool included = it.Value is IFilteredDebugOverlayItem filtered
                    && filtered.Included(filter);
                it.Value.gameObject.SetActive(included);
            }
        }
    }
}