using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


[Serializable]
public struct PhotoInfo
{
    public Sprite FaceSprite;
    public string DescText;
    public Vector2 Size;
    public Vector2 Pos;
    public float Rotation;
    public uint Order;
}

public sealed class Photo : MonoBehaviour, /*IPointerClickHandler,*/ IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private Image Face;
    [SerializeField] private Text Description;

    private Vector2 Position;
    private uint ContentOrder;

    private uint PhotoOrder = uint.MaxValue;
    private Coroutine CheckDragCoroutine = null;

    public void SetDefaultPosition(Vector2 position)
    {
        Position = position;
        transform.localPosition = position;
    }
    public void SetContent(PhotoInfo info)
    {
        Face.sprite = info.FaceSprite;
        Description.text = info.DescText;
        transform.rotation = Quaternion.Euler(0, 0, info.Rotation);
        ContentOrder = info.Order;

        SetChildrenSize(info.Size,transform);
    }
    private void SetChildrenSize(Vector2 size, Transform parent)
    {
        (parent as RectTransform).sizeDelta = size;
        int count = parent.childCount;
        for(int i = 0; i < count; i++)
        {
            var children = parent.GetChild(i);
            SetChildrenSize(size, children);
        }
    }

    public PhotoInfo GetContentInfo()
    {
        PhotoInfo info;
        info.FaceSprite = Face.sprite;
        info.DescText = Description.text;
        info.Pos = Position;
        info.Size = (transform as RectTransform).sizeDelta;
        info.Rotation = transform.eulerAngles.z;
        info.Order = ContentOrder;

        return info;
    }
    public uint GetContentOrder()
    {
        return ContentOrder;
    }

    public void SetPhotoOrder(uint order)
    {
        PhotoOrder = order;
    }
    public uint GetPhotoOrder()
    {
        return PhotoOrder;
    }

    public void SetFaceActivity()
    {
        Face.gameObject.SetActive(!Face.gameObject.activeSelf);
    }

    private void Start()
    {
        PhotoManager.InsertPhoto(this);
    }
    private void OnDestroy()
    {
        PhotoManager.RemovePhoto(this);
    }
    //public void OnPointerClick(PointerEventData eventData)
    //{
    //    if (!WinScript.IsActiveCtrl_)
    //        return;

    //    if(eventData.button == PointerEventData.InputButton.Left)
    //    {
    //        if (PhotoDragManager.IsDragging_)
    //        {
    //            PhotoManager.Swap(this, PhotoDragManager.DraggingPhoto_);
    //            PhotoDragManager.StopDrag();
    //        }
    //        else
    //        {
    //            SetFaceActivity();
    //        }
    //    }
    //    else if(eventData.button == PointerEventData.InputButton.Right)
    //    {

    //        if (!PhotoDragManager.IsDragging_)
    //        {
    //            PhotoDragManager.DragPhoto(this);
    //            GetComponent<Image>().raycastTarget = false;
                
    //        }
    //        else
    //        {
    //            PhotoManager.Swap(this, PhotoDragManager.DraggingPhoto_);
    //            PhotoDragManager.StopDrag();
    //        }
    //    }
    //}
    public void OnPointerDown(PointerEventData eventData)
    {
        if (!WinScript.IsActiveCtrl_ ||
            CheckDragCoroutine!=null)
            return;

        if(eventData.button== PointerEventData.InputButton.Left)
        {
            CheckDragCoroutine = StartCoroutine(DragChecking());
        }
    }
    public void OnPointerUp(PointerEventData eventData)
    {
        if (!WinScript.IsActiveCtrl_)
            return;

        if (!PhotoDragManager.IsDragging_ && CheckDragCoroutine != null)
        {
            SetFaceActivity();
            StopAllCoroutines();
            CheckDragCoroutine = null;
        }
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        if (!WinScript.IsActiveCtrl_)
            return;

        if (!PhotoDragManager.IsDragging_ && CheckDragCoroutine != null)
        {
            SetFaceActivity();
            StopAllCoroutines();
            CheckDragCoroutine = null;
        }
    }
    private IEnumerator DragChecking()
    {
        yield return new WaitForSeconds(0.07f);
        PhotoDragManager.DragPhoto(this);
        GetComponent<Image>().raycastTarget = false;
        CheckDragCoroutine = null;
    }
    public void OnStopDragging()
    {
        transform.localPosition = Position;
        GetComponent<Image>().raycastTarget = true;
    }
}
