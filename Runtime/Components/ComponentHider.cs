using UnityEngine;

namespace UV.EzyInspector
{
    /// <summary>
    /// Component which is used to hide components in the inspector.
    /// </summary>
    [HideMonoGUI]
    [DisallowMultipleComponent]
    [AddComponentMenu("UV/Ezy Inspector/Component Hider")]
    public class ComponentHider : MonoBehaviour
    {
        public void HideComponent(Component component)
        {
            if (component != null) 
                component.hideFlags |= HideFlags.HideInInspector;
        }

        public void UnHideComponent(Component component)
        {
            if (component != null) 
                component.hideFlags &= ~HideFlags.HideInInspector;
        }
    }
}