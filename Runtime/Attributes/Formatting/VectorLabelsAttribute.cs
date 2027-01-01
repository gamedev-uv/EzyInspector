using System;
using UnityEngine;

namespace UV.EzyInspector
{
    /// <summary>
    /// Used to give custom labels to Vector members
    /// </summary>
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = true)]
    public class VectorLabelsAttribute : PropertyAttribute
    {
        public VectorLabelsAttribute(string labelX) : this(labelX, null, null, null) { }
        public VectorLabelsAttribute(string labelX, string labelY) : this(labelX, labelY, null, null) { }
        public VectorLabelsAttribute(string labelX, string labelY, string labelZ) : this(labelX, labelY, labelZ, null) { }
        public VectorLabelsAttribute(string labelX, string labelY, string labelZ, string labelW)
        {
            LabelX = labelX ?? "X";
            LabelY = labelY ?? "Y";
            LabelZ = labelZ ?? "Z"; 
            LabelW = labelW ?? "W";
        }

        public string LabelX { get; private set; }
        public string LabelY { get; private set; }
        public string LabelZ { get; private set; }
        public string LabelW { get; private set; }
    }
}