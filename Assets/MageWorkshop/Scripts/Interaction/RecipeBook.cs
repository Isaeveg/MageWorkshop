using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace MageWorkshop
{
    [RequireComponent(typeof(XRGrabInteractable))]
    public class RecipeBook : MonoBehaviour
    {
        public List<Recipe> recipes = new List<Recipe>();
        public TMP_Text leftPage;
        public TMP_Text rightPage;
        public AudioClip pageSound;

        public bool IsHeld => m_Grab.isSelected && !(m_Grab.firstInteractorSelecting is XRSocketInteractor);

        XRGrabInteractable m_Grab;
        InputAction m_Flip;
        int m_Page;
        bool m_Released = true;

        void Awake()
        {
            m_Grab = GetComponent<XRGrabInteractable>();
            m_Flip = new InputAction("Flip", InputActionType.Value, "<XRController>/{Primary2DAxis}", expectedControlType: "Vector2");
            m_Flip.Enable();
            ShowPage();
        }

        void OnDestroy()
        {
            m_Flip.Dispose();
        }

        void Update()
        {
            if (!IsHeld)
                return;

            float x = m_Flip.ReadValue<Vector2>().x;
            if (m_Released && Mathf.Abs(x) > 0.7f)
            {
                m_Released = false;
                int page = Mathf.Clamp(m_Page + (x > 0f ? 1 : -1), 0, recipes.Count);
                if (page != m_Page)
                {
                    m_Page = page;
                    ShowPage();
                    AudioSource.PlayClipAtPoint(pageSound, transform.position);
                    Haptics.Pulse(m_Grab, 0.2f, 0.05f);
                }
            }
            else if (Mathf.Abs(x) < 0.3f)
            {
                m_Released = true;
            }
        }

        void ShowPage()
        {
            var text = new StringBuilder();
            if (m_Page == 0)
            {
                leftPage.text = "<b>Księga receptur</b>\n\nDrążek w prawo — następna strona\nDrążek w lewo — poprzednia\n\nBłędna kolejność kroków kończy się wybuchem kotła!";
                for (int i = 0; i < recipes.Count; i++)
                    text.AppendLine($"{i + 1}. {recipes[i].displayName}");
                rightPage.text = text.ToString();
                return;
            }

            var recipe = recipes[m_Page - 1];
            leftPage.text = $"<b><color=#{ColorUtility.ToHtmlStringRGB(recipe.resultColor)}>{recipe.displayName}</color></b>\n\nStrona {m_Page}/{recipes.Count}";
            for (int i = 0; i < recipe.steps.Count; i++)
                text.AppendLine($"{i + 1}. {recipe.steps[i].Describe()}");
            rightPage.text = text.ToString();
        }
    }
}
