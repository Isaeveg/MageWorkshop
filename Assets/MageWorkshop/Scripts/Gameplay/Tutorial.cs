using TMPro;
using UnityEngine;

namespace MageWorkshop
{
    public class Tutorial : MonoBehaviour
    {
        public GameManager game;
        public RecipeBook book;
        public Vial vial;
        public TMP_Text hintText;

        public bool Active { get; private set; }

        static readonly string[] k_Hints =
        {
            "Klient zamówił Eliksir zdrowia.\nWeź księgę receptur z lady i sprawdź skład.\nStrony przewracasz drążkiem w lewo / w prawo.",
            "Weź korzeń mandragory z półki po prawej,\npołóż go w moździerzu na stole i uderzaj tłuczkiem.",
            "Utłucz drugi korzeń i wrzuć oba do kotła.\nPotem nalej wody źródlanej, przechylając butelkę,\ni mieszaj chochlą. Postęp widać na tablicy zamówienia.",
            "Eliksir gotowy!\nZanurz fiolkę w kotle, a potem zatknij ją korkiem.",
            "Podaj zatkaną fiolkę klientowi.",
        };

        int m_Step;
        int m_PreparedAtStart;

        public void Begin(bool active)
        {
            Active = active;
            m_Step = 0;
            m_PreparedAtStart = Preparable.PreparedCount;
            ShowHint("");
        }

        void Update()
        {
            if (!Active || game.Current == null || !game.Current.Waiting)
            {
                ShowHint("");
                return;
            }

            if (m_Step == 0 && book.IsHeld)
                m_Step = 1;
            if (m_Step == 1 && Preparable.PreparedCount > m_PreparedAtStart)
                m_Step = 2;
            if (m_Step <= 2 && Vial.PotionReady(game.cauldron))
                m_Step = 3;
            if (m_Step == 3 && vial.Ready)
                m_Step = 4;

            ShowHint(k_Hints[m_Step]);
        }

        void ShowHint(string hint)
        {
            hintText.text = hint;
            hintText.transform.parent.gameObject.SetActive(hint != "");
        }

        public void CustomerServed()
        {
            if (Active)
                Begin(false);
        }
    }
}
