
using UnityEngine;
using UnityEngine.XR;


namespace EVI
{
    public static class Left
    {
        #region LeftVars
        private static bool Ltriggerwasdown = false;
        private static bool Lgripwasdown = false;
        private static bool Lxwasdown = false;
        private static bool Lywasdown = false;
        private static bool LMenuWasDown = false;
        private static bool LJoyStickWasDown = false;
        #endregion



        #region buttons

        public static bool TriggerHold()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            device.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerValue);
            return triggerValue;
        }
        public static bool TriggerPress()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            device.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerValue);

            bool pressed = triggerValue && !Ltriggerwasdown;
            Ltriggerwasdown = triggerValue;
            return pressed;
        }

        public static bool GripHold()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            device.TryGetFeatureValue(CommonUsages.gripButton, out bool gripvalue);
            return gripvalue;

        }
        public static bool GripPress()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            device.TryGetFeatureValue(CommonUsages.gripButton, out bool gripvalue);

            bool pressed = gripvalue && !Lgripwasdown;
            Lgripwasdown = gripvalue;
            return pressed;

        }
        public static bool XButtonHold()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            device.TryGetFeatureValue(CommonUsages.primaryButton, out bool buttonvalue);
            return buttonvalue;
        }
        public static bool XButtonPress()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            device.TryGetFeatureValue(CommonUsages.primaryButton, out bool buttonvalue);

            bool pressed = buttonvalue && !Lxwasdown;
            Lxwasdown = buttonvalue;
            return pressed;

        }
        public static bool YButtonHold()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            device.TryGetFeatureValue(CommonUsages.secondaryButton, out bool buttonvalue);
            return buttonvalue;
        }
        public static bool YButtonPress()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            device.TryGetFeatureValue(CommonUsages.secondaryButton, out bool buttonvalue);

            bool pressed = buttonvalue && !Lywasdown;
            Lywasdown = buttonvalue;
            return pressed;
        }
        public static bool MenuButtonHold()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            device.TryGetFeatureValue(CommonUsages.menuButton, out bool buttonvalue);
            return buttonvalue;
        }
        public static bool MenuButtonPress()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            device.TryGetFeatureValue(CommonUsages.menuButton, out bool buttonvalue);

            bool pressed = buttonvalue && !LMenuWasDown;
            LMenuWasDown = buttonvalue;
            return pressed;
        }
        public static bool JoystickPress()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            device.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out bool buttonvalue);

            bool pressed = buttonvalue && !LJoyStickWasDown;
            LJoyStickWasDown = buttonvalue;
            return pressed;
        }
        public static bool JoystickHold()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            device.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out bool buttonvalue);
            return buttonvalue;
        }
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
        #region RightVars
        private static bool Rtriggerwasdown = false;
        private static bool Rgripwasdown = false;
        private static bool Rawasdown = false;
        private static bool Rbwasdown = false;

        private static bool RJoyStickWasDown = false;
        #endregion

        #region buttons
        public static bool Trigger()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            device.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerValue);
            return triggerValue;
        }
        public static bool TriggerPress()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            device.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerValue);

            bool pressed = triggerValue && !Rtriggerwasdown;
            Rtriggerwasdown = triggerValue;
            return pressed;
        }
        public static bool Grip()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            device.TryGetFeatureValue(CommonUsages.gripButton, out bool gripvalue);
            return gripvalue;

        }
        public static bool GripPress()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            device.TryGetFeatureValue(CommonUsages.gripButton, out bool gripvalue);

            bool pressed = gripvalue && !Rgripwasdown;
            Rgripwasdown = gripvalue;
            return pressed;

        }
        public static bool AButton()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            device.TryGetFeatureValue(CommonUsages.primaryButton, out bool buttonvalue);
            return buttonvalue;
        }
        public static bool AButtonPress()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            device.TryGetFeatureValue(CommonUsages.primaryButton, out bool buttonvalue);

            bool pressed = buttonvalue && !Rawasdown;
            Rawasdown = buttonvalue;
            return pressed;

        }
        public static bool BButton()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            device.TryGetFeatureValue(CommonUsages.secondaryButton, out bool buttonvalue);
            return buttonvalue;
        }
        public static bool BButtonPress()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            device.TryGetFeatureValue(CommonUsages.secondaryButton, out bool buttonvalue);

            bool pressed = buttonvalue && !Rbwasdown;
            Rbwasdown = buttonvalue;
            return pressed;
        }
        public static bool JoystickClick()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            device.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out bool buttonvalue);
            return buttonvalue;
        }
        public static bool JoystickPress()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            device.TryGetFeatureValue(CommonUsages.primary2DAxisClick, out bool buttonvalue);

            bool pressed = buttonvalue && !RJoyStickWasDown;
            RJoyStickWasDown = buttonvalue;
            return pressed;
        }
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

