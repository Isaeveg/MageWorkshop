using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace MageWorkshop
{
    [RequireComponent(typeof(Ingredient))]
    public class Preparable : MonoBehaviour
    {
        public PrepKind kind;
        [Tooltip("Ile uderzeń tłuczkiem albo cięć nożem potrzeba.")]
        public int hitsNeeded = 4;
        public IngredientDefinition prepared;
        public GameObject wholeModel;
        public GameObject preparedModel;

        public static int PreparedCount;
        public bool IsPrepared => m_Hits >= hitsNeeded;

        Ingredient m_Ingredient;
        IngredientDefinition m_Raw;
        XRGrabInteractable m_Grab;
        Rigidbody m_Body;
        PrepStation m_Station;
        Vector3 m_LastPosition;
        int m_Hits;

        void Awake()
        {
            m_Ingredient = GetComponent<Ingredient>();
            m_Raw = m_Ingredient.definition;
            m_Grab = GetComponent<XRGrabInteractable>();
            m_Body = GetComponent<Rigidbody>();
            m_LastPosition = transform.position;
        }

        void Update()
        {
            if ((transform.position - m_LastPosition).magnitude > 0.5f)
                Restore();
            m_LastPosition = transform.position;

            if (!m_Grab.isSelected)
                m_Body.isKinematic = m_Station != null;
        }

        void OnTriggerEnter(Collider other)
        {
            var station = other.GetComponentInParent<PrepStation>();
            if (station != null && other.isTrigger && station.kind == kind)
                m_Station = station;

            var tool = other.GetComponentInParent<PrepTool>();
            if (tool == null || tool.kind != kind || m_Station == null || IsPrepared || !tool.IsHeld || tool.Speed < tool.minSpeed)
                return;

            m_Hits++;
            Haptics.Pulse(tool.Grab, 0.6f, 0.08f);
            m_Station.hitEffect.Play();
            AudioSource.PlayClipAtPoint(tool.hitSound, transform.position);

            if (IsPrepared)
            {
                m_Ingredient.definition = prepared;
                wholeModel.SetActive(false);
                preparedModel.SetActive(true);
                PreparedCount++;
            }
            else
            {
                wholeModel.transform.localScale = Vector3.one * (1f - 0.5f * m_Hits / hitsNeeded);
            }
        }

        void OnTriggerExit(Collider other)
        {
            if (m_Station != null && other.isTrigger && other.GetComponentInParent<PrepStation>() == m_Station)
                m_Station = null;
        }

        void Restore()
        {
            m_Hits = 0;
            m_Station = null;
            m_Ingredient.definition = m_Raw;
            wholeModel.transform.localScale = Vector3.one;
            wholeModel.SetActive(true);
            preparedModel.SetActive(false);
        }
    }
}
