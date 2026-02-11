using System;
using System.Collections.Generic;
using UnityEngine;

namespace BAStudio.DebugOverlay
{
    public class DebugOverlayPage : MonoBehaviour
    {
        public string PageId { get; internal set; }
        internal Dictionary<string, MonoBehaviour> Items { get; set; }
        public Transform ContentContainer;
        void Awake ()
        {
            Items = new ();
        }

        public T GetOrAddItem<T> (string id) where T : MonoBehaviour
        {
            if (Items.TryGetValue(id, out var item))
            {
                if (item is T typed)
                    return typed;
                else
                    throw new System.Exception($"Wrong type for the debug item. Getting {typeof(T).Name} but the item is {item.GetType().Name}");
            }

            var it = GameObject.Instantiate<T>(DebugOverlay.Prefabs[typeof(T)].GetComponent<T>(), ContentContainer);
            Items.Add(id, it);
            return it;

            // switch (typeof(T))
            // {
            //     case Type t when t == typeof(DebugLabel):
            //     {
            //         var it = GameObject.Instantiate<DebugLabel>(prefabLabel, ContentContainer) as T;
            //         Items.Add(id, it);
            //         return it;
            //     }
            //     case Type t when t == typeof(DebugNamedLabel):
            //     {
            //         var it = GameObject.Instantiate<DebugNamedLabel>(prefabNamedLabel, ContentContainer) as T;
            //         Items.Add(id, it);
            //         return it;
            //     }
            //     case Type t when t == typeof(DebugButton):
            //     {
            //         var it = GameObject.Instantiate<DebugButton>(prefabButton, ContentContainer) as T;
            //         Items.Add(id, it);
            //         return it;
            //     }
            //     case Type t when t == typeof(DebugMultiButtons):
            //     {
            //         var it = GameObject.Instantiate<DebugMultiButtons>(prefabMultiButtons, ContentContainer) as T;
            //         Items.Add(id, it);
            //         return it;
            //     }
            //     case Type t when t == typeof(DebugToggle):
            //     {
            //         var it = GameObject.Instantiate<DebugToggle>(prefabToggle, ContentContainer) as T;
            //         Items.Add(id, it);
            //         return it;
            //     }
            //     case Type t when t == typeof(DebugSlider):
            //     {
            //         var it = GameObject.Instantiate<DebugSlider>(prefabSlider, ContentContainer) as T;
            //         Items.Add(id, it);
            //         return it;
            //     }
            //     case Type t when t == typeof(DebugInput):
            //     {
            //         var it = GameObject.Instantiate<DebugInput>(prefabInput, ContentContainer) as T;
            //         Items.Add(id, it);
            //         return it;
            //     }
            //     default:
            //         throw new Exception()
            // }
        }

        public T GetOrAddItem<T> (string id, Action<T> setup) where T : MonoBehaviour
        {
            if (Items.TryGetValue(id, out var item))
            {
                if (item is T typed)
                    return typed;
                else
                    throw new System.Exception($"Wrong type for the debug item. Getting {typeof(T).Name} but the item is {item.GetType().Name}");
            }

            var it = GameObject.Instantiate<T>(DebugOverlay.Prefabs[typeof(T)].GetComponent<T>(), ContentContainer);
            Items.Add(id, it);
            setup?.Invoke(it);
            return it;
        }

        public void RemoveItem (string id)
        {
            if (Items.TryGetValue(id, out var it))
            {
                Items.Remove(id);
                GameObject.Destroy(it);
            }
        }

    }
}