using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace Assets.Scripts
{
    public static class PhotoDragManager
    {
        public static Photo DraggingPhoto_ { get; private set; } = null;
        public static bool IsDragging_=>DraggingPhoto_ != null;

        public static void DragPhoto(Photo photo)
        {
            if (DraggingPhoto_ == null)
            {
                DraggingPhoto_ = photo;
                var drag = DraggingPhoto_.gameObject.AddComponent<PhotoDragging>();
                drag.Initialize(DraggingPhoto_);
            }
        }
        public static void StopDrag()
        {
            if (DraggingPhoto_ != null)
            {
                GameObject.Destroy(DraggingPhoto_.gameObject.GetComponent<PhotoDragging>());
                DraggingPhoto_.OnStopDragging();
                DraggingPhoto_ = null;
            }
        }
    }
}
