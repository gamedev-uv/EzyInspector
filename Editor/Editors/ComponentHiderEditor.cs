using UnityEditor;
using UnityEngine;

namespace UV.EzyInspector.Editors
{
    /// <summary>
    /// Custom editor for <see cref="ComponentHider"/>
    /// </summary>
    [CustomEditor(typeof(ComponentHider))]
    public class ComponentHiderEditor : Editor
    {
        Texture _visibleIcon, _notVisibleIcon;

        public Texture GetIcon(Component component)
        {
            return AssetPreview.GetMiniThumbnail(component);
        }

        private void OnEnable()
        {
            _visibleIcon = EditorGUIUtility.IconContent("scenevis_visible_hover@2x").image;
            _notVisibleIcon = EditorGUIUtility.IconContent("SceneViewVisibility@2x").image;
        }

        public override void OnInspectorGUI()
        {
            ComponentHider hider = target as ComponentHider;

            Component[] components = hider.GetComponents<Component>();
            for (int i = 0; i < components.Length; i++)
            {
                Component component = components[i];
                if (component == hider) continue;

                bool isHidden = component.hideFlags.HasFlag(HideFlags.HideInInspector);

                using (new GUILayout.HorizontalScope(EditorStyles.helpBox))
                {
                    GUILayout.Box(GetIcon(component), GUILayout.Height(EditorGUIUtility.singleLineHeight), GUILayout.Width(EditorGUIUtility.singleLineHeight));
                    GUILayout.Label(component.GetType().Name, EditorStyles.boldLabel);
                    GUILayout.FlexibleSpace();

                    GUILayout.Label("|");
                    if (GUILayout.Button(isHidden ? _notVisibleIcon : _visibleIcon, 
                        EditorStyles.iconButton))
                    {
                        isHidden = !isHidden;

                        if (isHidden)
                            hider.HideComponent(component);
                        else
                            hider.UnHideComponent(component);

                        EditorUtility.SetDirty(component);
                        serializedObject.Update();
                    }
                }
            }
        }
    }
}