using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Assets.Scripts
{
    public class PhotoDragging : MonoBehaviour
    {
        private Photo Owner = null;
        private Coroutine DelayedInputCheck = null;

        public void Initialize(Photo Owner)
        {
            this.Owner = Owner;
        }

        public void Update()
        {
            Owner.transform.position = Input.mousePosition;
        }
        public void LateUpdate()
        {
            if (!Input.GetMouseButton(0) &&
                !Input.GetMouseButton(0))
            {
                if (DelayedInputCheck == null)
                    DelayedInputCheck = StartCoroutine(CheckInput());
            }
        }
        private void OnDestroy()
        {
            if (DelayedInputCheck != null)
                StopCoroutine(DelayedInputCheck);
        }
        private IEnumerator CheckInput()
        {
            yield return new WaitForSeconds(0.15f);

            PointerEventData pointerData = new PointerEventData(EventSystem.current)
            {
                position = Input.mousePosition
            };
            List<RaycastResult> results = new List<RaycastResult>();
            PhotoManager.Instance.Raycaster.Raycast(pointerData, results);
            foreach (RaycastResult raycastResult in results)
            {
                var photo = raycastResult.gameObject.GetComponent<Photo>();
                if (photo!=null)
                {
                    PhotoManager.Swap(photo, PhotoDragManager.DraggingPhoto_);
                    PhotoDragManager.StopDrag();
                    yield break;
                }
            }
            PhotoDragManager.StopDrag();
        }
    }
}
