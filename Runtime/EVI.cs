
using UnityEngine;
using UnityEngine.XR;

namespace EVI
{
    public static class Left
    {
        public static bool Trigger()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            device.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerValue);
            return triggerValue;
        }
        public static bool Grip()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            device.TryGetFeatureValue(CommonUsages.gripButton, out bool gripvalue);
            return gripvalue;

        }
        public static bool XButton()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            device.TryGetFeatureValue(CommonUsages.primaryButton, out bool buttonvalue);
            return buttonvalue;
        }
        public static bool YButton()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
            device.TryGetFeatureValue(CommonUsages.secondaryButton, out bool buttonvalue);
            return buttonvalue;
        }

        
    }
    public static class Right
    {
        public static bool Trigger()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            device.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerValue);
            return triggerValue;
        }
        public static bool Grip()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            device.TryGetFeatureValue(CommonUsages.gripButton, out bool gripvalue);
            return gripvalue;

        }
        public static bool AButton()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            device.TryGetFeatureValue(CommonUsages.primaryButton, out bool buttonvalue);
            return buttonvalue;
        }
        public static bool BButton()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            device.TryGetFeatureValue(CommonUsages.secondaryButton, out bool buttonvalue);
            return buttonvalue;
        }
        
    }
}  

