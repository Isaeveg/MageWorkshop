using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace MageWorkshop
{
    public enum PrepKind
    {
        Grind,
        Cut,
    }

    [RequireComponent(typeof(XRGrabInteractable))]
    public class PrepTool : MonoBehaviour
    {
        public PrepKind kind;
        [Tooltip("Część narzędzia, którą się uderza (tłuczek) albo kroi (ostrze).")]
        public Transform head;
        [Tooltip("Minimalna prędkość uderzenia (m/s).")]
        public float minSpeed = 0.6f;
        public AudioClip hitSound;

        public XRGrabInteractable Grab { get; private set; }
        public float Speed { get; private set; }
        public bool IsHeld => Grab.isSelected && !(Grab.firstInteractorSelecting is XRSocketInteractor);

        Vector3 m_PreviousHead;

        void Awake()
        {
            Grab = GetComponent<XRGrabInteractable>();
            m_PreviousHead = head.position;
        }

        void Update()
        {
            if (Time.deltaTime > 0f)
                Speed = (head.position - m_PreviousHead).magnitude / Time.deltaTime;
            m_PreviousHead = head.position;
        }
    }
}
