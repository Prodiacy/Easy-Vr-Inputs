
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
        
    }
    public static class Right
    {
        public static bool Trigger()
        {
            var device = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
            device.TryGetFeatureValue(CommonUsages.triggerButton, out bool triggerValue);
            return triggerValue;
        }
        
    }
}  

