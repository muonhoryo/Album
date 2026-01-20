using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

namespace Assets.Scripts
{
    [Serializable]
    public struct PageInfo
    {
        public PhotoInfo[] Photoes;
    }
    [CreateAssetMenu]
    public class PagesInfo : ScriptableObject
    {
        public PageInfo[] Pages;
    }
}
