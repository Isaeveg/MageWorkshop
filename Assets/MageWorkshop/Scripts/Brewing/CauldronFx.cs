using TMPro;
using UnityEngine;

namespace MageWorkshop
{
    [RequireComponent(typeof(Cauldron))]
    public class CauldronFx : MonoBehaviour
    {
        public ParticleSystem bubbles;
        public ParticleSystem steam;
        public AudioSource bubbleLoop;
        public AudioClip explosionSound;
        public AudioClip successSound;
        public TMP_Text turnsText;

        Cauldron m_Cauldron;
        Ladle m_Ladle;
        float m_LastAngle;
        float m_Turns;
        bool m_WasExploding;
        bool m_WasSuccess;

        void Start()
        {
            m_Cauldron = GetComponent<Cauldron>();
            m_Ladle = FindFirstObjectByType<Ladle>();
        }

        void Update()
        {
            bool hasLiquid = m_Cauldron.liquidSurface.gameObject.activeSelf;
            var color = m_Cauldron.liquidRenderer.material.color;

            var bubblesMain = bubbles.main;
            bubblesMain.startColor = Color.Lerp(color, Color.white, 0.3f);
            var steamMain = steam.main;
            steamMain.startColor = Color.Lerp(Color.white, color, hasLiquid ? 0.5f : 0f);
            bubbles.transform.position = m_Cauldron.liquidSurface.position;

            if (hasLiquid && !bubbles.isPlaying)
                bubbles.Play();
            else if (!hasLiquid && bubbles.isPlaying)
                bubbles.Stop();
            bubbleLoop.volume = hasLiquid ? 0.5f : 0f;

            bool exploding = m_Cauldron.explosionEffect.isPlaying;
            if (exploding && !m_WasExploding)
                AudioSource.PlayClipAtPoint(explosionSound, transform.position);
            m_WasExploding = exploding;

            bool success = m_Cauldron.successEffect.isPlaying;
            if (success && !m_WasSuccess)
                AudioSource.PlayClipAtPoint(successSound, transform.position);
            m_WasSuccess = success;

            CountTurns(hasLiquid);
        }

        void CountTurns(bool hasLiquid)
        {
            var local = m_Ladle.tip.position - m_Cauldron.stirCenter.position;
            bool inside = new Vector2(local.x, local.z).magnitude <= m_Cauldron.stirRadius && local.y <= m_Cauldron.stirHeight;
            float angle = Mathf.Atan2(local.z, local.x) * Mathf.Rad2Deg;

            if (inside && m_Ladle.IsHeld)
                m_Turns += Mathf.DeltaAngle(m_LastAngle, angle) / 360f;
            if (!hasLiquid)
                m_Turns = 0f;
            m_LastAngle = angle;

            if (Mathf.Abs(m_Turns) < 0.25f)
                turnsText.text = "";
            else
                turnsText.text = $"Obroty: {Mathf.Abs(m_Turns):0.0}\n{(m_Turns < 0f ? "zgodnie z zegarem" : "przeciwnie do zegara")}";
        }
    }
}
