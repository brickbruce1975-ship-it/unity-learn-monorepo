using System;
using System.Reflection;

namespace UnityLearn.JuniorProgrammer.EditModeTests
{
    /// <summary>
    /// Helpers for invoking private Unity lifecycle methods (Awake, Start,
    /// Update, OnTriggerEnter, ...) and inspecting private fields from
    /// EditMode tests. The Editor does not call Start/Update in EditMode,
    /// so tests invoke them explicitly and deterministically.
    /// </summary>
    internal static class ReflectionTestUtil
    {
        private const BindingFlags InstanceNonPublic =
            BindingFlags.NonPublic | BindingFlags.Instance;

        public static void InvokePrivate(object target, string methodName, params object[] args)
        {
            var method = target.GetType().GetMethod(methodName, InstanceNonPublic);
            if (method == null)
                throw new MissingMethodException(target.GetType().Name, methodName);
            method.Invoke(target, args);
        }

        public static object GetPrivateField(object target, string fieldName)
        {
            var field = target.GetType().GetField(fieldName, InstanceNonPublic);
            if (field == null)
                throw new MissingFieldException(target.GetType().Name, fieldName);
            return field.GetValue(target);
        }

        public static void SetPrivateField(object target, string fieldName, object value)
        {
            var field = target.GetType().GetField(fieldName, InstanceNonPublic);
            if (field == null)
                throw new MissingFieldException(target.GetType().Name, fieldName);
            field.SetValue(target, value);
        }
    }
}
