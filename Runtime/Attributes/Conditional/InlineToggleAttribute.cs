using System;
using UnityEngine;

namespace UV.EzyInspector
{
    /// <summary>
    /// Used to toggle a variable on/off using an inline backing member
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class InlineToggleAttribute : PropertyAttribute
    {
        public InlineToggleAttribute(string toggleVariableName)
        {
            ToggleVariableName = toggleVariableName;
        }

        public string ToggleVariableName { get; private set; }
    }
}