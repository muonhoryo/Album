using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class Game_PrevPage : MonoBehaviour
    {

        private void Awake()
        {
            AlbumManager.PageChangedEvent += OnLoadPage;
        }
        private void OnDestroy()
        {
            AlbumManager.PageChangedEvent-= OnLoadPage;
        }

        private void OnLoadPage(uint index, PageInfo page)
        {
            if (index == 0)
            {
                GetComponent<Button>().interactable = false;
            }
            else
            {
                GetComponent<Button>().interactable = true;
            }
        }
        public void Button_PrevPage()
        {
            if (AlbumManager.CurrentPage_ != 0)
                AlbumManager.LoadPreviousPage();
        }
    }
}
