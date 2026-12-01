using UnityEngine;
using System.Collections.Generic;

namespace UV.EzyInspector
{
    /// <summary>
    /// Component which is used to hide components in the inspector.
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("UV/Ezy Inspector/Component Hider")]
    public class ComponentHider : MonoBehaviour
    {
        [field: SerializeField] public List<Component> HiddenComponents { get; private set; }

        public void HideComponent(Component component, bool add = true)
        {
            if (component == null) return;
            component.hideFlags |= HideFlags.HideInInspector;

            if (add)
                HiddenComponents.Add(component);
        }

        public void UnHideComponent(Component component, bool remove = true)
        {
            if (component == null) return;
            component.hideFlags &= ~HideFlags.HideInInspector;

            if (remove)
                HiddenComponents.Remove(component);
        }
    }
}