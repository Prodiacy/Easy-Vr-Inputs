
using UnityEngine;
using UnityEngine.XR;
using System.Collections.Generic;


namespace EVI
{
    public static class Left
    {
        private static Dictionary<string, bool> lastpress = new Dictionary<string, bool>();
        private static Dictionary<string, bool> lastup = new Dictionary<string, bool>();

        #region Hold Press Up Functions
        private static bool Hold(InputFeatureUsage<bool> feature)
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            device.TryGetFeatureValue(feature, out bool value);
            return value;

        }
        private static float Value(InputFeatureUsage<float> feature)
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            device.TryGetFeatureValue(feature, out float value);
            return value;

        }
        private static bool Press(InputFeatureUsage<bool> feature)
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);

            device.TryGetFeatureValue(feature, out bool value);
            lastpress.TryGetValue(feature.name, out bool wasDown);
            lastpress[feature.name] = value;
            return value && !wasDown;

        }
        private static bool Up(InputFeatureUsage<bool> feature)
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);

            device.TryGetFeatureValue(feature, out bool value);
            lastup.TryGetValue(feature.name, out bool wasreleased);
            lastup[feature.name] = value;
            return !value && wasreleased;

        }
        #endregion

        #region Buttons
        public static bool TriggerHold() => Hold(CommonUsages.triggerButton);
        public static float TriggerValue() => Value(CommonUsages.trigger);
        public static bool TriggerPress() => Press(CommonUsages.triggerButton);
        public static bool TriggerUp() => Up(CommonUsages.triggerButton);

        public static bool GripHold() => Hold(CommonUsages.gripButton);
        public static float GripValue() => Value(CommonUsages.grip);
        public static bool GripPress() => Press(CommonUsages.gripButton);
        public static bool GripUp() => Up(CommonUsages.gripButton);

        public static bool XHold() => Hold(CommonUsages.primaryButton);
        public static bool XPress() => Press(CommonUsages.primaryButton);
        public static bool XUp() => Up(CommonUsages.primaryButton);

        public static bool YHold() => Hold(CommonUsages.secondaryButton);
        public static bool YPress() => Press(CommonUsages.secondaryButton);
        public static bool YUp() => Up(CommonUsages.secondaryButton);

        public static bool MenuHold() => Hold(CommonUsages.menuButton);
        public static bool MenuPress() => Press(CommonUsages.menuButton);
        public static bool MenuUp() => Up(CommonUsages.menuButton);

        public static bool JoyStickHold() => Hold(CommonUsages.primary2DAxisClick);
        public static bool JoyStickPress() => Press(CommonUsages.primary2DAxisClick);
        public static bool JoyStickUp() => Up(CommonUsages.primary2DAxisClick);
        #endregion

        #region Joystick
        public static Vector2 Stick()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            device.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 stickval);
            return stickval;
        }
        #endregion


    }

    public static class Right
    {
        private static Dictionary<string, bool> lastdown = new Dictionary<string, bool>();
        private static Dictionary<string, bool> lastup = new Dictionary<string, bool>();

        #region Hold Press Up Functions
        private static bool Hold(InputFeatureUsage<bool> feature)
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            device.TryGetFeatureValue(feature, out bool value);
            return value;

        }
        private static float Value(InputFeatureUsage<float> feature)
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            device.TryGetFeatureValue(feature, out float value);
            return value;

        }
        private static bool Press(InputFeatureUsage<bool> feature)
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            
            device.TryGetFeatureValue(feature, out bool value);
            lastdown.TryGetValue(feature.name, out bool wasDown);
            lastdown[feature.name] = value;
            return value && !wasDown;

        }
        private static bool Up(InputFeatureUsage<bool> feature)
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            
            device.TryGetFeatureValue(feature, out bool value);
            lastup.TryGetValue(feature.name, out bool wasreleased);
            lastup[feature.name] = value;
            return !value && wasreleased;

        }
        #endregion

        #region Buttons
        public static bool TriggerHold() => Hold(CommonUsages.triggerButton);
        public static float TriggerValue() => Value(CommonUsages.trigger);
        public static bool TriggerPress() => Press(CommonUsages.triggerButton);
        public static bool TriggerUp() => Up(CommonUsages.triggerButton);

        public static bool GripHold() => Hold(CommonUsages.gripButton);
        public static float GripValue() => Value(CommonUsages.grip);
        public static bool GripPress() => Press(CommonUsages.gripButton);
        public static bool GripUp() => Up(CommonUsages.gripButton);

        public static bool AHold() => Hold(CommonUsages.primaryButton);
        public static bool APress() => Press(CommonUsages.primaryButton);
        public static bool AUp() => Up(CommonUsages.primaryButton);

        public static bool BHold() => Hold(CommonUsages.secondaryButton);
        public static bool BPress() => Press(CommonUsages.secondaryButton);
        public static bool BUp() => Up(CommonUsages.secondaryButton);

        public static bool JoyStickHold() => Hold(CommonUsages.primary2DAxisClick);
        public static bool JoyStickPress() => Press(CommonUsages.primary2DAxisClick);
        public static bool JoyStickUp() => Up(CommonUsages.primary2DAxisClick);
        #endregion

        #region Joystick
        public static Vector2 Stick()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            device.TryGetFeatureValue(CommonUsages.primary2DAxis, out Vector2 stickval);
            return stickval;
        }
        #endregion

    }
}

