using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts
{
    public class PhotoManager : MonoBehaviour
    {
        public GraphicRaycaster Raycaster;

        public static PhotoManager Instance = null;

        private static SortedList<uint, Photo> Photos = new SortedList<uint, Photo>();

        public PhotoManager()
        {
            if (Instance != null)
            {
                throw new Exception("Instance is already created");
            }

            Instance = this;
        }

        public static void Swap(Photo first, Photo second)
        {
            var info_1 = first.GetContentInfo();
            first.SetContent(second.GetContentInfo());
            second.SetContent(info_1);
            CheckPhotoOrder();
        }

        public static void CheckPhotoOrder()
        {
            uint photoOrder = 0;

            foreach(var  photo in Photos)
            {
                if (photo.Value.GetContentOrder() < photoOrder)
                    return;

                photoOrder = photo.Value.GetContentOrder();
            }
            WinScript.Win();
        }

        public static void InsertPhoto(Photo photo)
        {
            Photos.Add(photo.GetPhotoOrder(), photo);
        }
        public static void RemovePhoto(Photo photo)
        {
            Photos.Remove(photo.GetPhotoOrder());
        }
    }
}
