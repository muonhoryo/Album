using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts
{
    public class WinScript : MonoBehaviour
    {
        public static WinScript Instance;
        public static bool IsActiveCtrl_ { get; private set; } = false;

        [SerializeField] private GameObject WinMessage;
        [SerializeField] private GameObject MainMenu;

        public WinScript()
        {
            if (Instance != null)
                throw new Exception("Instance is already created");

            Instance = this;
        }

        public static void Win()
        {
            if (!IsActiveCtrl_)
                return;
            IsActiveCtrl_ = false;
            Instance.WinMessage.SetActive(true);
            Instance.StartCoroutine(TransitToMainMenu());
        }

        public static void ResetCtrl()
        {
            IsActiveCtrl_ = true;
        }

        public static IEnumerator TransitToMainMenu()
        {
            yield return new WaitForSeconds(5);

            Instance.WinMessage.SetActive(false);
            Instance.MainMenu.SetActive(true);
        }
    }
}
