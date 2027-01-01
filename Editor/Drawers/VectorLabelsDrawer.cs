using UnityEditor;
using UnityEngine;

namespace UV.EzyInspector.Editors
{
    /// <summary>
    /// Draws vector fields along with their custom labels, set by <see cref="VectorLabelsAttribute"/>
    /// </summary>
    [CustomPropertyDrawer(typeof(VectorLabelsAttribute))]
    public class VectorLabelsDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            VectorLabelsAttribute labels = attribute as VectorLabelsAttribute;

            GUIContent[] guiLabels = new GUIContent[] { new(labels.LabelX), new(labels.LabelY), new(labels.LabelZ) , new(labels.LabelW)};
            switch (property.propertyType)
            {
                case SerializedPropertyType.Vector2:
                    float[] vector2 = new float[] { property.vector2Value.x, property.vector2Value.y };
                    EditorGUI.MultiFloatField(position, label, guiLabels[..2], vector2);
                    property.vector2Value = new Vector2(vector2[0], vector2[1]);
                    break;

                case SerializedPropertyType.Vector3:
                    float[] vector3 = new float[] { property.vector3Value.x, property.vector3Value.y , property.vector3Value.z};
                    EditorGUI.MultiFloatField(position, label, guiLabels[..3], vector3);
                    property.vector3Value = new Vector3(vector3[0], vector3[1], vector3[2]);
                    break;

                case SerializedPropertyType.Vector4:
                    float[] vector4 = new float[] { property.vector4Value.x, property.vector4Value.y, property.vector4Value.z, property.vector4Value.w };
                    EditorGUI.MultiFloatField(position, label, guiLabels[..4], vector4);
                    property.vector4Value = new Vector4(vector4[0], vector4[1], vector4[2], vector4[3]);
                    break;

                case SerializedPropertyType.Vector2Int:
                    int[] vector2Int = new int[] { property.vector2IntValue.x, property.vector2IntValue.y };
                    position = EditorGUI.PrefixLabel(position, label);
                    EditorGUI.MultiIntField(position, guiLabels[..2], vector2Int);
                    property.vector2IntValue = new Vector2Int(vector2Int[0], vector2Int[1]);
                    break;

                case SerializedPropertyType.Vector3Int:
                    int[] vector3Int = new int[] { property.vector3IntValue.x, property.vector3IntValue.y, property.vector3IntValue.z };
                    position = EditorGUI.PrefixLabel(position, label);
                    EditorGUI.MultiIntField(position, guiLabels[..3], vector3Int);
                    property.vector3IntValue = new Vector3Int(vector3Int[0], vector3Int[1], vector3Int[2]);
                    break;
            }
        }
    }
}