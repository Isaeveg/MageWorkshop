using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace MageWorkshop
{
    [RequireComponent(typeof(XRGrabInteractable))]
    public class Vial : MonoBehaviour
    {
        public Renderer liquid;
        public GameObject cork;
        public AudioClip fillSound;
        public AudioClip corkSound;

        public Recipe Potion { get; private set; }
        public bool Corked => cork.activeSelf;
        public bool Ready => Potion != null && Corked;

        XRGrabInteractable m_Grab;

        void Awake()
        {
            m_Grab = GetComponent<XRGrabInteractable>();
            Empty();
        }

        public static bool PotionReady(Cauldron cauldron)
        {
            return cauldron.liquidSurface.gameObject.activeSelf && cauldron.liquidRenderer.material.color == cauldron.recipe.resultColor;
        }

        void OnTriggerStay(Collider other)
        {
            var cauldron = other.GetComponent<Cauldron>();
            if (cauldron == null || Potion != null || !PotionReady(cauldron))
                return;
            if (transform.position.y > cauldron.liquidSurface.position.y + 0.05f)
                return;

            Potion = cauldron.recipe;
            liquid.material.color = Potion.resultColor;
            liquid.gameObject.SetActive(true);
            AudioSource.PlayClipAtPoint(fillSound, transform.position);
            Haptics.Pulse(m_Grab, 0.3f, 0.2f);
        }

        void OnTriggerEnter(Collider other)
        {
            var corkItem = other.GetComponentInParent<Cork>();
            if (corkItem != null && Potion != null && !Corked)
            {
                cork.SetActive(true);
                corkItem.GetComponent<ReturnHome>().SendHome();
                AudioSource.PlayClipAtPoint(corkSound, transform.position);
                Haptics.Pulse(m_Grab, 0.4f, 0.1f);
            }

            var customer = other.GetComponentInParent<Customer>();
            bool heldByHand = m_Grab.isSelected && !(m_Grab.firstInteractorSelecting is XRSocketInteractor);
            if (customer != null && heldByHand && Ready && customer.Waiting)
            {
                customer.Serve(Potion);
                Empty();
            }
        }

        void Empty()
        {
            Potion = null;
            liquid.gameObject.SetActive(false);
            cork.SetActive(false);
        }
    }
}
