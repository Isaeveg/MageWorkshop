using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace MageWorkshop
{
    public class GameManager : MonoBehaviour
    {
        public Cauldron cauldron;
        public Customer customerPrefab;
        public Transform spawnPoint;
        public Transform counterPoint;
        public Transform exitPoint;
        public List<Recipe> recipes = new List<Recipe>();
        public TMP_Text infoText;
        public GameMenu menu;
        public Tutorial tutorial;
        public AudioClip bellSound;
        public AudioClip coinSound;
        public AudioClip failSound;

        [Header("Poziom trudności")]
        public int firstDayCustomers = 2;
        public float firstDayPatience = 180f;
        public float patienceDropPerDay = 25f;
        public float minPatience = 70f;
        public int reward = 20;
        public int startReputation = 50;

        public bool Playing { get; private set; }
        public Customer Current { get; private set; }
        public int Best => PlayerPrefs.GetInt("best", 0);

        int m_Day;
        int m_Gold;
        int m_Reputation;
        int m_Customers;
        int m_DayCustomers;
        int m_DayStartGold;
        int m_DayStartReputation;
        int m_Served;
        float m_NextCustomerTime;
        bool m_WasExploding;

        void Start()
        {
            menu.ShowMain();
            RefreshInfo();
        }

        public void NewGame(bool withTutorial)
        {
            m_Day = 0;
            m_Gold = 0;
            m_Reputation = startReputation;
            tutorial.Begin(withTutorial);
            NextDay();
        }

        public void NextDay()
        {
            m_Day++;
            m_Customers = 0;
            m_Served = 0;
            m_DayCustomers = firstDayCustomers + m_Day - 1;
            m_DayStartGold = m_Gold;
            m_DayStartReputation = m_Reputation;
            m_NextCustomerTime = Time.time + 2f;
            Playing = true;
            menu.Hide();
        }

        void Update()
        {
            if (!Playing)
                return;

            bool exploding = cauldron.explosionEffect.isPlaying;
            if (exploding && !m_WasExploding)
                m_Reputation = Mathf.Max(0, m_Reputation - 5);
            m_WasExploding = exploding;

            if (Current == null && Time.time >= m_NextCustomerTime)
            {
                if (m_Reputation <= 0)
                    EndGame();
                else if (m_Customers < m_DayCustomers)
                    SpawnCustomer();
                else
                    EndDay();
            }

            RefreshInfo();
        }

        void SpawnCustomer()
        {
            int pool = Mathf.Min(recipes.Count, m_Day + 1);
            var order = tutorial.Active ? recipes[0] : recipes[Random.Range(0, pool)];
            float patience = Mathf.Max(minPatience, firstDayPatience - patienceDropPerDay * (m_Day - 1));
            if (tutorial.Active)
                patience = 999f;

            Current = Instantiate(customerPrefab, spawnPoint.position, spawnPoint.rotation);
            Current.Init(this, order, patience, counterPoint.position, exitPoint.position);
        }

        public void CustomerArrived(Customer customer)
        {
            cauldron.recipe = customer.Order;
            cauldron.SendMessage("ResetBrew");
            AudioSource.PlayClipAtPoint(bellSound, customer.transform.position);
        }

        public void CustomerLeft(Customer customer, bool correct)
        {
            if (correct)
            {
                int tip = Mathf.RoundToInt(reward * customer.PatienceLeft);
                m_Gold += reward + tip;
                m_Reputation = Mathf.Min(100, m_Reputation + 5);
                m_Served++;
                AudioSource.PlayClipAtPoint(coinSound, customer.transform.position);
            }
            else
            {
                m_Reputation = Mathf.Max(0, m_Reputation - 10);
                AudioSource.PlayClipAtPoint(failSound, customer.transform.position);
                Haptics.PulseAll(0.5f, 0.3f);
            }

            m_Customers++;
            Current = null;
            m_NextCustomerTime = Time.time + 3f;
            tutorial.CustomerServed();
        }

        void EndDay()
        {
            Playing = false;
            SaveBest();
            menu.ShowSummary($"Dzień {m_Day} zakończony",
                $"Obsłużeni klienci: {m_Served}/{m_DayCustomers}\n" +
                $"Zarobek: {m_Gold - m_DayStartGold} zł (razem {m_Gold} zł)\n" +
                $"Reputacja: {m_Reputation} ({m_Reputation - m_DayStartReputation:+0;-0;0})\n" +
                $"Rekord: {Best} zł", true);
        }

        void EndGame()
        {
            Playing = false;
            SaveBest();
            menu.ShowSummary("Koniec gry", $"Reputacja spadła do zera.\nDzień: {m_Day}\nZłoto: {m_Gold} zł\nRekord: {Best} zł", false);
        }

        void SaveBest()
        {
            if (m_Gold > Best)
            {
                PlayerPrefs.SetInt("best", m_Gold);
                PlayerPrefs.Save();
            }
        }

        public void Quit()
        {
            Playing = false;
            SaveBest();
            if (Current != null)
                Destroy(Current.gameObject);
            Current = null;
            tutorial.Begin(false);
            menu.ShowMain();
            RefreshInfo();
        }

        void RefreshInfo()
        {
            if (!Playing)
            {
                infoText.text = $"<b>Pracownia alchemika</b>\nRekord: {Best} zł";
                return;
            }
            infoText.text = $"<b>Dzień {m_Day}</b>  klient {Mathf.Min(m_Customers + 1, m_DayCustomers)}/{m_DayCustomers}\n" +
                $"Złoto: {m_Gold} zł\nReputacja: {m_Reputation}/100";
        }
    }
}
