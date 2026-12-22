using Rhino;
using Rhino.Commands;
using Rhino.Display;
using Rhino.DocObjects;
using Rhino.Geometry;
using Rhino.Input;
using System.Drawing;
using System.IO;

namespace Rhino9MaterialBug
{
    public class SphereNumberTwoCommand : Command
    {
        internal static readonly MaterialSphereConduit Conduit = new MaterialSphereConduit();


        public SphereNumberTwoCommand()
        {
            Instance = this;
        }

        public static SphereNumberTwoCommand Instance { get; private set; }

        public override string EnglishName => "SphereNumberTwo";

        protected override Result RunCommand(RhinoDoc doc, RunMode mode)
        {
            //This command shows us that not every texture mapping has this issue

            string environmentTexturePath = Path.Combine(Path.GetDirectoryName(typeof(Rhino9MaterialBugCommand).Assembly.Location), "DiamondBlue.jpg");
            if (!File.Exists(environmentTexturePath))
            {
                RhinoApp.WriteLine("Unable to find the environment texture: {0}", environmentTexturePath);
                return Result.Failure;
            }

            //Create our additional sphere and material to show that it is not every mapping but only some of them
            var displayMat = MaterialSphereConduit.CreateMaterial(environmentTexturePath);
            var sphere = new Sphere(new Point3d(3, 0, 0), 3);

            //Add sphere to conduit 
            Conduit.AddObjToDisplay(sphere.ToBrep(), displayMat);
            Conduit.Enabled = true;

            doc.Views.Redraw();
            return Result.Success;
        }

    }
}
