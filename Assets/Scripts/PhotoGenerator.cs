using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts
{
    public class PhotoGenerator : MonoBehaviour
    {
        [SerializeField] private GameObject PhotoPrefab;
        [SerializeField] private GameObject PhotosParent;

        private static PhotoGenerator Instance;

        private void Awake()
        {
            if (Instance != null)
            {
                throw new Exception("Instance is already created");
            }

            Instance = this;
        }

        public static void Generate(PageInfo photos)
        {
            var count= Instance.PhotosParent.transform.childCount;
            for(int i=0;i<count;i++)
            {
                GameObject.DestroyImmediate(Instance.PhotosParent.transform.GetChild(0).gameObject);
            }

            for(uint i = 0; i < photos.Photoes.Length; i++)
            {
                var photoObj = Instantiate(Instance.PhotoPrefab, Instance.PhotosParent.transform);
                var photoScr = photoObj.GetComponent<Photo>();
                photoScr.SetContent(photos.Photoes[i]);
                photoScr.SetDefaultPosition(photos.Photoes[i].Pos);
                photoScr.SetPhotoOrder(i);
            }
        }

    }
}
