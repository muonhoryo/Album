using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts.UI
{
    public class MainMenu_Start : MonoBehaviour
    {
        [SerializeField] private GameObject MainMenu;

        public void Button_Start()
        {
            WinScript.ResetCtrl();
            AlbumManager.LoadPage(0);
            MainMenu.SetActive(false);
        }
    }
}
