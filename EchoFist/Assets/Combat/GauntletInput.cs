using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR;

namespace EchoFist.Combat
{
    public sealed class GauntletInput : MonoBehaviour
    {
        [SerializeField] bool leftHand;
        [SerializeField] UnityEvent onCast = new UnityEvent();
        readonly RunicGauntlet gauntlet = new RunicGauntlet();

        void OnDisable() => gauntlet.TrackingLost();

        void Update()
        {
            var head = InputDevices.GetDeviceAtXRNode(XRNode.Head);
            var hand = InputDevices.GetDeviceAtXRNode(leftHand ? XRNode.LeftHand : XRNode.RightHand);
            if (!head.TryGetFeatureValue(CommonUsages.isTracked, out bool h) || !h ||
                !hand.TryGetFeatureValue(CommonUsages.isTracked, out bool c) || !c ||
                !head.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 origin) ||
                !head.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion rotation) ||
                !hand.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 position))
            {
                gauntlet.TrackingLost();
                return;
            }
            float reach = Vector3.Dot(position - origin, rotation * Vector3.forward);
            if (gauntlet.TryCast(reach, Time.time)) onCast.Invoke();
        }
    }
}
