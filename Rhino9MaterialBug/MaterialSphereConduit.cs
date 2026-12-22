using Rhino.Display;
using Rhino.DocObjects;
using Rhino.Geometry;
using System.Collections.Generic;

namespace Rhino9MaterialBug
{
    public class MaterialSphereConduit : DisplayConduit
    {   

        private static Dictionary<GeometryBase, DisplayMaterial> _displayDictionary = new Dictionary<GeometryBase, DisplayMaterial>();

        public static void ClearCache()
        {
            foreach (var item in _displayDictionary.Values)
            {
                var currTextureName = item.GetEnvironmentTexture(true)?.FileName;
                Rhino.Display.TextureCache.Remove(currTextureName);
            }
            _displayDictionary.Clear();
        }

        public void AddObjToDisplay(GeometryBase geo, DisplayMaterial material)
        {
            _displayDictionary.Add(geo, material);
        }

        protected override void CalculateBoundingBox(CalculateBoundingBoxEventArgs e)
        {
            e.IncludeBoundingBox(new BoundingBox(-10, -10, -10, 10, 10, 10));
        }

        protected override void PostDrawObjects(DrawEventArgs e)
        {
            foreach (var obj in _displayDictionary)
            {
                var geo = obj.Key;
                var material = obj.Value;

                if ( geo != null && material != null)
                {
                    if(geo is Brep brep)
                    {
                        e.Display.DrawBrepShaded(brep, material);
                    }
                }
            }
        }


        public static DisplayMaterial CreateMaterial(string environmentTexturePath)
        {
            var outputMaterial = new DisplayMaterial() { Shine = 0.8 };

            var t = new Texture
            {
                FileName = environmentTexturePath,
                TextureType = TextureType.Bitmap,
                TextureCombineMode = TextureCombineMode.Blend
            };

            outputMaterial.SetEnvironmentTexture(t, true);

            return outputMaterial;
        }
    }
}
