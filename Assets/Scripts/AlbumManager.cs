using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts
{
    public class AlbumManager : MonoBehaviour
    {
        [SerializeField] private PagesInfo AlbumInfo;

        private static AlbumManager Instance;
        private void Awake()
        {
            if (Instance != null)
            {
                throw new Exception("Instance is already created");
            }

            Instance = this;
        }


        public static event Action<uint, PageInfo> PageChangedEvent;

        public static uint CurrentPage_ { get; private set; } = uint.MaxValue;

        public static uint PageCount_ => (uint)Instance.AlbumInfo.Pages.Length;

        public static void LoadPage(uint index)
        {
            if (index >= PageCount_)
                throw new IndexOutOfRangeException();

            PhotoGenerator.Generate(Instance.AlbumInfo.Pages[(int)index]);
            CurrentPage_ = index;
            PageChangedEvent.Invoke(index, Instance.AlbumInfo.Pages[(int)index]);
        }
        public static void LoadNextPage()
        {
            if (CurrentPage_ == PageCount_ - 1)
                throw new IndexOutOfRangeException();

            LoadPage(CurrentPage_ + 1);
        }
        public static void LoadPreviousPage()
        {
            if(CurrentPage_==0)
                throw new IndexOutOfRangeException();

            LoadPage(CurrentPage_ - 1);
        }
    }
}
