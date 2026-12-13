using TMPro;
using UnityEngine;

namespace MageWorkshop
{
    public class Customer : MonoBehaviour
    {
        public float walkSpeed = 1.2f;
        public Transform patienceBar;
        public Renderer patienceRenderer;
        public TMP_Text orderText;
        public Renderer bodyRenderer;

        public Recipe Order { get; private set; }
        public bool Waiting => m_Arrived && !m_Leaving;
        public float PatienceLeft => Mathf.Clamp01(m_Patience / m_MaxPatience);

        GameManager m_Game;
        Vector3 m_Counter;
        Vector3 m_Exit;
        Vector3 m_BarScale;
        float m_Patience;
        float m_MaxPatience;
        bool m_Arrived;
        bool m_Leaving;

        public void Init(GameManager game, Recipe order, float patience, Vector3 counter, Vector3 exit)
        {
            m_Game = game;
            Order = order;
            m_Patience = m_MaxPatience = patience;
            m_Counter = counter;
            m_Exit = exit;
            m_BarScale = patienceBar.localScale;
            patienceBar.parent.gameObject.SetActive(false);
            orderText.text = "";
            bodyRenderer.material.color = Random.ColorHSV(0f, 1f, 0.4f, 0.7f, 0.4f, 0.8f);
        }

        void Update()
        {
            var target = m_Leaving ? m_Exit : m_Counter;
            transform.position = Vector3.MoveTowards(transform.position, target, walkSpeed * Time.deltaTime);
            var direction = target - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(direction);

            if (m_Leaving)
            {
                if (direction.sqrMagnitude < 0.0001f)
                    Destroy(gameObject);
                return;
            }

            if (!m_Arrived)
            {
                if (direction.sqrMagnitude < 0.0001f)
                    Arrive();
                return;
            }

            m_Patience -= Time.deltaTime;
            patienceBar.localScale = new Vector3(m_BarScale.x * PatienceLeft, m_BarScale.y, m_BarScale.z);
            patienceRenderer.material.color = Color.Lerp(Color.red, Color.green, PatienceLeft);

            if (m_Patience <= 0f)
            {
                Leave("Za długo!");
                m_Game.CustomerLeft(this, false);
            }
        }

        void Arrive()
        {
            m_Arrived = true;
            var toPlayer = -transform.position;
            toPlayer.y = 0f;
            transform.rotation = Quaternion.LookRotation(toPlayer);
            patienceBar.parent.gameObject.SetActive(true);
            orderText.text = $"Poproszę:\n<b>{Order.displayName}</b>";
            m_Game.CustomerArrived(this);
        }

        public void Serve(Recipe potion)
        {
            bool correct = potion == Order;
            Leave(correct ? "Dziękuję!" : "To nie to!");
            m_Game.CustomerLeft(this, correct);
        }

        void Leave(string message)
        {
            m_Leaving = true;
            orderText.text = message;
            patienceBar.parent.gameObject.SetActive(false);
        }
    }
}
